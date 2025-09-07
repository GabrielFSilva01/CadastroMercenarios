using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CadastroMercenarios.Models;

namespace CadastroMercenarios.Controllers
{
    public class MercenariosController : Controller
    {
        private readonly Contexto _context;

        public MercenariosController(Contexto context)
        {
            _context = context;
        }

        // GET: Mercenarios
        public async Task<IActionResult> Index()
        {
            return View(await _context.Mercenarios.ToListAsync());
        }

        // GET: Mercenarios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mercenario = await _context.Mercenarios
                .FirstOrDefaultAsync(m => m.IdMerc == id);
            if (mercenario == null)
            {
                return NotFound();
            }

            return View(mercenario);
        }

        // GET: Mercenarios/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Mercenarios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdMerc,AltMerc,PesoMerc,Nacionalidade,NomeMerc,EstiloLuta,PericiaArmas")] Mercenario mercenario)
        {
            if (ModelState.IsValid)
            {
                _context.Add(mercenario);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(mercenario);
        }

        // GET: Mercenarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mercenario = await _context.Mercenarios.FindAsync(id);
            if (mercenario == null)
            {
                return NotFound();
            }
            return View(mercenario);
        }

        // POST: Mercenarios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdMerc,AltMerc,PesoMerc,Nacionalidade,NomeMerc,EstiloLuta,PericiaArmas")] Mercenario mercenario)
        {
            if (id != mercenario.IdMerc)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(mercenario);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MercenarioExists(mercenario.IdMerc))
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
            return View(mercenario);
        }

        // GET: Mercenarios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mercenario = await _context.Mercenarios
                .FirstOrDefaultAsync(m => m.IdMerc == id);
            if (mercenario == null)
            {
                return NotFound();
            }

            return View(mercenario);
        }

        // POST: Mercenarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mercenario = await _context.Mercenarios.FindAsync(id);
            if (mercenario != null)
            {
                _context.Mercenarios.Remove(mercenario);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MercenarioExists(int id)
        {
            return _context.Mercenarios.Any(e => e.IdMerc == id);
        }
    }
}
