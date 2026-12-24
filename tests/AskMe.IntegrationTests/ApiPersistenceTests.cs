using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AskMe.Application.DTOs.Request;
using AskMe.Application.DTOs.Response;
using AskMe.Application.Interfaces;
using AskMe.Domain.Entities;
using AskMe.Domain.Enums;
using AskMe.Domain.Interfaces;
using AskMe.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace AskMe.IntegrationTests;

public sealed class ApiPersistenceTests : IAsyncLifetime
{
    private readonly string _name = LoopbackPostgres.NewDatabaseName();
    private string? _admin;
    private TestApiFactory? _factory;
    private HttpClient? _client;
    private bool _created;

    private TestApiFactory Factory => _factory ?? throw new InvalidOperationException("Test app was not started.");
    private HttpClient Client => _client ?? throw new InvalidOperationException("Test app was not started.");

    public async Task InitializeAsync()
    {
        var raw = Environment.GetEnvironmentVariable(LoopbackPostgres.EnvironmentVariable)
            ?? throw new InvalidOperationException("The integration test server was not opted in.");
        var config = LoopbackPostgres.ValidateAdmin(raw);
        _admin = config.ConnectionString;
        var quoted = LoopbackPostgres.QuoteGeneratedDatabase(_name);
        await ExecuteMaintenanceAsync($"CREATE DATABASE {quoted}");
        _created = true;
        try
        {
            config.Database = _name;
            _factory = new TestApiFactory(config.ConnectionString);
            _client = _factory.CreateClient();
        }
        catch
        {
            await DisposeAsync();
            throw;
        }
    }

    public async Task DisposeAsync()
    {
        try
        {
            _client?.Dispose();
            if (_factory is not null) await _factory.DisposeAsync();
        }
        finally
        {
            if (_created)
            {
                var quoted = LoopbackPostgres.QuoteGeneratedDatabase(_name);
                await ExecuteMaintenanceAsync($"DROP DATABASE {quoted} WITH (FORCE)");
                _created = false;
            }
        }
    }

    private async Task ExecuteMaintenanceAsync(string sql)
    {
        await using var conn = new NpgsqlConnection(_admin ?? throw new InvalidOperationException("Maintenance server is unspecified."));
        await conn.OpenAsync();
        await using var command = new NpgsqlCommand(sql, conn);
        await command.ExecuteNonQueryAsync();
    }

    [PostgresFact]
    public async Task Anonymous_submission_resolves_location_and_persists_separate_metadata()
    {
        var owner = new User { Username = "owner", Email = "owner@example.test" };
        var author = new User { Username = "author", Email = "author@example.test" };
        await SeedAsync([owner, author]);
        SetBearer(author);

        using var created = await Client.PostAsJsonAsync("/api/users/owner/questions", new SubmitQuestionRequest(" hello ", true));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.NotNull(created.Headers.Location);
        using var get = await Client.GetAsync(created.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var body = Assert.IsType<QuestionDto>(await get.Content.ReadFromJsonAsync<QuestionDto>());
        Assert.Equal("hello", body.Content);
        Assert.True(body.IsAnonymous);
        Assert.Null(body.AuthorUsername);
        Assert.Null(body.AuthorDisplayName);

        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var storedQuestion = await db.Questions.SingleAsync(q => q.Id == body.Id);
        var metadata = await db.QuestionSecurityMetadata.SingleAsync(x => x.QuestionId == body.Id);
        Assert.Null(storedQuestion.AuthorUserId);
        Assert.Equal(author.Id, metadata.AuthenticatedUserId);
    }

    [PostgresFact]
    public async Task Vote_conflict_is_409_and_repeated_unvote_preserves_the_counter()
    {
        var owner = new User { Username = "owner", Email = "owner@example.test" };
        var question = new Question { TargetUserId = owner.Id, Content = "Vote here" };
        await SeedAsync([owner], question);
        var path = $"/api/questions/{question.Id}/vote";

        using (var first = await Client.PostAsync(path, null)) await AssertVoteCount(first, 1);
        using (var duplicate = await Client.PostAsync(path, null))
        {
            Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
            using var json = JsonDocument.Parse(await duplicate.Content.ReadAsStringAsync());
            Assert.False(string.IsNullOrWhiteSpace(json.RootElement.GetProperty("error").GetString()));
        }
        await AssertStoredVoteAsync(question.Id, 1);
        using (var removal = await Client.DeleteAsync(path)) await AssertVoteCount(removal, 0);
        using (var repeat = await Client.DeleteAsync(path)) await AssertVoteCount(repeat, 0);
        await AssertStoredVoteAsync(question.Id, 0);
    }

    [PostgresFact]
    public async Task Database_duplicate_rolls_back_the_counter_update_in_the_same_unit_of_work()
    {
        var owner = new User { Username = "owner", Email = "owner@example.test" };
        var question = new Question { TargetUserId = owner.Id, Content = "One vote per address" };
        await SeedAsync([owner], question);
        const string address = "192.0.2.22";

        async Task<bool> StageAndCommitAsync()
        {
            await using var scope = Factory.Services.CreateAsyncScope();
            var work = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var tracked = Assert.IsType<Question>(await work.Questions.FindPublicAsync(question.Id, default));
            tracked.AddVote();
            work.QuestionVotes.Add(new QuestionVote { QuestionId = question.Id, IpAddress = address });
            return await work.TryCommitVoteAsync(default);
        }

        Assert.True(await StageAndCommitAsync());
        Assert.False(await StageAndCommitAsync());
        await AssertStoredVoteAsync(question.Id, 1);
    }

    [PostgresFact]
    public async Task Admin_requires_the_role_and_visibility_change_persists_an_audit()
    {
        var user = new User { Username = "owner", Email = "owner@example.test" };
        var admin = new User { Username = "admin", Email = "admin@example.test", Role = UserRole.Admin };
        var question = new Question { TargetUserId = user.Id, Content = "Visibility" };
        await SeedAsync([user, admin], question);
        var path = $"/api/admin/questions/{question.Id}/visibility?isVisible=false";

        using (var anonymous = await Client.PatchAsync(path, null)) Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
        SetBearer(user);
        using (var forbidden = await Client.PatchAsync(path, null)) Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        SetBearer(admin);
        using (var changed = await Client.PatchAsync(path, null)) Assert.Equal(HttpStatusCode.NoContent, changed.StatusCode);
        using (var hidden = await Client.GetAsync($"/api/questions/{question.Id}")) Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);

        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var audit = await db.SecurityAuditLogs.SingleAsync();
        Assert.Equal(admin.Id, audit.AdminUserId);
        Assert.Equal(question.Id, audit.QuestionId);
        Assert.Equal(SecurityAction.HideQuestion, audit.Action);
        Assert.False((await db.Questions.SingleAsync()).IsVisible);
    }

