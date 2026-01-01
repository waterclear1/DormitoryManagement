using Microsoft.EntityFrameworkCore;
using Dormitory.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Dormitory.Data
{
    public class DormContext : DbContext
    {
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Contract> Contracts => Set<Contract>();
        public DbSet<Payment> Payments => Set<Payment>();

        public static readonly ILoggerFactory MyLoggerFactory = LoggerFactory.Create(builder => {
            builder.AddFilter((category, level) => category == DbLoggerCategory.Database.Command.Name && level == LogLevel.Information)
                   .AddConsole();
        });

        protected override void OnConfiguring(DbContext
            optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // SQL Server example
                optionsBuilder.UseLoggerFactory(MyLoggerFactory)
                              .EnableSensitiveDataLogging()
                              .UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=DormitoryDB;Trusted_Connection=True;");
                // For MySQL, use Pomelo provider:
                // optionsBuilder.UseMySql("server=localhost;database=DormDB;user=root;password=...", ServerVersion.AutoDetect(...));
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // relationships (optional explicit)
            modelBuilder.Entity<Contract>()
                        .HasOne(c => c.Room)
                        .WithMany(r => r.Contracts)
                        .HasForeignKey(c => c.RoomId);

            modelBuilder.Entity<Contract>()
                        .HasOne(c => c.Student)
                        .WithMany()
                        .HasForeignKey(c => c.StudentId);

            modelBuilder.Entity<Payment>()
                        .HasOne(p => p.Contract)
                        .WithMany(c => c.Payments)
                        .HasForeignKey(p => p.ContractId);
        }
    }
}
