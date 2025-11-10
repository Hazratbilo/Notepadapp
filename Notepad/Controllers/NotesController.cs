using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notepad.Context;
using Notepad.Models;

namespace Notepad.Controllers
{

    public class NotesController : Controller
    {
        private readonly NoteContext _Context;

public NotesController(NoteContext context)
        {
            _Context = context;
        }

        public async Task<IActionResult> Index()
        {
            var notes = await _Context.Notes.ToListAsync();
            return View(notes);
        }

    
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Note note)
        {
            if (ModelState.IsValid)
            {
                _Context.Add(note);
                await _Context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(note);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var note = await _Context.Notes.FindAsync(id);
            if (note == null)
            {
                return NotFound();
            }
            return View(note);
        }
[HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Note note)
        {
            if (id != note.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _Context.Update(note);
                    await _Context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _Context.Notes.AnyAsync(n => n.Id == id))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(note);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var note = await _Context.Notes.FirstOrDefaultAsync(i => i.Id == id);
            if (note == null)
                return NotFound();

            return View(note);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var note = await _Context.Notes.FindAsync(id);
            if (note != null)
            {
                _Context.Notes.Remove(note);
                await _Context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var note = await _Context.Notes.FirstOrDefaultAsync(i => i.Id == id);
            if (note == null)
            {
                return NotFound();
            }

            return View(note);
        }

    }
}
