using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using PlataformaEvaluacionesMVC.Models;

namespace PlataformaEvaluacionesMVC.Controllers
{
    public class EvaluacionesController : Controller
    {
        private readonly PlataformaEvaluacionesContext db = new PlataformaEvaluacionesContext();

        // GET: Evaluaciones
        public ActionResult Index(int? id)
        {
            if (Session["Usuario"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            ViewBag.Categorias = new List<string>
            {
                "Desarrollo de la Plataforma WEB",
                "Fisica II",
                "Matemática IV",
                "Programación II",
            };

        ViewBag.Evaluaciones = db.Evaluaciones
                                 .OrderBy(e => e.Nombre)
                                 .ToList();

            Evaluacion model = new Evaluacion();

            
            // ⭐ SI NO HAY ID → DEVOLVER MODELO LIMPIO
            if (!id.HasValue || id.Value == 0)
            {
                return View(model);
            }

            // ⭐ SI HAY ID → CARGAR EVALUACIÓN
            var evaluacion = db.Evaluaciones
                       .Include(e => e.Preguntas)
                       .FirstOrDefault(e => e.IdEvaluacion == id.Value);

            if (evaluacion == null)
            {
                TempData["msg"] = "No se encontró la evaluación seleccionada.";
                return View(model);
            }

            return View(evaluacion);
        }

        [HttpPost]
        public ActionResult Index(Evaluacion model)
        {
            if (Session["Usuario"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Categorias = new List<string>
        {
            "Desarrollo de la Plataforma WEB",
            "Fisica II",
            "Matemática IV",
            "Programación II",
        };

                ViewBag.Evaluaciones = db.Evaluaciones.ToList();
                return View(model);
            }

            model.FechaCreacion = DateTime.Now;

            db.Evaluaciones.Add(model);
            db.SaveChanges();

            return RedirectToAction("Index", new { id = model.IdEvaluacion });
        }

        // GET: Evaluaciones/Details/5
        public ActionResult Details(int? id)
        {
            if (Session["Usuario"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Evaluacion evaluacion = db.Evaluaciones.Find(id);
            if (evaluacion == null)
            {
                return HttpNotFound();
            }
            return View(evaluacion);
        }

        // GET: Evaluaciones/Create
        public ActionResult Create()
        {
            if (Session["Usuario"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            return View();
        }

        // POST: Evaluaciones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IdEvaluacion,Nombre,Categoria,FechaCreacion")] Evaluacion evaluacion)
        {
            if (Session["Usuario"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            if (ModelState.IsValid)
            {
                db.Evaluaciones.Add(evaluacion);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(evaluacion);
        }

        // GET: Evaluaciones
        public ActionResult Edit(int? id)
        {
            if (Session["Usuario"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Evaluacion evaluacion = db.Evaluaciones.Find(id);
            if (evaluacion == null)
            {
                return HttpNotFound();
            }
            return View(evaluacion);
        }

        // POST: Evaluaciones
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdEvaluacion,Nombre,Categoria,FechaCreacion")] Evaluacion evaluacion)
        {
            if (Session["Usuario"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            if (ModelState.IsValid)
            {
                db.Entry(evaluacion).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(evaluacion);
        }

        // GET: Evaluaciones
        public ActionResult Delete(int? id)
        {
            if (Session["Usuario"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Evaluacion evaluacion = db.Evaluaciones.Find(id);
            if (evaluacion == null)
            {
                return HttpNotFound();
            }
            return View(evaluacion);
        }

        // POST: Evaluaciones
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (Session["Usuario"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            Evaluacion evaluacion = db.Evaluaciones.Find(id);
            db.Evaluaciones.Remove(evaluacion);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
