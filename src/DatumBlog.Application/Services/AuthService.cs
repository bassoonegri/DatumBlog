using Microsoft.Extensions.Configuration;
using DatumBlog.Application.Dtos;
using DatumBlog.Domain.Abstractions;
using DatumBlog.Domain.Common;
using DatumBlog.Domain.Entities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using IConfiguration = Microsoft.Extensions.Configuration.IConfiguration;


namespace DatumBlog.Application.Services;


public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IConfiguration _cfg;


    public AuthService(IUserRepository users, IConfiguration cfg)
    { _users = users; _cfg = cfg; }


    public async Task<Result<User>> RegisterAsync(RegisterRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.UserName) || string.IsNullOrWhiteSpace(req.Password))
            return Result<User>.Error("Usuario ou senha invalidas");


        var existing = await _users.GetByUserNameAsync(req.UserName);
        if (existing != null) return Result<User>.Error("O usuario ja existe");


        var user = new User
        {
            UserName = req.UserName.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password)
        };
        await _users.AddAsync(user);
        return Result<User>.Ok(user);
    }


    public async Task<Result<string>> LoginAsync(LoginRequest req)
    {
        var user = await _users.GetByUserNameAsync(req.UserName);
        if (user is null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            return Result<string>.Error("Credenciais invalidas");

        var keyString = _cfg["Jwt:Key"]
               ?? "dev-secret";

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.UserName)
    };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds
        );

        var jwt = new JwtSecurityTokenHandler().WriteToken(token);
        return Result<string>.Ok(jwt);
    }
}