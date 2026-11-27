using System;
using System.Collections.Generic;

namespace Carrengo.Models;

public partial class Seguro
{
    public int IdSeguro { get; set; }

    public int? IdProveedor { get; set; }

    public string Tipo { get; set; } = null!;

    public decimal Costo { get; set; }

    public string? Cobertura { get; set; }

    public string? Descripcion { get; set; }

    public string? NumeroPoliza { get; set; }

    public DateOnly? FechaVigenciaInicio { get; set; }

    public DateOnly? FechaVigenciaFin { get; set; }

    public bool? Activo { get; set; }

    public virtual Proveedore? IdProveedorNavigation { get; set; }

    public virtual ICollection<Renta> Renta { get; set; } = new List<Renta>();
}
