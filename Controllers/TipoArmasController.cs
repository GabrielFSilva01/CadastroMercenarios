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
    public class TipoArmasController : Controller
    {
        private readonly Contexto _context;

        public TipoArmasController(Contexto context)
        {
            _context = context;
        }

        // GET: TipoArmas
        public async Task<IActionResult> Index()
        {
            return View(await _context.TipoArmas.ToListAsync());
        }

        // GET: TipoArmas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoArma = await _context.TipoArmas
                .FirstOrDefaultAsync(m => m.IdTipoArma == id);
            if (tipoArma == null)
            {
                return NotFound();
            }

            return View(tipoArma);
        }

        // GET: TipoArmas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TipoArmas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdTipoArma,DescricaoTipoArma,QuantidadeArmas")] TipoArma tipoArma)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tipoArma);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tipoArma);
        }

        // GET: TipoArmas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoArma = await _context.TipoArmas.FindAsync(id);
            if (tipoArma == null)
            {
                return NotFound();
            }
            return View(tipoArma);
        }

        // POST: TipoArmas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdTipoArma,DescricaoTipoArma,QuantidadeArmas")] TipoArma tipoArma)
        {
            if (id != tipoArma.IdTipoArma)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tipoArma);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TipoArmaExists(tipoArma.IdTipoArma))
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
            return View(tipoArma);
        }

        // GET: TipoArmas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoArma = await _context.TipoArmas
                .FirstOrDefaultAsync(m => m.IdTipoArma == id);
            if (tipoArma == null)
            {
                return NotFound();
            }

            return View(tipoArma);
        }

        // POST: TipoArmas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tipoArma = await _context.TipoArmas.FindAsync(id);
            if (tipoArma != null)
            {
                _context.TipoArmas.Remove(tipoArma);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TipoArmaExists(int id)
        {
            return _context.TipoArmas.Any(e => e.IdTipoArma == id);
        }
    }
}
