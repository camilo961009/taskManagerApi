using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Entities;

namespace TaskManagerApi.Data
{
    public class TaskManagerDbContext : DbContext
    {
        public TaskManagerDbContext(DbContextOptions<TaskManagerDbContext> options)
            : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Tarea> Tareas
        {
            get; set;
        }
        // Ejemplo:
        // public DbSet<Tarea> Tareas { get; set; }
        // public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configuración adicional si necesitas
        }
    }
}