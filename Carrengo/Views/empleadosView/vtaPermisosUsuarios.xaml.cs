using Carrengo.Clases;
using Carrengo.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Carrengo.Views.empleadosView
{
    /// <summary>
    /// Lógica de interacción para vtaPermisosUsuarios.xaml
    /// </summary>
    public partial class vtaPermisosUsuarios : Window
    {
        public int id;
        public vtaPermisosUsuarios(int ide)
        {
            InitializeComponent();
            id = ide;
            cargarPermisos();
        }
        
        private void btnCerrar_Click(object sender, RoutedEventArgs e)
        {
            SystemSounds.Hand.Play();
            if (new MessageBoxCustom("¿Desea salir sin guardar los cambios ?",MessageType.Confirmation,MessageButtons.YesNo).ShowDialog() == true )
            {
                this.Close();
                ServicioNavegacion.Instance.NavegarA(new EmpleadoUserControl());
            }

        }

        private void vtaPermisosUsuarios1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                btnCerrar_Click(sender, e);
                e.Handled = true;
            }
        }
        private void cargarPermisos()
        {
            using (var con = new CarrengoContext())
            {
                Empleado emp = con.Empleados.Find(id);
                if (emp != null)
                {
                    //vehiculos
                    chkVehiculosGestion.IsChecked = emp.VehiculosGestion;
                    chkVehiculosEliminar.IsChecked = emp.VehiculosEliminar;
                    //clientes
                    chkClientesGestion.IsChecked = emp.ClientesGestion;
                    chkClientesEditar.IsChecked = emp.ClientesEditar;
                    chkClientesEliminar.IsChecked = (emp.ClientesEliminar);
                    //Rentas
                    chkRentasGestion.IsChecked = emp.RentasGestion;
                    chkRentasEditar.IsChecked = (emp.RentasEditar);
                    chkRentasEliminar.IsChecked = (emp.RentasEliminar);
                    //seguros
                    chkSegurosGestion.IsChecked = emp.SegurosGestion;
                    //empleados
                    chkEmpleadosGestion.IsChecked = emp.EmpleadosGestion;
                    chkEmpleadosPermisos.IsChecked = emp.EmpleadosPermisos;
                    chkCargosGestion.IsChecked = emp.CargosGestion;
                    //inspecciones
                    chkInspeccionesGestion.IsChecked = emp.InspeccionesGestion;
                    //reportes
                    chkInReportesGestion.IsChecked = emp.ReportesAcceso;
                    //proveedores
                    chkInProveedoresGestion.IsChecked = emp.ProveedoresGestion;

                }





            }

        }


        private void actualizarPermisos()
        {
            using (var con = new CarrengoContext())
            {
                Empleado emp = con.Empleados.Find(id);
                if (emp != null)
                {
                    try
                    {
                        //vehiculos
                        emp.VehiculosGestion = chkVehiculosGestion.IsChecked ==true ;
                        emp.VehiculosEliminar = chkVehiculosEliminar.IsChecked == true;
                        //clientes
                        emp.ClientesGestion = chkClientesGestion.IsChecked == true;
                        emp.ClientesEditar = chkClientesEditar.IsChecked == true;
                        (emp.ClientesEliminar) = chkClientesEliminar.IsChecked == true;
                        //Rentas
                        emp.RentasGestion = chkRentasGestion.IsChecked == true;
                        (emp.RentasEditar) = chkRentasEditar.IsChecked == true;
                        (emp.RentasEliminar) = chkRentasEliminar.IsChecked == true;
                        //seguros
                        emp.SegurosGestion = chkSegurosGestion.IsChecked == true;
                        //empleados
                        emp.EmpleadosGestion = chkEmpleadosGestion.IsChecked == true;
                        emp.EmpleadosPermisos = chkEmpleadosPermisos.IsChecked == true;
                        emp.CargosGestion = chkCargosGestion.IsChecked == true;
                        //inspecciones
                        emp.InspeccionesGestion = chkInspeccionesGestion.IsChecked == true;
                        //reportes
                        emp.ReportesAcceso = chkInReportesGestion.IsChecked == true;
                        //proveedores
                        emp.ProveedoresGestion = chkInProveedoresGestion.IsChecked == true;

                        con.Empleados.Update(emp);
                        con.SaveChanges();
                        SystemSounds.Asterisk.Play();
                    }
                    catch (DbUpdateException dbEx)
                    {
                        new MessageBoxCustom("Error al guardar en la base de datos: " + dbEx.InnerException?.Message, MessageType.Error, MessageButtons.Ok).ShowDialog();
                        SystemSounds.Hand.Play();

                    }
                    catch (Exception ex)
                    {
                        new MessageBoxCustom("Error" + ex.Message, MessageType.Error, MessageButtons.Ok).ShowDialog();
                        SystemSounds.Hand.Play();

                    }


                }





            }

        }

        private void btnActualizar_Click(object sender, RoutedEventArgs e)
        {
            actualizarPermisos();
            this.Close();
            ServicioNavegacion.Instance.NavegarA(new EmpleadoUserControl());
            e.Handled = true;

        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            if (new MessageBoxCustom("Desea reestablecer los permisos que ya posee ? ", MessageType.Info, MessageButtons.YesNo).ShowDialog()==true)
            {
                cargarPermisos();
            }
           
        }
    }
}
