
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskFlow.API.Data;
using TaskFlow.API.Models;

namespace TaskFlow.API.Services;

public class AdminSeeder(
    IServiceProvider serviceProvider,
    IConfiguration configuration)
{
    public async Task SeedAsync()
    {
        var username = configuration["AdminSetup:Username"];
        var email = configuration["AdminSetup:Email"];
        var password = configuration["AdminSetup:Password"];

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Admin setup credentials are missing.");
        }

        using var scope = serviceProvider.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<TaskFlowDbContext>();

        var existingAdmin = await db.Users
            .FirstOrDefaultAsync(u => u.Role == "Admin");

        if (existingAdmin != null)
            return;

        var admin = new AppUser
        {
            Username = username,
            Email = email,
            Role = "Admin"
        };

        var hasher = new PasswordHasher<AppUser>();

        admin.PasswordHash = hasher.HashPassword(admin, password);

        db.Users.Add(admin);
        await db.SaveChangesAsync();
    }
}
