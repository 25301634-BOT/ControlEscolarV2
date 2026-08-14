// Archivo: ControlEscolar.Api\Models\Localidad.cs
using System.Collections.Generic;

namespace ControlEscolar.Api.Models
{
    public class Localidad
    {
        public int IdLocalidad { get; set; }
        public string Nombre { get; set; }
        public int IdMunicipio { get; set; }
        public Municipio Municipio { get; set; }

        // Navegaciones exigidas por el mapeo en el DbContext
        public ICollection<DatosEscuela> Escuelas { get; set; } = new List<DatosEscuela>();
        public ICollection<DatosPersonales> Personas { get; set; } = new List<DatosPersonales>();
    }
}