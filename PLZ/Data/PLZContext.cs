using Microsoft.EntityFrameworkCore;
using PLZ.Models;

namespace PLZ.Data
{
    public class PLZContext : DbContext
    {
        public PLZContext(DbContextOptions<PLZContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Actividad> Actividad { get; set; }
        public DbSet<TipoActividad> TipoActividad { get; set; }
        public DbSet<Actividades> Actividades { get; set; }
        public DbSet<Recordatorio> Recordatorios { get; set; }
        public DbSet<Meta> Metas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>().ToTable("USUARIOS");
            modelBuilder.Entity<Actividad>().ToTable("ACTIVIDAD");
            modelBuilder.Entity<TipoActividad>().ToTable("TIPO_ACTIVIDAD");
            modelBuilder.Entity<Actividades>().ToTable("ACTIVIDADES");
            modelBuilder.Entity<Recordatorio>().ToTable("RECORDATORIOS");
            modelBuilder.Entity<Meta>().ToTable("METAS");
        }
    }
}