using System;
using System.Collections.Generic;

namespace Carrengo.Models;

public partial class Devolucione
{
    public int IdDevolucion { get; set; }

    public int? IdInspeccion { get; set; }

    public DateTime FechaDevolucion { get; set; }

    public DateTime? FechaDevolucionEsperada { get; set; }

    public bool? EsTardia { get; set; }

    public int? DiasRetraso { get; set; }

    public decimal? MontoMulta { get; set; }

    public decimal? CargoCombustible { get; set; }

    public decimal? CargoDanios { get; set; }

    public decimal? TotalCargosAdicionales { get; set; }

    public virtual Inspeccione? IdInspeccionNavigation { get; set; }
}
