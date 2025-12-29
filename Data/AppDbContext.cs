using Microsoft.EntityFrameworkCore;
using Librare.Models.Domain;

namespace Librare.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options) {}

        public DbSet<Book> Books { get; set; }
    }
}
