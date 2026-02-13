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
    public class WeltenrettersController : Controller
    {
        private readonly HeldenDBContext _context;

        public WeltenrettersController(HeldenDBContext context)
        {
            _context = context;
        }

        // GET: Weltenretters
        public async Task<IActionResult> Index()
        {
            return View(await _context.Weltenretter.ToListAsync());
        }

        // GET: Weltenretters/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var weltenretter = await _context.Weltenretter
                .FirstOrDefaultAsync(m => m.ID == id);
            if (weltenretter == null)
            {
                return NotFound();
            }

            return View(weltenretter);
        }

        // GET: Weltenretters/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Weltenretters/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Vorname,Nachname,Email,Fähigkeit,IstVollJährig")] Weltenretter weltenretter)
        {
            if (ModelState.IsValid)
            {
                _context.Add(weltenretter);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(weltenretter);
        }

        // GET: Weltenretters/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var weltenretter = await _context.Weltenretter.FindAsync(id);
            if (weltenretter == null)
            {
                return NotFound();
            }
            return View(weltenretter);
        }

        // POST: Weltenretters/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Vorname,Nachname,Email,Fähigkeit,IstVollJährig")] Weltenretter weltenretter)
        {
            if (id != weltenretter.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(weltenretter);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!WeltenretterExists(weltenretter.ID))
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
            return View(weltenretter);
        }

        // GET: Weltenretters/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var weltenretter = await _context.Weltenretter
                .FirstOrDefaultAsync(m => m.ID == id);
            if (weltenretter == null)
            {
                return NotFound();
            }

            return View(weltenretter);
        }

        // POST: Weltenretters/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var weltenretter = await _context.Weltenretter.FindAsync(id);
            if (weltenretter != null)
            {
                _context.Weltenretter.Remove(weltenretter);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool WeltenretterExists(int id)
        {
            return _context.Weltenretter.Any(e => e.ID == id);
        }
    }
}
