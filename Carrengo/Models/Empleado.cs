using System;
using System.Collections.Generic;

namespace Carrengo.Models;

public partial class Empleado
{
    public int IdEmpleado { get; set; }

    public string Nombre { get; set; } = null!;

    public int? IdCargo { get; set; }

    public string Usuario { get; set; } = null!;

    public string Contrasena { get; set; } = null!;

    public bool? Activo { get; set; }

    public DateOnly? FechaContratacion { get; set; }

    public bool? VehiculosGestion { get; set; }

    public bool? VehiculosEliminar { get; set; }

    public bool? ClientesGestion { get; set; }

    public bool? ClientesEditar { get; set; }

    public bool? ClientesEliminar { get; set; }

    public bool? RentasGestion { get; set; }

    public bool? RentasEditar { get; set; }

    public bool? RentasEliminar { get; set; }

    public bool? SegurosGestion { get; set; }

    public bool? EmpleadosGestion { get; set; }

    public bool? EmpleadosPermisos { get; set; }

    public bool? CargosGestion { get; set; }

    public bool? InspeccionesGestion { get; set; }

    public bool? ReportesAcceso { get; set; }

    public bool? ProveedoresGestion { get; set; }

    public virtual Cargo? IdCargoNavigation { get; set; }

    public virtual ICollection<Inspeccione> Inspecciones { get; set; } = new List<Inspeccione>();

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();

    public virtual ICollection<Renta> Renta { get; set; } = new List<Renta>();
}
