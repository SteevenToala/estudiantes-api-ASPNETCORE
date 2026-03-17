using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain.Entities
{
    public class Estudiante
    {
        public int id { get; set; }

        [Required]
        [StringLength(10)]
        public string cedula { get; set; } = "";

        [Required]
        [StringLength(100)]
        public string nombres { get; set; } = "";

        [Required]
        [StringLength(100)]
        public string apellidos { get; set; } = "";

        [Required]
        [StringLength(100)]
        public string direccion { get; set; } = "";

        [Required]
        public DateTime fechaNacimiento { get; set; }
    }
}
