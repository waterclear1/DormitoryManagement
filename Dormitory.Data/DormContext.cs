using Microsoft.EntityFrameworkCore;
using Dormitory.Domain.Entities;
using Microsoft.Extensions.Logging;
using System.Configuration;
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

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Đọc chuỗi kết nối từ App.config
                var connString = ConfigurationManager.ConnectionStrings["DormitoryConnection"].ConnectionString;
                optionsBuilder.UseSqlServer(connString);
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
