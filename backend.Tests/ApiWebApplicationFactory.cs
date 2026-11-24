using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace DevTaskManager.Api.Tests;

// Factory de integração: sobe a API real em memória com um banco SQLite isolado por execução
public class ApiWebApplicationFactory : WebApplicationFactory<Program>
{
    // Segredos usados só nos testes (nunca em desenvolvimento ou produção)
    public const string TestUsername = "admin";
    public const string TestPassword = "test-password";
    private const string TestJwtKey = "integration-tests-only-signing-key-0123456789";

    public string DbPath { get; }

    public ApiWebApplicationFactory()
    {
        DbPath = Path.Combine(Path.GetTempPath(), $"devtask-tests-{Guid.NewGuid()}.db");
    }

    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = $"Data Source={DbPath}",
                ["Jwt:Key"] = TestJwtKey,
                ["Auth:Username"] = TestUsername,
                ["Auth:Password"] = TestPassword
            });
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (File.Exists(DbPath)) File.Delete(DbPath);
    }
}
