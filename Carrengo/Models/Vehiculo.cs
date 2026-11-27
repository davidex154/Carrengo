using System;
using System.Collections.Generic;

namespace Carrengo.Models;

public partial class Vehiculo
{
    public string Placa { get; set; } = null!;

    public string Marca { get; set; } = null!;

    public string Modelo { get; set; } = null!;

    public int? Anio { get; set; }

    public string? Color { get; set; }

    public string? Tipo { get; set; }

    public string? TipoTransmision { get; set; }

    public int? NumeroAsientos { get; set; }

    public int? Kilometraje { get; set; }

    public string? Estado { get; set; }

    public decimal PrecioPorDia { get; set; }

    public decimal? PrecioPorHora { get; set; }

    public byte[]? ImagenVehiculo { get; set; }

    public virtual ICollection<Renta> Renta { get; set; } = new List<Renta>();
}
