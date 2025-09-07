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
    public class MissoesController : Controller
    {
        private readonly Contexto _context;

        public MissoesController(Contexto context)
        {
            _context = context;
        }

        // GET: Missoes
        public async Task<IActionResult> Index()
        {
            return View(await _context.Missoes.ToListAsync());
        }

        // GET: Missoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var missao = await _context.Missoes
                .FirstOrDefaultAsync(m => m.IdMissao == id);
            if (missao == null)
            {
                return NotFound();
            }

            return View(missao);
        }

        // GET: Missoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Missoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdMissao,NomeMissao,LocalMissao,DescricaoMissao,DataMissao,RecompensaMissao,GravidadeMissao")] Missao missao)
        {
            if (ModelState.IsValid)
            {
                _context.Add(missao);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(missao);
        }

        // GET: Missoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var missao = await _context.Missoes.FindAsync(id);
            if (missao == null)
            {
                return NotFound();
            }
            return View(missao);
        }

        // POST: Missoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdMissao,NomeMissao,LocalMissao,DescricaoMissao,DataMissao,RecompensaMissao,GravidadeMissao")] Missao missao)
        {
            if (id != missao.IdMissao)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(missao);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MissaoExists(missao.IdMissao))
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
            return View(missao);
        }

        // GET: Missoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var missao = await _context.Missoes
                .FirstOrDefaultAsync(m => m.IdMissao == id);
            if (missao == null)
            {
                return NotFound();
            }

            return View(missao);
        }

        // POST: Missoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var missao = await _context.Missoes.FindAsync(id);
            if (missao != null)
            {
                _context.Missoes.Remove(missao);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MissaoExists(int id)
        {
            return _context.Missoes.Any(e => e.IdMissao == id);
        }
    }
}
