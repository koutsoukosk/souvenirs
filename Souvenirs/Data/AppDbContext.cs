using Microsoft.EntityFrameworkCore;
using Souvenirs.Models;

namespace Souvenirs.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options):DbContext(options)
    {
        public DbSet<Souvenir> Souvenirs => Set<Souvenir>();
        public DbSet<Friend> Friends => Set<Friend>();
    }
}
