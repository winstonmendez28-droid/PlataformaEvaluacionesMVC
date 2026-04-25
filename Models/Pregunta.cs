using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PlataformaEvaluacionesMVC.Models
{
    public class Pregunta
    {
        [Key]
        public int IdPregunta { get; set; }

        [Required]
        public int IdEvaluacion { get; set; }

        [Required(ErrorMessage = "El enunciado es obligatorio")]
        [StringLength(500)]
        public string Enunciado { get; set; }

        [Range(1, 100, ErrorMessage = "El puntaje debe estar entre 1 y 100")]
        public int Puntaje { get; set; }

        // Relación: Una Pregunta pertenece a una Evaluación
        public virtual Evaluacion Evaluacion { get; set; }

        // Relación: Una Pregunta tiene muchas Respuestas
        public virtual ICollection<RespuestaAlumno> Respuestas { get; set; }
    }
}