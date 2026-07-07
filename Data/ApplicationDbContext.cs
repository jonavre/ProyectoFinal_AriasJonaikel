using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AriasJonaikel.Models;

namespace ProyectoFinal_AriasJonaikel.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Carrera> Carreras { get; set; }

        public DbSet<Curso> Cursos { get; set; }

        public DbSet<Docente> Docentes { get; set; }

        public DbSet<Matricula> Matriculas { get; set; }

        public DbSet<Estudiante> Estudiantes { get; set; }
    }
}