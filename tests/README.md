# Ask Me tests

The two xUnit projects are in the root solution and are not runtime layers. Production projects do not reference them.

- `AskMe.UnitTests`: domain ownership, role and visibility rules; vote counters; Application ownership checks, anonymous request and response handling, duplicate votes and repeated unvote, account verification and OTP save ordering, and admin audit behavior. NSubstitute is used only in this project, to keep repository, Unit of Work, and external adapter doubles small. These tests use no server, database, or network.
- `AskMe.IntegrationTests`: in-process HTTP through `WebApplicationFactory`, real PostgreSQL, and the production EF and Unit of Work registrations. Covers Created routing and anonymous metadata, input validation, the duplicate-vote 409 and repeated unvote, database uniqueness with rollback, admin authorization, and audit persistence. External email and social-auth adapters throw if called.

## Run without PostgreSQL

From the repository root:

```sh
dotnet test AskMe.sln -c Release
```

This runs the unit and connection-guard tests. The PostgreSQL cases show as skipped unless you explicitly opt in.

## Run the complete suite

Use a **dedicated disposable local PostgreSQL instance** (PostgreSQL 14 or later, a standalone test container or a locally installed test server). Do not tunnel or forward a production database to localhost. If using Docker, bind the forwarded port to loopback only, for example `127.0.0.1:55432`. Create a dedicated `askme_test_runner` role with `LOGIN` and `CREATEDB`, and its own disposable credentials. It does not need `SUPERUSER`. Use the `postgres` maintenance database. The fixture refuses remote hosts, multi-host connection strings, non-test role names, and application database names. It never uses the app's ordinary connection string to open a test database.

Set `ASKME_TEST_POSTGRES_ADMIN` for the current terminal only, replacing the example credentials with your test role's credentials. Do not commit credentials or use production settings.

Bash:

```sh
export ASKME_TEST_POSTGRES_ADMIN='Host=127.0.0.1;Port=55432;Database=postgres;Username=askme_test_runner;Password=YOUR_DISPOSABLE_TEST_PASSWORD'
dotnet test AskMe.sln -c Release
unset ASKME_TEST_POSTGRES_ADMIN
```

PowerShell:

```powershell
$env:ASKME_TEST_POSTGRES_ADMIN = 'Host=127.0.0.1;Port=55432;Database=postgres;Username=askme_test_runner;Password=YOUR_DISPOSABLE_TEST_PASSWORD'
dotnet test AskMe.sln -c Release
Remove-Item Env:ASKME_TEST_POSTGRES_ADMIN
```

Each PostgreSQL case creates its own random `askme_test_<id>` database, replaces the API context options **before** startup migration, runs the checked-in migrations against that database, and drops it after disposing the app. Tests do not depend on order. A failed or unavailable PostgreSQL connection fails the opted-in tests; it does not silently skip them. If a test process is forcibly killed before cleanup, dispose of the entire dedicated test instance or remove only that run's disposable databases from it.
