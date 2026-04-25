using System.ComponentModel.DataAnnotations;

namespace PlataformaEvaluacionesMVC.Models
{
    public class LoginViewModel
    {
        [Required]
        [Display(Name = "Usuario")]
        public string Usuario { get; set; }

        [Required]
        [Range(10, 100, ErrorMessage = "Edad inválida")]
        [Display(Name = "Edad")]
        public int Edad { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Correo Electrónico")]
        public string Correo { get; set; }

        [Required]
        [Display(Name = "Rol")]
        public string Rol { get; set; }
    }
}