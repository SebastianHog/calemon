using api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(o => o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddAuthentication().AddCookie();
builder.Services.AddAuthorization();
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins("http://localhost:3000")
    .AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

var app = builder.Build();
var hasher = new PasswordHasher<User>();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    if (!await db.Users.AnyAsync())
    {
        var name = builder.Configuration["ADMIN_USERNAME"];
        var password = builder.Configuration["ADMIN_PASSWORD"];

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("ADMIN_USERNAME and ADMIN_PASSWORD need to be set.");

        var admin = new User
        {
            name = name,
            isAdmin = true,
            passwordHash = "",
        };

        admin.passwordHash = hasher.HashPassword(admin, password);

        db.Users.Add(admin);
        await db.SaveChangesAsync();

    }
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/api/auth/login", async (LoginRequest body, AppDbContext db, HttpContext http) =>
{
    var user = await db.Users.FirstOrDefaultAsync(u => u.name == body.name);

    if (user is null || hasher.VerifyHashedPassword(user, user.passwordHash, body.password) == PasswordVerificationResult.Failed)
        return Results.Unauthorized();

    var claims = new List<Claim> { new(ClaimTypes.Name, user.name) };
    if (user.isAdmin) claims.Add(new Claim(ClaimTypes.Role, "admin"));

    var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "Cookies"));
    await http.SignInAsync(principal);
    return Results.Ok(new
    {
        message = "Logged in."
    });
});

app.MapPost("/api/auth/logout", async (HttpContext http) =>
{
    await http.SignOutAsync();
    return Results.Ok(new
    {
        message = "Logged out."
    });
});

app.MapGet("/api/auth/me", (HttpContext http) =>
{
    return Results.Ok(new
    {
        name = http.User.Identity?.Name
    });
}).RequireAuthorization();


// app.MapPost("", async () => { });

var eventsApi = app.MapGroup("/api/calendar/events");

eventsApi.MapGet("/date", async (DateOnly from, DateOnly to, AppDbContext db) =>
{
    var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
    var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

    return await db.Events.Where(e => e.Start < end && e.End >= start).ToListAsync();
});

eventsApi.MapPost("/event", async (Event newEvent, AppDbContext db) =>
{
    db.Events.Add(newEvent);
    await db.SaveChangesAsync();
    return Results.Created($"/api/calendar/events/{newEvent.Id}", newEvent);
});

app.Run();

record LoginRequest(string name, string password);
