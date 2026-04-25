using System.Data.Entity;
using PlataformaEvaluacionesMVC.Models;

namespace PlataformaEvaluacionesMVC.Models
{
    public class PlataformaEvaluacionesContext : DbContext
    {
        public PlataformaEvaluacionesContext() : base("name=PlataformaEvaluacionesDB")
        {
        }

        public DbSet<Evaluacion> Evaluaciones { get; set; }
        public DbSet<Pregunta> Preguntas { get; set; }
        public DbSet<RespuestaAlumno> Respuestas { get; set; }
    }
}