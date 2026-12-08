using api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(o => o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddAuthentication().AddCookie();
builder.Services.AddAuthorization();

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
app.UseAuthentication();
app.UseAuthorization();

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
