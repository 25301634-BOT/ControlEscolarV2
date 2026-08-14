using System.ComponentModel.DataAnnotations.Schema;

namespace ControlEscolar.Api.Models;

public class DatosPersonales
{
    public int IdDatosP { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public DateTime FechaNacimiento { get; set; }

    public string Curp { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Telefono { get; set; } = string.Empty;

    public string Calle { get; set; } = string.Empty;

    public int? NumE { get; set; }

    public int? NumI { get; set; }

    public int? CP { get; set; }

    public int IdLocalidad { get; set; }

    public int IdGenero { get; set; }

    [ForeignKey("IdLocalidad")]
    public Localidad Localidad { get; set; } = null!;

    [ForeignKey("IdGenero")]
    public Genero Genero { get; set; } = null!;

    public Alumno Alumno { get; set; } = null!;
}