using Microsoft.EntityFrameworkCore;
using Team5_TaskCollaborationApp_Backnend.Model;


namespace Team5_TaskCollaborationApp_Backnend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relationships
            modelBuilder.Entity<TaskItem>()
                .HasOne(t => t.CreatedBy)
                .WithMany(u => u.CreatedTasks)
                .HasForeignKey(t => t.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskItem>()
                .HasOne(t => t.AssignedTo)
                .WithMany(u => u.AssignedTasks)
                .HasForeignKey(t => t.AssignedToId)
                .OnDelete(DeleteBehavior.Restrict);

            // Uniques (recommended)
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();

            // ===== Seed Users (Testing only) =====
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Name = "Admin",
                    Email = "niravsaxena04@gmail.com",
                    Username = "admin",
                    Password = "admin123",
                    Role = "Admin",
                    CreatedAt = DateTime.Now.AddDays(-10)
                },
                new User
                {
                    Id = 2,
                    Name = "User One",
                    Email = "user1@team5.com",
                    Username = "user1",
                    Password = "user123",
                    Role = "User",
                    CreatedAt = DateTime.Now.AddDays(-9)
                },
                new User
                {
                    Id = 3,
                    Name = "User Two",
                    Email = "user2@team5.com",
                    Username = "user2",
                    Password = "user123",
                    Role = "User",
                    CreatedAt = DateTime.Now.AddDays(-8)
                },
                new User
                {
                    Id = 4,
                    Name = "User Three",
                    Email = "user3@team5.com",
                    Username = "user3",
                    Password = "user123",
                    Role = "User",
                    CreatedAt = DateTime.Now.AddDays(-7)
                }
            );

            // ===== Seed Tasks (2–4 tasks for testing) =====
            // Includes one Done task with UpdatedAt older than 5 seconds for archive service testing later.
            modelBuilder.Entity<TaskItem>().HasData(
                new TaskItem
                {
                    Id = 1,
                    Title = "Setup API project structure",
                    Description = "Create folders: Controllers, Data, Model, Repositories, UnitOfWork, Services, Hubs.",
                    Status = Team5_TaskCollaborationApp_Backnend.Model.TaskStatus.ToDo,
                    CreatedById = 1,
                    AssignedToId = 2,
                    CreatedAt = DateTime.Now.AddMinutes(-30),
                    UpdatedAt = DateTime.Now.AddMinutes(-30),
                    IsArchived = false,
                    ArchivedAt = null
                },
                new TaskItem
                {
                    Id = 2,
                    Title = "Implement Tasks CRUD endpoints",
                    Description = "Add GET/POST/PUT/DELETE and filtering + pagination.",
                    Status = Team5_TaskCollaborationApp_Backnend.Model.TaskStatus.Development,
                    CreatedById = 1,
                    AssignedToId = 3,
                    CreatedAt = DateTime.Now.AddMinutes(-25),
                    UpdatedAt = DateTime.Now.AddMinutes(-12),
                    IsArchived = false,
                    ArchivedAt = null
                },
                new TaskItem
                {
                    Id = 3,
                    Title = "Test Done task for auto-archive",
                    Description = "This should become archived by background service later.",
                    Status = Team5_TaskCollaborationApp_Backnend.Model.TaskStatus.Done,
                    CreatedById = 2,
                    AssignedToId = 2,
                    CreatedAt = DateTime.Now.AddMinutes(-20),
                    UpdatedAt = DateTime.Now.AddSeconds(-10), // older than 5 seconds
                    IsArchived = false,
                    ArchivedAt = null
                },
                new TaskItem
                {
                    Id = 4,
                    Title = "SignalR notifications wiring",
                    Description = "Broadcast task created/updated/deleted and targeted events.",
                    Status = Team5_TaskCollaborationApp_Backnend.Model.TaskStatus.Review,
                    CreatedById = 3,
                    AssignedToId = null,
                    CreatedAt = DateTime.Now.AddMinutes(-15),
                    UpdatedAt = DateTime.Now.AddMinutes(-6),
                    IsArchived = false,
                    ArchivedAt = null
                }
            );
        }
    }
}
