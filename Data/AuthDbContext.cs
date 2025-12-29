using Microsoft.EntityFrameworkCore;
using Librare.Models.Domain;

namespace Librare.Data
{
    public class AuthDbContext: DbContext
    {
        public AuthDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");

                entity.HasKey(e => e.UserId);
                entity.Property(e => e.UserId).HasColumnName("Id").HasDefaultValueSql("newsequentialid()");

                entity.Property(e => e.Username).IsRequired().HasMaxLength(100);

                entity.Property(e => e.NormalizedUsername).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.NormalizedUsername).IsUnique().HasDatabaseName("IX_Users_NormalizedUsername");

                entity.Property(e => e.PasswordHash).IsRequired();

                entity.Property(e => e.CreatedAt).IsRequired().HasDefaultValueSql("SYSUTCDATETIME()");
                entity.Property(e => e.UpdatedAt).IsRequired(false);

                entity.Property(e => e.Role).IsRequired().HasMaxLength(50).HasDefaultValue("User");
            });
        }
    }
}
