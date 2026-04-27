using CrudUsuarios.Data;
using CrudUsuarios.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrudUsuarios.Controllers;

public class UsersController : Controller
{
    private readonly AppDbContext _context;

    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    // ─── INDEX: tabla con todos los usuarios ───────────────────────────────
    public async Task<IActionResult> Index()
    {
        // LINQ: trae todos los usuarios de la DB
        List<User> users = await _context.Users
            .OrderBy(u => u.Id)
            .ToListAsync();

        return View(users);
    }

    // ─── DETAILS ───────────────────────────────────────────────────────────
    public async Task<IActionResult> Details(int id)
    {
        // LINQ: busca por Id exacto
        User? user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null) return NotFound();

        return View(user);
    }

    // ─── CREATE GET ────────────────────────────────────────────────────────
    public IActionResult Create()
    {
        return View();
    }

    // ─── CREATE POST ───────────────────────────────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(User user)
    {
        if (!ModelState.IsValid) return View(user);

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // ─── EDIT GET ──────────────────────────────────────────────────────────
    public async Task<IActionResult> Edit(int id)
    {
        User? user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null) return NotFound();

        return View(user);
    }

    // ─── EDIT POST ─────────────────────────────────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, User user)
    {
        if (id != user.Id) return BadRequest();
        if (!ModelState.IsValid) return View(user);

        _context.Users.Update(user);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // ─── DELETE GET ────────────────────────────────────────────────────────
    public async Task<IActionResult> Delete(int id)
    {
        User? user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null) return NotFound();

        return View(user);
    }

    // ─── DELETE POST ───────────────────────────────────────────────────────
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        User? user = await _context.Users.FindAsync(id);

        if (user != null)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
