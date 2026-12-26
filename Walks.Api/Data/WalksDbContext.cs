using Microsoft.EntityFrameworkCore;
using Walks.Api.Model.Domain;

namespace Walks.Api.Data
{
    public class WalksDbContext:DbContext
    {
        public WalksDbContext(DbContextOptions dbContextOptions):base(dbContextOptions)
        {
            
        }

        public DbSet<Difficulty>Difficulties { get; set; }
        public DbSet<Walk> Walks { get; set; }
        public DbSet<Region>Regions { get; set; }
    }
}
