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
            var cedulaEnUso = await _repo.CedulaExistsAsync(estudiante.cedula);
            if (cedulaEnUso)
                throw new ArgumentException("La cédula ya existe");

            estudiante.id = 0; // seguridad
            return await _repo.AddAsync(estudiante);
        }
        public async Task UpdateAsync(int id, Estudiante estudiante)
        {
            if (id != estudiante.id) throw new ArgumentException("Id no coincide");
            Validar(estudiante);

            var cedulaEnUso = await _repo.CedulaExistsAsync(estudiante.cedula, estudiante.id);
            if (cedulaEnUso)
                throw new ArgumentException("La cédula ya existe");

            await _repo.UpdateAsync(estudiante);
        }
        public Task DeleteAsync(int id)
        {
            if (id <= 0) throw new ArgumentException("El id debe ser mayor a 0");
            return _repo.DeleteAsync(id);
        }

        private static void Validar(Estudiante e)
        {
            if (e == null) throw new ArgumentException("El estudiante es obligatorio");

            e.cedula = e.cedula?.Trim() ?? string.Empty;
            e.nombres = e.nombres?.Trim() ?? string.Empty;
            e.apellidos = e.apellidos?.Trim() ?? string.Empty;
            e.direccion = e.direccion?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(e.nombres))
                throw new ArgumentException("Los nombres son obligatorios");
            if (string.IsNullOrWhiteSpace(e.cedula))
                throw new ArgumentException("La cédula es obligatoria");
            if (string.IsNullOrWhiteSpace(e.apellidos))
                throw new ArgumentException("Los apellidos son obligatorios");
            if (string.IsNullOrWhiteSpace(e.direccion))
                throw new ArgumentException("La dirección es obligatoria");

            if (e.cedula.Length > 10)
                throw new ArgumentException("La cédula no puede exceder 10 caracteres");
            if (e.nombres.Length > 100)
                throw new ArgumentException("Los nombres no pueden exceder 100 caracteres");
            if (e.apellidos.Length > 100)
                throw new ArgumentException("Los apellidos no pueden exceder 100 caracteres");
            if (e.direccion.Length > 100)
                throw new ArgumentException("La dirección no puede exceder 100 caracteres");

            var hoy = DateTime.UtcNow.Date;
            var fechaNacimiento = e.fechaNacimiento.Date;
            var fechaMinima = hoy.AddYears(-120);

            if (fechaNacimiento > hoy)
                throw new ArgumentException("La fecha de nacimiento no puede estar en el futuro");

            if (fechaNacimiento < fechaMinima)
                throw new ArgumentException("La fecha de nacimiento no puede superar 120 años");
        }
    }
}
