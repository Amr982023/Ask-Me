namespace AskMe.IntegrationTests;

public class PostgresGuardTests
{
    [Theory]
    [InlineData("Host=db.example.com;Database=postgres;Username=askme_test_runner")]
    [InlineData("Host=127.0.0.1;Database=askme;Username=askme_test_runner")]
    [InlineData("Host=127.0.0.1;Database=postgres;Username=postgres")]
    [InlineData("Host=127.0.0.1,192.0.2.11;Database=postgres;Username=askme_test_runner")]
    public void Non_test_connection_strings_are_rejected_before_connecting(string connectionString)
        => Assert.Throws<InvalidOperationException>(() => LoopbackPostgres.ValidateAdmin(connectionString));

    [Fact]
    public void Only_a_generated_test_database_name_can_be_used()
    {
        var name = LoopbackPostgres.NewDatabaseName();
        Assert.Equal($"\"{name}\"", LoopbackPostgres.QuoteGeneratedDatabase(name));
        Assert.Throws<InvalidOperationException>(() => LoopbackPostgres.QuoteGeneratedDatabase("postgres"));
    }
}
