using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class EstudianteService
    {
        private readonly IEstudianteRepository _repo;
        public EstudianteService(IEstudianteRepository repo)
        {
            _repo = repo;
        }
        public Task<List<Estudiante>> GetAllAsync() => _repo.GetAllAsync();
        public Task<Estudiante?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
        public async Task<Estudiante> CreateAsync(Estudiante estudiante)
        {
            Validar(estudiante);
            estudiante.id = 0; // seguridad
            return await _repo.AddAsync(estudiante);
        }
        public async Task UpdateAsync(int id, Estudiante estudiante)
        {
            if (id != estudiante.id) throw new ArgumentException("Id no coincide");
            Validar(estudiante);
            await _repo.UpdateAsync(estudiante);
        }
        public Task DeleteAsync(int id) => _repo.DeleteAsync(id);
        private static void Validar(Estudiante e)
        {
            if (string.IsNullOrWhiteSpace(e.nombres))
                throw new ArgumentException("Nombres son obligatorias");
            if (string.IsNullOrWhiteSpace(e.cedula))
                throw new ArgumentException("Cedula es obligatoria");
            if (string.IsNullOrWhiteSpace(e.apellidos))
                throw new ArgumentException("Los Apellidos son obligatorios ");
        }
    }
}