    [PostgresFact]
    public async Task Invalid_question_maps_to_400_without_a_persisted_question()
    {
        var owner = new User { Username = "owner", Email = "owner@example.test" };
        await SeedAsync([owner]);
        using var response = await Client.PostAsJsonAsync("/api/users/owner/questions", new SubmitQuestionRequest("  ", false));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("Question content is required.", json.RootElement.GetProperty("error").GetString());
        await using var scope = Factory.Services.CreateAsyncScope();
        Assert.False(await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Questions.AnyAsync());
    }

    [PostgresFact]
    public async Task Question_detail_returns_every_follow_up_in_order_with_the_viewer_vote_flag()
    {
        var owner = new User { Username = "owner", Email = "owner@example.test" };
        var author = new User { Username = "author", Email = "author@example.test" };
        var earlier = new Question { TargetUserId = owner.Id, Content = "Earlier question" };
        var referenced = new Answer { QuestionId = earlier.Id, Content = "Earlier answer" };
        var question = new Question
        {
            TargetUserId = owner.Id, AuthorUserId = author.Id, Content = "Detail", VoteCount = 21,
        };
        question.Answer = new Answer { QuestionId = question.Id, Content = "Answer", ReferencedAnswer = referenced };
        var baseTime = new DateTime(2026, 1, 1, 6, 0, 0, DateTimeKind.Utc);
        for (var i = 0; i < 5; i++)
            question.FollowUps.Add(new QuestionFollowUp
            {
                QuestionId = question.Id, Content = $"follow-up {i}", CreatedAt = baseTime.AddMinutes(i),
            });
        for (var i = 0; i < 21; i++)
            question.Votes.Add(new QuestionVote { QuestionId = question.Id, IpAddress = $"198.51.100.{i}" });

        await using (var scope = Factory.Services.CreateAsyncScope())
        {
            var work = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            work.Users.Add(owner);
            work.Users.Add(author);
            work.Questions.Add(earlier);
            work.Questions.Add(question);
            await work.CommitAsync(default);
        }

        async Task<QuestionDto> ReadDetailAsync(string? viewerIp)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"/api/questions/{question.Id}");
            if (viewerIp is not null) request.Headers.Add("X-Forwarded-For", viewerIp);
            using var response = await Client.SendAsync(request);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return Assert.IsType<QuestionDto>(await response.Content.ReadFromJsonAsync<QuestionDto>());
        }

        var voted = await ReadDetailAsync("198.51.100.4");
        Assert.Equal(21, voted.VoteCount);
        Assert.True(voted.HasVoted);
        Assert.Equal("author", voted.AuthorUsername);
        Assert.Equal(Enumerable.Range(0, 5).Select(i => $"follow-up {i}"), voted.FollowUps.Select(f => f.Content));
        Assert.NotNull(voted.Answer);
        Assert.Equal("Answer", voted.Answer!.Content);
        Assert.NotNull(voted.Answer.ReferencedAnswer);
        Assert.Equal("Earlier answer", voted.Answer.ReferencedAnswer!.AnswerContent);
        Assert.Equal("Earlier question", voted.Answer.ReferencedAnswer.QuestionContent);
        Assert.Equal(earlier.Id, voted.Answer.ReferencedAnswer.QuestionId);
        Assert.Equal(referenced.Id, voted.Answer.ReferencedAnswer.AnswerId);

        var stranger = await ReadDetailAsync("203.0.113.99");
        Assert.False(stranger.HasVoted);
        Assert.Equal(5, stranger.FollowUps.Count);
    }

    private async Task SeedAsync(User[] users, Question? question = null)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var work = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        foreach (var user in users) work.Users.Add(user);
        if (question is not null) work.Questions.Add(question);
        await work.CommitAsync(default);
    }

    private void SetBearer(User user)
    {
        using var scope = Factory.Services.CreateScope();
        var (token, _) = scope.ServiceProvider.GetRequiredService<ITokenService>().GenerateToken(user);
        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    private async Task AssertStoredVoteAsync(Guid id, int count)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Assert.Equal(count, (await db.Questions.SingleAsync(q => q.Id == id)).VoteCount);
        Assert.Equal(count, await db.QuestionVotes.CountAsync(v => v.QuestionId == id));
    }

    private static async Task AssertVoteCount(HttpResponseMessage response, int count)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(count, json.RootElement.GetProperty("voteCount").GetInt32());
    }
}
