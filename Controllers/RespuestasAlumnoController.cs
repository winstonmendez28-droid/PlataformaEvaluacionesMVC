using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using PlataformaEvaluacionesMVC.Models;

namespace PlataformaEvaluacionesMVC.Controllers
{
    public class RespuestasAlumnoController : Controller
    {
        private readonly PlataformaEvaluacionesContext db = new PlataformaEvaluacionesContext();
        
        // LISTA SIMPLE 
        public ActionResult Index()
        {
            if (Session["Usuario"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            var respuestas = db.Respuestas
                               .Include(r => r.Pregunta)
                               .ToList();

            return View(respuestas);
        }
        
        // SELECCIONAR EVALUACIÓN       
        public ActionResult SeleccionarEvaluacion()
        {
            if (Session["Usuario"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            var evaluacionesConRespuestas = db.Respuestas
                .Include(r => r.Pregunta)
                .Where(r => r.Pregunta != null)
                .Select(r => r.Pregunta.Evaluacion)
                .Distinct()
                .ToList();

            ViewBag.Evaluaciones = evaluacionesConRespuestas;
            return View();
        }

        // RESULTADOS POR EVALUACIÓN
        public ActionResult Resultados(int? id)
        {
            if (Session["Usuario"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            string usuario = Session["Usuario"].ToString();

            if (!id.HasValue)
            {
                var evaluacionesConRespuestas = db.Respuestas
                    .Include(r => r.Pregunta)
                    .Where(r => r.Pregunta != null)
                    .Select(r => r.Pregunta.Evaluacion)
                    .Distinct()
                    .ToList();

                ViewBag.Evaluaciones = evaluacionesConRespuestas;
                return View("SeleccionarEvaluacion");
            }

            var evaluacion = db.Evaluaciones.Find(id.Value);
            if (evaluacion == null)
            {
                return HttpNotFound();
            }                     

            // Cargar solo respuestas de ESTA evaluación y de ESTE usuario
            var respuestas = db.Respuestas
                .Include(r => r.Pregunta)
                .Where(r => r.Pregunta != null
                         && r.Pregunta.IdEvaluacion == id.Value
                         && r.Usuario == usuario)
                .OrderBy(r => r.IdPregunta)
                .ToList();


            ViewBag.Evaluacion = evaluacion;

            return View(respuestas);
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