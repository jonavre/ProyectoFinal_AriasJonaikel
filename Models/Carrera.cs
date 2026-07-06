using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal_AriasJonaikel.Models
{
    public class Carrera
    {
        [Key]
        public int IdCarrera { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [StringLength(250)]
        public string? Descripcion { get; set; }
    }
}