using System.Collections.Generic;

namespace PlataformaEvaluacionesMVC.Models
{
    public class ResolverEvaluacionVM
    {
        public int IdEvaluacion { get; set; }
        public string NombreEvaluacion { get; set; }
        public string Categoria { get; set; }

        public List<Pregunta> Preguntas { get; set; }
        public Dictionary<int, string> Respuestas { get; set; }

        public ResolverEvaluacionVM()
        {
            Preguntas = new List<Pregunta>();
            Respuestas = new Dictionary<int, string>();
        }
    }
}