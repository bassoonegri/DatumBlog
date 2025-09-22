using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using DatumBlog.Data.Ef;
using DatumBlog.Data.Repositories;
using DatumBlog.Application.Services;
using DatumBlog.Realtime;
using DatumBlog.Domain.Abstractions;

var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers();

// EF Core
var connString = builder.Configuration.GetConnectionString("Default")
                 ?? "Server=localhost\\SQLEXPRESS;Database=Projetos;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;";
builder.Services.AddDbContext<BlogDb>(opt => opt.UseSqlServer(connString));


// JWT
var jwtKey = builder.Configuration["Jwt:Key"] ?? "dev-secret-change-me-please-32-bytes-min";
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// DI
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPostService, PostService>();

// Notificações em tempo real via interface (DIP)
builder.Services.AddSingleton<WebSocketHub>();
builder.Services.AddSingleton<INotificationBus, WebSocketNotificationBus>();

var app = builder.Build();

// auto-migrate (dev)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BlogDb>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseWebSockets();
app.UseAuthentication();
app.UseAuthorization();

// WS de notificações
app.Map("/ws/notifications", async (HttpContext ctx, WebSocketHub hub) =>
{
    if (!ctx.WebSockets.IsWebSocketRequest) { ctx.Response.StatusCode = 400; return; }

    using var socket = await ctx.WebSockets.AcceptWebSocketAsync();
    var id = Guid.NewGuid().ToString();
    hub.Add(id, socket);

    var buffer = new byte[4096];
    try
    {
        while (socket.State == System.Net.WebSockets.WebSocketState.Open)
        {
            var result = await socket.ReceiveAsync(buffer, ctx.RequestAborted);
            if (result.MessageType == System.Net.WebSockets.WebSocketMessageType.Close) break;
        }
    }
    finally
    {
        hub.Remove(id);
        if (socket.State == System.Net.WebSockets.WebSocketState.Open)
            await socket.CloseAsync(System.Net.WebSockets.WebSocketCloseStatus.NormalClosure, "bye", ctx.RequestAborted);
    }
});

app.MapControllers();
app.Run();
