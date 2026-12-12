
using Microsoft.EntityFrameworkCore;
using TaskFlow.API.Models;

namespace TaskFlow.API.Data;

public class TaskFlowDbContext(
    DbContextOptions<TaskFlowDbContext> options) : DbContext(options)
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<TaskStatusValue> Statuses => Set<TaskStatusValue>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Project> Projects => Set<Project>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Primary keys
        modelBuilder.Entity<TaskItem>()
            .HasKey(t => t.TaskId);

        modelBuilder.Entity<Category>()
            .HasKey(c => c.CategoryId);

        modelBuilder.Entity<TaskStatusValue>()
            .HasKey(s => s.StatusId);

        modelBuilder.Entity<AppUser>()
            .HasKey(u => u.UserId);

        modelBuilder.Entity<Project>()
            .HasKey(p => p.ProjectId);

        // Table names
        modelBuilder.Entity<TaskItem>().ToTable("Tasks");
        modelBuilder.Entity<Category>().ToTable("Categories");
        modelBuilder.Entity<TaskStatusValue>().ToTable("Statuses");
        modelBuilder.Entity<AppUser>().ToTable("Users");
        modelBuilder.Entity<Project>().ToTable("Projects");
        

        // Task relationships
        modelBuilder.Entity<TaskItem>()
            .HasOne(t => t.Category)
            .WithMany(c => c.Tasks)
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TaskItem>()
            .HasOne(t => t.Status)
            .WithMany(s => s.Tasks)
            .HasForeignKey(t => t.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unique indexes
        modelBuilder.Entity<Category>()
            .HasIndex(c => c.CategoryName)
            .IsUnique();

        modelBuilder.Entity<TaskStatusValue>()
            .HasIndex(s => s.StatusName)
            .IsUnique();

        modelBuilder.Entity<TaskItem>()
            .HasIndex(t => new { t.StatusId, t.DueDate });

        modelBuilder.Entity<AppUser>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<AppUser>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // User property validation
        modelBuilder.Entity<AppUser>()
            .Property(u => u.Username)
            .HasMaxLength(50)
            .IsRequired();

        modelBuilder.Entity<AppUser>()
            .Property(u => u.Email)
            .HasMaxLength(150)
            .IsRequired();

        modelBuilder.Entity<AppUser>()
            .Property(u => u.PasswordHash)
            .IsRequired();

        modelBuilder.Entity<AppUser>()
            .Property(u => u.Role)
            .HasMaxLength(20)
            .IsRequired();

        modelBuilder.Entity<Project>()
            .Property(p => p.ProjectName)
            .HasMaxLength(100)
            .IsRequired();

        modelBuilder.Entity<Project>()
            .Property(p => p.Status)
            .HasMaxLength(30)
            .IsRequired();
    }
}
