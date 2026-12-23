using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using App_Voyage.Models;

namespace App_Voyage.Controllers
{
    [Authorize(Roles = "Admin, User")]
    public class PilotesController : Controller
    {
        private readonly BdAeroportContext _context;

        public PilotesController(BdAeroportContext context)
        {
            _context = context;
        }

        // GET: Pilotes
        public async Task<IActionResult> Index()
        {
            return View(await _context.Pilotes.ToListAsync());
        }

        // Q1: Afficher les pilotes dont le nom contient la lettre « I »
        public async Task<IActionResult> PilotesNomContientI()
        {
            var pilotes = await _context.Pilotes
                .Where(p => p.NomPil != null && p.NomPil.ToUpper().Contains("I"))
                .ToListAsync();
            return View(pilotes);
        }

        // Q2: Afficher les pilotes habitant à Rabat et touchant plus de 18000 DH
        public async Task<IActionResult> PilotesRabatSalaire()
        {
            var pilotes = await _context.Pilotes
                .Where(p => p.VilleDomicile == "Rabat" && p.Salaire > 18000)
                .ToListAsync();
            return View(pilotes);
        }

        // Q4: Afficher les pilotes triés par salaire décroissant
        public async Task<IActionResult> PilotesParSalaireDesc()
        {
            var pilotes = await _context.Pilotes
                .OrderByDescending(p => p.Salaire)
                .ToListAsync();
            return View(pilotes);
        }

        // Q5: Afficher les pilotes casablancais qui touchent moins de 20000 DH
        public async Task<IActionResult> PilotesCasablancaSalaire()
        {
            var pilotes = await _context.Pilotes
                .Where(p => p.VilleDomicile == "Casablanca" && p.Salaire < 20000)
                .ToListAsync();
            return View(pilotes);
        }

        // Q6: Rechercher un pilote par nom
        public async Task<IActionResult> RechercherParNom(string? nom)
        {
            ViewBag.Nom = nom;
            var query = _context.Pilotes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(nom))
            {
                query = query.Where(p => p.NomPil != null && p.NomPil.Contains(nom));
            }

            return View(await query.ToListAsync());
        }

        // Q7: Trier les pilotes selon la ville, puis selon le salaire
        public async Task<IActionResult> TrierParVilleEtSalaire()
        {
            var pilotes = await _context.Pilotes
                .OrderBy(p => p.VilleDomicile)
                .ThenBy(p => p.Salaire)
                .ToListAsync();
            return View(pilotes);
        }

        // Q9: Rechercher un pilote en fonction de : NomPil, PrenomPil, VilleDomicile, NumTel, Email, Salaire
        public async Task<IActionResult> RechercherMultiCriteres(string? recherche)
        {
            ViewBag.Recherche = recherche;
            var query = _context.Pilotes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                var terme = recherche.Trim();
                bool isDecimal = decimal.TryParse(terme, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal salaireVal)
                    || decimal.TryParse(terme, out salaireVal);

                query = query.Where(p =>
                    (p.NomPil != null && p.NomPil.Contains(terme)) ||
                    (p.PrenomPil != null && p.PrenomPil.Contains(terme)) ||
                    (p.VilleDomicile != null && p.VilleDomicile.Contains(terme)) ||
                    (p.NumTel != null && p.NumTel.Contains(terme)) ||
                    (p.Email != null && p.Email.Contains(terme)) ||
                    (p.Salaire != null && p.Salaire.ToString()!.Contains(terme)) ||
                    (isDecimal && p.Salaire == salaireVal));
            }

            return View(await query.ToListAsync());
        }

        // GET: Pilotes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pilote = await _context.Pilotes
                .FirstOrDefaultAsync(m => m.NumPil == id);
            if (pilote == null)
            {
                return NotFound();
            }

            return View(pilote);
        }

        // GET: Pilotes/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Pilotes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("NumPil,NomPil,PrenomPil,VilleDomicile,NumTel,Email,Salaire")] Pilote pilote)
        {
            if (ModelState.IsValid)
            {
                _context.Add(pilote);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(pilote);
        }

        // GET: Pilotes/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pilote = await _context.Pilotes.FindAsync(id);
            if (pilote == null)
            {
                return NotFound();
            }
            return View(pilote);
        }

        // POST: Pilotes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("NumPil,NomPil,PrenomPil,VilleDomicile,NumTel,Email,Salaire")] Pilote pilote)
        {
            if (id != pilote.NumPil)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pilote);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PiloteExists(pilote.NumPil))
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
            return View(pilote);
        }

        // GET: Pilotes/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pilote = await _context.Pilotes
                .FirstOrDefaultAsync(m => m.NumPil == id);
            if (pilote == null)
            {
                return NotFound();
            }

            return View(pilote);
        }

        // POST: Pilotes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pilote = await _context.Pilotes.FindAsync(id);
            if (pilote != null)
            {
                _context.Pilotes.Remove(pilote);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PiloteExists(int id)
        {
            return _context.Pilotes.Any(e => e.NumPil == id);
        }
    }
}
