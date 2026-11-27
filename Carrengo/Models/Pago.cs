using System;
using System.Collections.Generic;

namespace Carrengo.Models;

public partial class Pago
{
    public int IdPago { get; set; }

    public int? IdRenta { get; set; }

    public DateTime? FechaPago { get; set; }

    public string? FormaPago { get; set; }

    public string? TipoPago { get; set; }

    public decimal Monto { get; set; }

    public decimal? Impuestos { get; set; }

    public decimal? Descuento { get; set; }

    public string? Promocion { get; set; }

    public decimal? Total { get; set; }

    public string? Estado { get; set; }

    public int? IdEmpleadoRegistra { get; set; }

    public virtual Empleado? IdEmpleadoRegistraNavigation { get; set; }

    public virtual Renta? IdRentaNavigation { get; set; }
}
