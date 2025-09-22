using Xunit;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using DatumBlog.Application.Dtos;
using DatumBlog.Application.Services;
using DatumBlog.Tests.Fakes;

namespace DatumBlog.Tests.Services;

public class AuthServiceTests
{
    private static IConfiguration BuildCfg() =>
        new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        { ["Jwt:Key"] = "unit-test-secret-123456789012345678901234" }).Build();

    [Fact]
    public async Task Register_Success()
    {
        var svc = new AuthService(new InMemoryUserRepository(), BuildCfg());
        var r = await svc.RegisterAsync(new RegisterRequest("alice", "123456"));
        r.IsSuccess.Should().BeTrue();
        r.Value!.UserName.Should().Be("alice");
    }

    [Fact]
    public async Task Register_Duplicate_Should_Fail()
    {
        var repo = new InMemoryUserRepository();
        var svc = new AuthService(repo, BuildCfg());
        await svc.RegisterAsync(new RegisterRequest("alice", "123456"));
        var r = await svc.RegisterAsync(new RegisterRequest("alice", "xxxxxx"));
        r.IsSuccess.Should().BeFalse();
        r.ErrorMessage.Should().Be("O usuario ja existe");
    }

    [Fact]
    public async Task Login_Returns_Jwt()
    {
        var repo = new InMemoryUserRepository();
        var svc = new AuthService(repo, BuildCfg());
        await svc.RegisterAsync(new RegisterRequest("bob", "123456"));
        var r = await svc.LoginAsync(new LoginRequest("bob", "123456"));
        r.IsSuccess.Should().BeTrue();
        r.Value!.Split('.').Length.Should().Be(3);
    }

    [Fact]
    public async Task Login_Invalid_Should_Fail()
    {
        var repo = new InMemoryUserRepository();
        var svc = new AuthService(repo, BuildCfg());
        await svc.RegisterAsync(new RegisterRequest("carol", "123456"));
        var r = await svc.LoginAsync(new LoginRequest("carol", "wrong"));
        r.IsSuccess.Should().BeFalse();
        r.ErrorMessage.Should().Be("Credenciais invalidas");
    }
}
