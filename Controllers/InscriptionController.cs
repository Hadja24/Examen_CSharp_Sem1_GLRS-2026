using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppInscription.Data;
using WebAppInscription.Models;
using System.Linq;
using System.Threading.Tasks;

namespace WebAppInscription.Controllers
{
    public class InscriptionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InscriptionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Inscription
        public async Task<IActionResult> Index()
        {
            var inscriptions = await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.AnneeScolaire)
                .Include(i => i.Classe)
                .OrderByDescending(i => i.Date)
                .ToListAsync();

            return View(inscriptions);
        }

        // GET: Inscription/Create
        public IActionResult Create()
        {
            ViewBag.Etudiants = _context.Etudiants.OrderBy(e => e.Nom).ToList();
            ViewBag.AnneesScolaires = _context.AnneeScolaires
                .Where(a => a.Statut == Statut.EN_COURS)
                .OrderByDescending(a => a.Code)
                .ToList();
            ViewBag.Classes = _context.Classes.OrderBy(c => c.Libelle).ToList();

            return View();
        }

        // POST: Inscription/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Date,Montant,EtudiantId,AnneeScolaireId,ClasseId")] Inscription inscription)
        {
            if (ModelState.IsValid)
            {
                _context.Add(inscription);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Inscription créée avec succès!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Etudiants = _context.Etudiants.OrderBy(e => e.Nom).ToList();
            ViewBag.AnneesScolaires = _context.AnneeScolaires
                .Where(a => a.Statut == Statut.EN_COURS)
                .OrderByDescending(a => a.Code)
                .ToList();
            ViewBag.Classes = _context.Classes.OrderBy(c => c.Libelle).ToList();

            return View(inscription);
        }

        // GET: Inscription/ListeParClasse
        public async Task<IActionResult> ListeParClasse(int? classeId)
        {
            ViewBag.Classes = await _context.Classes.OrderBy(c => c.Libelle).ToListAsync();

            IQueryable<Inscription> query = _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.AnneeScolaire)
                .Include(i => i.Classe);

            if (classeId.HasValue && classeId > 0)
            {
                query = query.Where(i => i.ClasseId == classeId.Value);
                ViewBag.SelectedClasse = await _context.Classes.FindAsync(classeId.Value);
            }

            var inscriptions = await query.OrderBy(i => i.Etudiant!.Nom).ToListAsync();

            return View(inscriptions);
        }

        // GET: Inscription/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inscription = await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.AnneeScolaire)
                .Include(i => i.Classe)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (inscription == null)
            {
                return NotFound();
            }

            return View(inscription);
        }

        // GET: Inscription/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inscription = await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.AnneeScolaire)
                .Include(i => i.Classe)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (inscription == null)
            {
                return NotFound();
            }

            return View(inscription);
        }

        // POST: Inscription/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var inscription = await _context.Inscriptions.FindAsync(id);
            if (inscription != null)
            {
                _context.Inscriptions.Remove(inscription);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Inscription supprimée avec succès!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
