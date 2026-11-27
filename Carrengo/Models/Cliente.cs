using System;
using System.Collections.Generic;

namespace Carrengo.Models;

public partial class Cliente
{
    public int IdCliente { get; set; }

    public string Nombre { get; set; } = null!;

    public DateOnly FechaNacimiento { get; set; }

    public string? Sexo { get; set; }

    public string? Dui { get; set; }

    public string? Pasaporte { get; set; }

    public string? NumeroLicencia { get; set; }

    public DateOnly? FechaVencimientoLicencia { get; set; }

    public string Telefono { get; set; } = null!;

    public string? TelefonoAdicional { get; set; }

    public string? Email { get; set; }

    public string? DireccionCompleta { get; set; }

    public string? TipoSangre { get; set; }

    public string? Padecimientos { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public virtual ICollection<Renta> Renta { get; set; } = new List<Renta>();
}
