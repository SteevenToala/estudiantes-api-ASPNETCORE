using Domain.Entities;
using Infraestructure.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Domain.Interfaces;

namespace Infraestructure.Repositories
{
    public class EstudianteRepository:IEstudianteRepository
    {
        private readonly AppDbContext _context;
        public EstudianteRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Estudiante>> GetAllAsync()
       => await _context.Estudiantes.AsNoTracking().ToListAsync();
        public async Task<Estudiante?> GetByIdAsync(int id)
       => await _context.Estudiantes.FindAsync(id);
        public async Task<bool> CedulaExistsAsync(string cedula, int? excludingId = null)
        {
            var query = _context.Estudiantes.AsNoTracking().Where(x => x.cedula == cedula);
            if (excludingId.HasValue)
            {
                query = query.Where(x => x.id != excludingId.Value);
            }

            return await query.AnyAsync();
        }
        public async Task<Estudiante> AddAsync(Estudiante estudiante)
        {
            _context.Estudiantes.Add(estudiante);
            await _context.SaveChangesAsync();
            return estudiante;
        }
        public async Task UpdateAsync(Estudiante estudiante)
        {
            var exists = await _context.Estudiantes.AnyAsync(x => x.id == estudiante.id);
            if (!exists)
                throw new KeyNotFoundException("Estudiante no encontrado");

            _context.Estudiantes.Update(estudiante);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var p = await _context.Estudiantes.FindAsync(id);
            if (p == null)
                throw new KeyNotFoundException("Estudiante no encontrado");

            _context.Estudiantes.Remove(p);
            await _context.SaveChangesAsync();
        }
    }
}
