using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ChessClub.Data;
using Microsoft.AspNetCore.Authorization;

namespace ChessClub.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // HARD TEST: If the engine thinks you are anonymous, force a challenge screen
            if (User.Identity == null || !User.Identity.IsAuthenticated)
            {
                return Challenge();
            }

            ViewBag.MemberCount = await _context.Members.CountAsync();
            ViewBag.TournamentCount = await _context.Tournaments.CountAsync();
            ViewBag.AnnouncementCount = await _context.Announcements.CountAsync();

            return View();
        }
    }
}