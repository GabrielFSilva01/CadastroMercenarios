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
    public class ArmasController : Controller
    {
        private readonly Contexto _context;

        public ArmasController(Contexto context)
        {
            _context = context;
        }

        // GET: Armas
        public async Task<IActionResult> Index()
        {
            return View(await _context.Armas.ToListAsync());
        }

        // GET: Armas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var armas = await _context.Armas
                .FirstOrDefaultAsync(m => m.IdArma == id);
            if (armas == null)
            {
                return NotFound();
            }

            return View(armas);
        }

        // GET: Armas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Armas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdArma,DescricaoArma,tipoArma")] Armas armas)
        {
            if (ModelState.IsValid)
            {
                _context.Add(armas);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(armas);
        }

        // GET: Armas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var armas = await _context.Armas.FindAsync(id);
            if (armas == null)
            {
                return NotFound();
            }
            return View(armas);
        }

        // POST: Armas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdArma,DescricaoArma,tipoArma")] Armas armas)
        {
            if (id != armas.IdArma)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(armas);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ArmasExists(armas.IdArma))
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
            return View(armas);
        }

        // GET: Armas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var armas = await _context.Armas
                .FirstOrDefaultAsync(m => m.IdArma == id);
            if (armas == null)
            {
                return NotFound();
            }

            return View(armas);
        }

        // POST: Armas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var armas = await _context.Armas.FindAsync(id);
            if (armas != null)
            {
                _context.Armas.Remove(armas);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ArmasExists(int id)
        {
            return _context.Armas.Any(e => e.IdArma == id);
        }
    }
}
