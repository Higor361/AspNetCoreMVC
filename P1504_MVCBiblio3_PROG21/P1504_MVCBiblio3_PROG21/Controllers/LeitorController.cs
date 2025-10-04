using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using P1504_MVCBiblio3_PROG21.Data;
using P1504_MVCBiblio3_PROG21.Models;

namespace P1504_MVCBiblio3_PROG21.Controllers
{
    public class LeitorController : Controller
    {
        private readonly P1504_MVCBiblio3_PROG21Context _context;

        public LeitorController(P1504_MVCBiblio3_PROG21Context context)
        {
            _context = context;
        }

        // GET: Leito
        public async Task<IActionResult> Index()
        {
             return _context.Leitores != null ?
                View(await _context.Leitores
                                    .OrderBy(e => e.IDLeitor)
                                   .ToListAsync()) :
            Problem("Não existe Leitor!!");
            ;
        }

        // GET: Leito/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var leitor = await _context.Leitores
                .FirstOrDefaultAsync(m => m.IDLeitor == id);
            if (leitor == null)
            {
                return NotFound();
            }

            return View(leitor);
        }

        // GET: Leito/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Leito/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IDLeitor,Nome,Tel,Email")] Leitor leitor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(leitor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(leitor);
        }

        // GET: Leito/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var leitor = await _context.Leitores.FindAsync(id);
            if (leitor == null)
            {
                return NotFound();
            }
            return View(leitor);
        }

        // POST: Leito/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IDLeitor,Nome,Tel,Email")] Leitor leitor)
        {
            if (id != leitor.IDLeitor)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(leitor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LeitorExists(leitor.IDLeitor))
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
            return View(leitor);
        }

        // GET: Leito/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var leitor = await _context.Leitores
                .FirstOrDefaultAsync(m => m.IDLeitor == id);
            if (leitor == null)
            {
                return NotFound();
            }

            return View(leitor);
        }

        // POST: Leito/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var leitor = await _context.Leitores.FindAsync(id);
            if (leitor != null)
            {
                _context.Leitores.Remove(leitor);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LeitorExists(int id)
        {
            return _context.Leitores.Any(e => e.IDLeitor == id);
        }
    }
}
