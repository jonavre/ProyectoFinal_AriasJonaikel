using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal_AriasJonaikel.Models
{
    public class Docente
    {
        [Key]
        public int IdDocente { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [EmailAddress]
        public string Correo { get; set; }
    }
}