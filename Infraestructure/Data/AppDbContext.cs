using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace Infraestructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) :
        base(options)
        { }
        public DbSet<Estudiante> Estudiantes => Set<Estudiante>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Estudiante>(e =>
            {
                e.ToTable("estudiantes");
                e.HasKey(x => x.id);
                e.Property(x => x.cedula).HasMaxLength(10).IsRequired();
                e.Property(x => x.nombres).HasMaxLength(100).IsRequired();
                e.Property(x => x.apellidos).HasMaxLength(100).IsRequired();
                e.Property(x => x.direccion).HasMaxLength(100).IsRequired();
                e.Property(x => x.fechaNacimiento).HasColumnType("date").IsRequired();
            });
        }
    }
}
