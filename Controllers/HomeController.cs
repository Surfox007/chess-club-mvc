using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ChessClub.Data;
using ChessClub.Models;

namespace ChessClub.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        // The constructor that securely injects the database connection stream
        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Public Landing Homepage
        public IActionResult Index()
        {
            return View();
        }

        // Public Leaderboard: URL: /Home/Leaderboard
        public async Task<IActionResult> Leaderboard()
        {
            var leaderboardData = await _context.Members
                .OrderByDescending(m => m.Rating)
                .ToListAsync();

            return View(leaderboardData);
        }

        // Public Tournaments Schedule: URL: /Home/Events
        public async Task<IActionResult> Events()
        {
            var tournaments = await _context.Tournaments
                .OrderBy(t => t.EventDate)
                .ToListAsync();

            return View(tournaments);
        }

        // Public Announcements Feed: URL: /Home/Notices
        public async Task<IActionResult> Notices()
        {
            var announcements = await _context.Announcements
                .OrderByDescending(a => a.DatePosted)
                .ToListAsync();

            return View(announcements);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}