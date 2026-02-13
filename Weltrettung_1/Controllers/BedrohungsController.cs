using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Weltrettung_1.Models;

namespace Weltrettung_1.Controllers
{
    public class BedrohungsController : Controller
    {
        private readonly HeldenDBContext _context;

        public BedrohungsController(HeldenDBContext context)
        {
            _context = context;
        }

        // GET: Bedrohungs
        public async Task<IActionResult> Index()
        {
            var heldenDBContext = _context.Bedrohung.Include(b => b.Aggressor);
            return View(await heldenDBContext.ToListAsync());
        }

        // GET: Bedrohungs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bedrohung = await _context.Bedrohung
                .Include(b => b.Aggressor)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (bedrohung == null)
            {
                return NotFound();
            }

            return View(bedrohung);
        }

        // GET: Bedrohungs/Create
        public IActionResult Create()
        {
            ViewData["AggressorID"] = new SelectList(_context.Aggressor, "ID", "ID");
            return View();
        }

        // POST: Bedrohungs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,BedrohungsName,Existiert,AggressorID,HeldID")] Bedrohung bedrohung)
        {
            if (ModelState.IsValid)
            {
                _context.Add(bedrohung);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AggressorID"] = new SelectList(_context.Aggressor, "ID", "ID", bedrohung.AggressorID);
            return View(bedrohung);
        }

        // GET: Bedrohungs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bedrohung = await _context.Bedrohung.FindAsync(id);
            if (bedrohung == null)
            {
                return NotFound();
            }
            ViewData["AggressorID"] = new SelectList(_context.Aggressor, "ID", "ID", bedrohung.AggressorID);
            return View(bedrohung);
        }

        // POST: Bedrohungs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,BedrohungsName,Existiert,AggressorID,HeldID")] Bedrohung bedrohung)
        {
            if (id != bedrohung.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bedrohung);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BedrohungExists(bedrohung.ID))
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
            ViewData["AggressorID"] = new SelectList(_context.Aggressor, "ID", "ID", bedrohung.AggressorID);
            return View(bedrohung);
        }

        // GET: Bedrohungs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bedrohung = await _context.Bedrohung
                .Include(b => b.Aggressor)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (bedrohung == null)
            {
                return NotFound();
            }

            return View(bedrohung);
        }

        // POST: Bedrohungs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bedrohung = await _context.Bedrohung.FindAsync(id);
            if (bedrohung != null)
            {
                _context.Bedrohung.Remove(bedrohung);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BedrohungExists(int id)
        {
            return _context.Bedrohung.Any(e => e.ID == id);
        }
    }
}
