
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ChessClub.Models;
using ChessClub.Data;

public class AnnouncementsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AnnouncementsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: ANNOUNCEMENTS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Announcements.ToListAsync());
    }

    // GET: ANNOUNCEMENTS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var announcement = await _context.Announcements
            .FirstOrDefaultAsync(m => m.Id == id);
        if (announcement == null)
        {
            return NotFound();
        }

        return View(announcement);
    }

    // GET: ANNOUNCEMENTS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ANNOUNCEMENTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Title,Content,DatePosted,Category")] Announcement announcement)
    {
        if (ModelState.IsValid)
        {
            _context.Add(announcement);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(announcement);
    }

    // GET: ANNOUNCEMENTS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var announcement = await _context.Announcements.FindAsync(id);
        if (announcement == null)
        {
            return NotFound();
        }
        return View(announcement);
    }

    // POST: ANNOUNCEMENTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Title,Content,DatePosted,Category")] Announcement announcement)
    {
        if (id != announcement.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(announcement);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AnnouncementExists(announcement.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(announcement);
    }

    // GET: ANNOUNCEMENTS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var announcement = await _context.Announcements
            .FirstOrDefaultAsync(m => m.Id == id);
        if (announcement == null)
        {
            return NotFound();
        }

        return View(announcement);
    }

    // POST: ANNOUNCEMENTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var announcement = await _context.Announcements.FindAsync(id);
        if (announcement != null)
        {
            _context.Announcements.Remove(announcement);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool AnnouncementExists(int? id)
    {
        return _context.Announcements.Any(e => e.Id == id);
    }
}
