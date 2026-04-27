using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebAppEncuesta.Data;
using WebAppEncuesta.Models;

namespace WebAppEncuesta.Controllers
{
    public class OpcionesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OpcionesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Opciones
        public async Task<IActionResult> Index()
        {
            return View(await _context.opciones.ToListAsync());
        }

        // GET: Opciones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var opcion = await _context.opciones
                .FirstOrDefaultAsync(m => m.Id == id);
            if (opcion == null)
            {
                return NotFound();
            }

            return View(opcion);
        }

        // GET: Opciones/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Opciones/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Descripcion")] Opcion opcion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(opcion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(opcion);
        }

        // GET: Opciones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var opcion = await _context.opciones.FindAsync(id);
            if (opcion == null)
            {
                return NotFound();
            }
            return View(opcion);
        }

        // POST: Opciones/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Descripcion")] Opcion opcion)
        {
            if (id != opcion.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(opcion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OpcionExists(opcion.Id))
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
            return View(opcion);
        }

        // GET: Opciones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var opcion = await _context.opciones
                .FirstOrDefaultAsync(m => m.Id == id);
            if (opcion == null)
            {
                return NotFound();
            }

            return View(opcion);
        }

        // POST: Opciones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var opcion = await _context.opciones.FindAsync(id);
            if (opcion != null)
            {
                _context.opciones.Remove(opcion);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OpcionExists(int id)
        {
            return _context.opciones.Any(e => e.Id == id);
        }
    }
}
