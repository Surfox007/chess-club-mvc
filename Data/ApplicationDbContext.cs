using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ChessClub.Models;

namespace ChessClub.Data
{
    // Changed inheritance from DbContext to IdentityDbContext
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Member> Members { get; set; }
        public DbSet<Tournament> Tournaments { get; set; }
        public DbSet<Announcement> Announcements { get; set; }
    }
}