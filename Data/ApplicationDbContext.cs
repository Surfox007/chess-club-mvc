using Microsoft.EntityFrameworkCore;
using ChessClub.Models;

namespace ChessClub.Data
{
    public class ApplicationDbContext : DbContext
    {
        // This constructor passes our connection settings down into the Entity Framework engine
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // These properties represent the actual tables that will exist inside SSMS
        public DbSet<Member> Members { get; set; }
        public DbSet<Tournament> Tournaments { get; set; }
        public DbSet<Announcement> Announcements { get; set; }
    }
}