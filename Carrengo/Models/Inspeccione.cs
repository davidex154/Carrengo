using System;
using System.Collections.Generic;

namespace Carrengo.Models;

public partial class Inspeccione
{
    public int IdInspeccion { get; set; }

    public int? IdRenta { get; set; }

    public int? IdEmpleado { get; set; }

    public DateTime? FechaInspeccion { get; set; }

    public string Tipo { get; set; } = null!;

    public string? Combustible { get; set; }

    public int? Kilometraje { get; set; }

    public string? Observaciones { get; set; }

    public string? Danios { get; set; }

    public string? RutaFotos { get; set; }

    public virtual ICollection<Devolucione> Devoluciones { get; set; } = new List<Devolucione>();

    public virtual Empleado? IdEmpleadoNavigation { get; set; }

    public virtual Renta? IdRentaNavigation { get; set; }
}
