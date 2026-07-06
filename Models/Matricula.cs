using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoFinal_AriasJonaikel.Models
{
    public class Matricula
    {
        [Key]
        public int IdMatricula { get; set; }

        public DateTime Fecha { get; set; }

        public string EstudianteId { get; set; }

        public int IdCurso { get; set; }

        [ForeignKey("IdCurso")]
        public Curso? Curso { get; set; }
    }
}