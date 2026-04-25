using PlataformaEvaluacionesMVC.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace PlataformaEvaluacionesMVC.Controllers
{
    public class ResolverEvaluacionController : Controller
    {
        private readonly PlataformaEvaluacionesContext db = new PlataformaEvaluacionesContext();

        // GET: ResolverEvaluacion
        public ActionResult Index(int? id)
        {
            if (Session["Usuario"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            ViewBag.Evaluaciones = db.Evaluaciones
                                     .OrderBy(e => e.Nombre)
                                     .ToList();

            var vm = new ResolverEvaluacionVM();

            if (!id.HasValue || id.Value <= 0)
            {
                return View(vm);
            }
                        
            string usuario = Session["Usuario"].ToString();

            var evaluacion = db.Evaluaciones
                               .FirstOrDefault(e => e.IdEvaluacion == id.Value);

            if (evaluacion == null)
            {
                TempData["msg"] = "La evaluación no existe.";
                return View(vm);
            }

            var preguntas = db.Preguntas
                              .Where(p => p.IdEvaluacion == id.Value)
                              .OrderBy(p => p.IdPregunta)
                              .ToList();

            if (!preguntas.Any())
            {
                TempData["msg"] = "Esta evaluación no tiene preguntas.";
                return View(vm);
            }

            var idsPreguntas = preguntas.Select(p => p.IdPregunta).ToList();

            bool yaRespondida = db.Respuestas
                                  .Any(r => idsPreguntas.Contains(r.IdPregunta) &&
                                            r.Usuario == usuario);

            if (yaRespondida)
            {
                TempData["msg"] = "Ya has respondido esta evaluación.";
                return RedirectToAction("Index");
            }

            vm.IdEvaluacion = evaluacion.IdEvaluacion;
            vm.NombreEvaluacion = evaluacion.Nombre;
            vm.Categoria = evaluacion.Categoria;
            vm.Preguntas = preguntas;

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Enviar(ResolverEvaluacionVM model)
        {
            if (Session["Usuario"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            try
            {                
                string usuario = Session["Usuario"].ToString();

                if (model == null || model.IdEvaluacion <= 0)
                {
                    TempData["msg"] = "No se recibió la evaluación.";
                    return RedirectToAction("Index");
                }

                var evaluacion = db.Evaluaciones
                                   .FirstOrDefault(e => e.IdEvaluacion == model.IdEvaluacion);

                if (evaluacion == null)
                {
                    TempData["msg"] = "La evaluación no existe.";
                    return RedirectToAction("Index");
                }

                var preguntas = db.Preguntas
                                  .Where(p => p.IdEvaluacion == model.IdEvaluacion)
                                  .OrderBy(p => p.IdPregunta)
                                  .ToList();

                if (!preguntas.Any())
                {
                    TempData["msg"] = "Esta evaluación no tiene preguntas.";
                    return RedirectToAction("Index");
                }

                var idsPreguntas = preguntas.Select(p => p.IdPregunta).ToList();

                bool yaRespondida = db.Respuestas
                                      .Any(r => idsPreguntas.Contains(r.IdPregunta) &&
                                                r.Usuario == usuario);

                if (yaRespondida)
                {
                    TempData["msg"] = "Ya has respondido esta evaluación.";
                    return RedirectToAction("Index");
                }

                int agregadas = 0;

                foreach (var pregunta in preguntas)
                {
                    string nombreCampo = "Respuestas[" + pregunta.IdPregunta + "]";
                    string textoRespuesta = Request.Form[nombreCampo];

                    if (string.IsNullOrWhiteSpace(textoRespuesta))
                    {
                        continue;
                    }

                    var nuevaRespuesta = new RespuestaAlumno
                    {
                        IdPregunta = pregunta.IdPregunta,
                        Usuario = usuario,
                        Respuesta = textoRespuesta.Trim(),
                        Fecha = DateTime.Now
                    };

                    db.Respuestas.Add(nuevaRespuesta);
                    agregadas++;
                }

                if (agregadas == 0)
                {
                    TempData["msg"] = "Debe escribir al menos una respuesta.";
                    return RedirectToAction("Index", new { id = model.IdEvaluacion });
                }

                int guardados = db.SaveChanges();

                TempData["msg"] = "Respuestas enviadas correctamente. Guardadas: " + guardados;
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["msg"] = "Ocurrió un error al guardar: " + ex.Message;
                return RedirectToAction("Index", new { id = model.IdEvaluacion });
            }
        }
    }
}
