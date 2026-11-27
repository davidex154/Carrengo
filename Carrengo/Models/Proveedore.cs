using System;
using System.Collections.Generic;

namespace Carrengo.Models;

public partial class Proveedore
{
    public int IdProveedor { get; set; }

    public string NombreEmpresa { get; set; } = null!;

    public string? NombreContacto { get; set; }

    public string? Telefono { get; set; }

    public string? Email { get; set; }

    public string? Direccion { get; set; }

    public string? TipoServicio { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public virtual ICollection<Seguro> Seguros { get; set; } = new List<Seguro>();
}
