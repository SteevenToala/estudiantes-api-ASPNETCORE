using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Estudiante
    {
        public int id { get; set; }
        public string cedula { get; set; } = "";
        public string nombres { get; set; } = "";
        public string apellidos { get; set; } = "";
        public string direccion { get; set; } = "";
        public int edad { get; set; }
    }
}
