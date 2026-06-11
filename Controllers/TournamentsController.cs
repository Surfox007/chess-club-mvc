
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ChessClub.Models;
using ChessClub.Data;

public class TournamentsController : Controller
{
    private readonly ApplicationDbContext _context;

    public TournamentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: TOURNAMENTS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Tournaments.ToListAsync());
    }

    // GET: TOURNAMENTS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tournament = await _context.Tournaments
            .FirstOrDefaultAsync(m => m.Id == id);
        if (tournament == null)
        {
            return NotFound();
        }

        return View(tournament);
    }

    // GET: TOURNAMENTS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: TOURNAMENTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Title,EventDate,Venue,EntryFee,Status")] Tournament tournament)
    {
        if (ModelState.IsValid)
        {
            _context.Add(tournament);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(tournament);
    }

    // GET: TOURNAMENTS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tournament = await _context.Tournaments.FindAsync(id);
        if (tournament == null)
        {
            return NotFound();
        }
        return View(tournament);
    }

    // POST: TOURNAMENTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Title,EventDate,Venue,EntryFee,Status")] Tournament tournament)
    {
        if (id != tournament.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(tournament);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TournamentExists(tournament.Id))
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
        return View(tournament);
    }

    // GET: TOURNAMENTS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tournament = await _context.Tournaments
            .FirstOrDefaultAsync(m => m.Id == id);
        if (tournament == null)
        {
            return NotFound();
        }

        return View(tournament);
    }

    // POST: TOURNAMENTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var tournament = await _context.Tournaments.FindAsync(id);
        if (tournament != null)
        {
            _context.Tournaments.Remove(tournament);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool TournamentExists(int? id)
    {
        return _context.Tournaments.Any(e => e.Id == id);
    }
}
