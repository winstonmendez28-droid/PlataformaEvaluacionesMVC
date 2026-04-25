using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PlataformaEvaluacionesMVC.Models
{
    public class Evaluacion
    {
        [Key]
        public int IdEvaluacion { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La categoría es obligatoria")]
        [StringLength(50)]
        public string Categoria { get; set; }

        [DataType(DataType.Date)]
        public DateTime FechaCreacion { get; set; }

        // Relación: Una Evaluación tiene muchas Preguntas
        public virtual ICollection<Pregunta> Preguntas { get; set; }
    }
}