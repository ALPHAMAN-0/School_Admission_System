using System.Net;
using System.Net.Http.Json;
using Npgsql;
using SchoolAdmission.Api.Infrastructure;
using SchoolAdmission.Api.Tests.Infrastructure;

namespace SchoolAdmission.Api.Tests;

/// <summary>Settings used when the API is hosted publicly (Vercel + managed PostgreSQL).</summary>
public sealed class HostingTests
{
    [Fact]
    public void DatabaseUrl_IsConvertedToAnNpgsqlConnectionString()
    {
        var connectionString = DatabaseConnection.FromUrl(
            "postgresql://app%40user:p%3Ass%2Fword@ep-calm-1234-pooler.us-east-1.aws.neon.tech/neondb?sslmode=require&channel_binding=require");

        var parsed = new NpgsqlConnectionStringBuilder(connectionString);
        Assert.Equal("ep-calm-1234-pooler.us-east-1.aws.neon.tech", parsed.Host);
        Assert.Equal(5432, parsed.Port);
        Assert.Equal("neondb", parsed.Database);
        Assert.Equal("app@user", parsed.Username);
        Assert.Equal("p:ss/word", parsed.Password);
        Assert.Equal(SslMode.Require, parsed.SslMode);
        Assert.Equal(ChannelBinding.Require, parsed.ChannelBinding);
        Assert.True(parsed.NoResetOnClose); // a "-pooler" host is a transaction-mode pooler
    }

    [Fact]
    public void DatabaseUrl_KeepsAnExplicitPort_AndRejectsOtherSchemes()
    {
        var parsed = new NpgsqlConnectionStringBuilder(DatabaseConnection.FromUrl("postgres://u:p@db.internal:6543/school"));

        Assert.Equal(6543, parsed.Port);
        Assert.False(parsed.NoResetOnClose);
        Assert.Null(DatabaseConnection.FromUrl("  "));
        Assert.Throws<InvalidOperationException>(() => DatabaseConnection.FromUrl("mysql://u:p@host/db"));
    }

    [Fact]
    public async Task RateLimit_WhenEnabled_Returns429WithAProblemCode_AndNeverLimitsReads()
    {
        await using var database = await TestDatabase.CreateAsync();
        await using var factory = new AdmissionApiFactory(
            database.ConnectionString,
            extraSettings: new Dictionary<string, string?> { ["RATE_LIMIT_WRITES_PER_MINUTE"] = "2" });
        using var client = factory.CreateClient();

        await client.CreateClassAsync(totalSeats: 1);
        await client.CreateClassAsync(totalSeats: 1);
        var third = await client.PostAsJsonAsync("/classes", new { name = "Class 9", totalSeats = 1 });

        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
        Assert.Equal("TOO_MANY_REQUESTS", await third.ReadErrorCodeAsync());
        for (var i = 0; i < 5; i++)
        {
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/classes")).StatusCode);
        }
    }
}
