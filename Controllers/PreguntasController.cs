using System.Web.Mvc;
using PlataformaEvaluacionesMVC.Models;

namespace PlataformaEvaluacionesMVC.Controllers
{
    public class PreguntasController : Controller
    {
        private readonly PlataformaEvaluacionesContext db = new PlataformaEvaluacionesContext();

        [HttpPost]
        public ActionResult Crear(Pregunta pregunta)
        {
            if (Session["Usuario"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            if (ModelState.IsValid)
            {
                db.Preguntas.Add(pregunta);
                db.SaveChanges();
            }

            return RedirectToAction("Index", "Evaluaciones", new { id = pregunta.IdEvaluacion });
        }
        public ActionResult Editar(int id)
        {
            if (Session["Usuario"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            var pregunta = db.Preguntas.Find(id);
            return View(pregunta);
        }
        [HttpPost]
        public ActionResult Editar(Pregunta pregunta)
        {
            if (Session["Usuario"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            if (ModelState.IsValid)
            {
                db.Entry(pregunta).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
            }

            return RedirectToAction("Index", "Evaluaciones", new { id = pregunta.IdEvaluacion });
        }

        public ActionResult Eliminar(int id)
        {
            if (Session["Usuario"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            var pregunta = db.Preguntas.Find(id);
            int idEval = pregunta.IdEvaluacion;

            db.Preguntas.Remove(pregunta);
            db.SaveChanges();

            return RedirectToAction("Index", "Evaluaciones", new { id = idEval });
        }
    }
}