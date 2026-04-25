using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlataformaEvaluacionesMVC.Models
{
    [Table("Respuestas")]
    public class RespuestaAlumno
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("IdRespuesta")]
        public int Id { get; set; }

        [Column("IdPregunta")]
        public int IdPregunta { get; set; }

        [Column("Usuario")]
        public string Usuario { get; set; }

        [Column("RespuestaTexto")]
        public string Respuesta { get; set; }

        [Column("FechaRespuesta")]
        public DateTime Fecha { get; set; }

        [ForeignKey("IdPregunta")]
        public virtual Pregunta Pregunta { get; set; }
    }
}