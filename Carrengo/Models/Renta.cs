using System;
using System.Collections.Generic;

namespace Carrengo.Models;

public partial class Renta
{
    public int IdRenta { get; set; }

    public int? IdCliente { get; set; }

    public string? Placa { get; set; }

    public int? IdEmpleadoRegistra { get; set; }

    public int? IdSeguro { get; set; }

    public DateTime? FechaReserva { get; set; }

    public DateTime FechaHoraInicio { get; set; }

    public DateTime FechaHoraFin { get; set; }

    public string? NumeroContrato { get; set; }

    public string? RutaDocumentos { get; set; }

    public decimal PrecioPorDia { get; set; }

    public decimal? PrecioPorHora { get; set; }

    public int? DiasRentados { get; set; }

    public int? HorasRentadas { get; set; }

    public decimal? Subtotal { get; set; }

    public decimal? CostoSeguro { get; set; }

    public decimal Total { get; set; }

    public string? ObservacionesPrevias { get; set; }

    public bool? TieneAlarma { get; set; }

    public string? DaniosPrevios { get; set; }

    public string? Estado { get; set; }

    public virtual Cliente? IdClienteNavigation { get; set; }

    public virtual Empleado? IdEmpleadoRegistraNavigation { get; set; }

    public virtual Seguro? IdSeguroNavigation { get; set; }

    public virtual ICollection<Inspeccione> Inspecciones { get; set; } = new List<Inspeccione>();

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();

    public virtual Vehiculo? PlacaNavigation { get; set; }
}
