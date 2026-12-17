using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RevisionFinDeSession.Data;
using RevisionFinDeSession.Models;

using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace RevisionFinDeSession.Controllers
{
    public class MyTasksController : Controller
    {
        private readonly RevisionFinDeSessionContext _context;

        public MyTasksController(RevisionFinDeSessionContext context)
        {
            _context = context;
        }

        // GET: Taches
        public async Task<IActionResult> Index()
        {
            var myTasks = await _context.MyTasks.Include(t => t.Project).ToListAsync();
            return View(myTasks);
        }

        // GET: Taches/Create

        //Modifier Create GET pour Ajouter les SelectLists*
        public IActionResult Create()
        {
            //Avec ViewBag
            ViewBag.Projects = new SelectList(
                _context.Projects,
                "Id",
                "Name"
                );

            //Avec ViewData
            //ViewData["ProjectId"] = new SelectList(
            //    _context.Projects, 
            //    "Id", 
            //    "Name"

            //   );


            return View();
        }

        // POST: Taches/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MyTask tache)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tache);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            //Ajouter les SelectLists pour le cas où le modèle n'est pas valide
            ViewBag.Projects = new SelectList(
                 _context.Projects,
                 "Id",
                 "Name",
                 tache.ProjectId
    );
            return View(tache);
        }

        private bool TacheExists(int id)
        {
            return _context.MyTasks.Any(e => e.Id == id);
        }

        // TODO: Ajouter une méthode Complete pour marquer une tâche comme complétée et retourner un JsonResult
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Complete(int id)
        {
            var myTask = await _context.MyTasks.FindAsync(id);

            if (myTask == null)
            {
                return NotFound();
            }

            myTask.CompletionDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Json(
                myTask.CompletionDate.Value.ToShortDateString()
            );
        }
        // TODO: Ajouter une méthode Delete pour supprimer une tâche
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var myTask = await _context.MyTasks.FindAsync(id);

            if (myTask == null)
            {
                return NotFound();
            }

            _context.MyTasks.Remove(myTask);

            await _context.SaveChangesAsync();

            return Ok();
        }

    }
}
