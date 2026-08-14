using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace ControlEscolar.Api.Models
{
    public class Municipio
    {
        public int IdMunicipio { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public int IdEstado { get; set; }

        [ForeignKey("IdEstado")]
        public Estado Estado { get; set; } = null!;

        public ICollection<Localidad> Localidades { get; set; } = new List<Localidad>();

        public ICollection<DatosEscuela> Escuelas { get; set; } = new List<DatosEscuela>();
    }
}
