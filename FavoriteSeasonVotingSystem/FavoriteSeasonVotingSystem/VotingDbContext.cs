using Microsoft.EntityFrameworkCore;

namespace FavoriteSeasonVotingSystem
{
    public class VotingDbContext : DbContext
    {
        public DbSet<Vote> Votes { get; set; } = null!;

        public VotingDbContext(DbContextOptions<VotingDbContext> options)
            : base(options)
        {
        }
    }
}