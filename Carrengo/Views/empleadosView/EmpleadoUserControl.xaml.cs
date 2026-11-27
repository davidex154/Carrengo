using Carrengo.Clases;
using Carrengo.Models;
using Carrengo.Views.empleadosView;
using Microsoft.Data.SqlClient;  // para el GetDbConnection()
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;                    // para el DataTable, ConnectionState del grid 
using System.Data.SqlClient;          // para el SqlConnection, SqlDataAdapter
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Xceed.Wpf.Toolkit.PropertyGrid.Attributes;
namespace Carrengo.Views
{
    /// <summary>
    /// Lógica de interacción para EmpleadoUserControl.xaml
    /// </summary>
    public partial class EmpleadoUserControl : UserControl
    {
        public EmpleadoUserControl()
        {
            InitializeComponent();
            gridEmpleadosData.ItemsSource = cargarGrid().DefaultView;
        }

        private void btRegresar_Click(object sender, RoutedEventArgs e)
        {
            ServicioNavegacion.Instance.Regresar();
        }

        private DataTable cargarGrid()
        {
            using (CarrengoContext con = new CarrengoContext() )
            {
                string consulta = "SELECT e.IdEmpleado\t, e.Nombre, c.NombreCargo, e.Usuario, e.FechaContratacion FROM Empleados e " +
                    "\r\njoin Cargos c on e.IdCargo = c.IdCargo" +
                    "\r\norder by e.FechaContratacion desc ";
                
                DataTable dt = new DataTable();
                using (SqlConnection conn = (SqlConnection)con.Database.GetDbConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SqlCommand command = new SqlCommand(consulta, conn);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }

                }



                return dt;
            }


        }

        private void btnAgregarUsuario_Click(object sender, RoutedEventArgs e)
        {
            ServicioNavegacion.Instance.NavegarA(new AgregarEmpleadoUserControl() );
        }

        private void btnEditar_Click(object sender, RoutedEventArgs e)
        {

            int id = (int)((Button)sender).CommandParameter;

            SystemSounds.Exclamation.Play();
            if (new MessageBoxCustom($"¿Desea Actualizar el registro \npara el usuario con id: {id} ?",MessageType.Confirmation,MessageButtons.YesNo).ShowDialog() == true)
            {

                var v = new AgregarEmpleadoUserControl();
                v.lblPRINCIPAL.Text = "Actualizar Empleado";

                using (CarrengoContext con = new CarrengoContext())
                {
                    Empleado emp = con.Empleados.Find(id);
                    if (emp != null)
                    {
                        v.txtNombre.Text = emp.Nombre;
                        v.txtPsswd.FontSize = 12;
                        v.txtPsswd.Text = "[No se puede actualizar]";
                        v.txtPsswd.IsEnabled = false;
                        v.id = id;
                        v.CargarCMBCargos();
                        v.cmbCargo.SelectedValue = emp.IdCargo;
                        if (emp.FechaContratacion.HasValue)
                        {
                            v.dpDate.SelectedDate = emp.FechaContratacion.Value.ToDateTime(TimeOnly.MinValue);
                        }
                        else
                        {
                            v.dpDate.SelectedDate = null; // por si no tiene fecha
                        }
                        v.txtUsuario.Text = emp.Usuario;
                        v.chkActivo.IsChecked = emp.Activo;
                        
                        v.btnActualizar.Visibility = Visibility.Visible;
                        v.btnGuardar.Visibility = Visibility.Collapsed;

                        ServicioNavegacion.Instance.NavegarA(v);

                    } else
                    {
                        SystemSounds.Hand.Play();
                        new MessageBoxCustom("Hubo un error al obtener el ID del empleado a editar", MessageType.Error,MessageButtons.Ok).ShowDialog();
                    }

                }

                



            }


            
            

        }

        private void btnEliminar_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).CommandParameter;

            SystemSounds.Exclamation.Play();
            if (new MessageBoxCustom("¿Desea eliminar el registro ?", MessageType.Confirmation ,MessageButtons.YesNo).ShowDialog() == true )
            {
                try
                {
                    using (var con = new CarrengoContext())
                    {
                        var emp = con.Empleados.Find(id);
                        if (emp != null)
                        {
                            string empleado = emp.Nombre;

                            con.Empleados.Remove(emp);
                            con.SaveChanges();
                            SystemSounds.Asterisk.Play();
                            new MessageBoxCustom($"Empleado {empleado} eliminado correctamente.",MessageType.Info, MessageButtons.Ok).ShowDialog();    
                            ServicioNavegacion.Instance.Regresar();
                            ServicioNavegacion.Instance.Regresar();
                            ServicioNavegacion.Instance.NavegarA(new EmpleadoUserControl());

                        }
                        else
                        {
                            new MessageBoxCustom("Empleado no encontrado.", MessageType.Error, MessageButtons.Ok).ShowDialog();
                            SystemSounds.Hand.Play();
                        }


                    }


                }
                catch (DbUpdateException dbEx)
                {
                    
                    new MessageBoxCustom("Error al guardar en la base de datos: " + dbEx.InnerException?.Message,MessageType.Error,MessageButtons.Ok).ShowDialog();
                    SystemSounds.Hand.Play();

                }
                catch (Exception ex)
                {
                    new MessageBoxCustom("Error" + ex.Message, MessageType.Error, MessageButtons.Ok).ShowDialog();
                    SystemSounds.Hand.Play();

                }
            }


        }

        private void btnPermisos_Click(object sender, RoutedEventArgs e)
        {
           
            using (var con = new CarrengoContext())
            {

                var emp = con.Empleados.Find(MainWindow.idGlobal);
                if (emp != null)
                {

                    if (emp.EmpleadosPermisos!= false)
                    {
                        int id = (int)((Button)sender).CommandParameter;
                        var permisos = new vtaPermisosUsuarios(id);
                        
                        permisos.ShowDialog();
                    }
                    else
                    {
                        SystemSounds.Hand.Play();   
                        new MessageBoxCustom($"Usuario ' {emp.Usuario} ' no tiene privilegios suficientes \npara ejecutar esta accion", MessageType.Error,MessageButtons.Ok).ShowDialog();
                    }

                }

            }
        }

        private void btnCargos_Click(object sender, RoutedEventArgs e)
        {
            using (var con = new CarrengoContext())
            {

                var emp = con.Empleados.Find(MainWindow.idGlobal);
                if (emp != null)
                {

                    if (emp.EmpleadosPermisos != false)
                    {
                        // espacio para la vista de cargos
                        ServicioNavegacion.Instance.NavegarA(new CargosUserControl());
                    }
                    else
                    {
                        SystemSounds.Hand.Play();
                        new MessageBoxCustom($"Usuario ' {emp.Usuario} ' no tiene privilegios suficientes \npara ejecutar esta accion", MessageType.Error, MessageButtons.Ok).ShowDialog();
                    }

                }

            }
        }

        private void buscando(object sender, TextChangedEventArgs e)
        {
            gridEmpleadosData.ItemsSource = buscandoEmpleados(txtBuscar.Text).DefaultView;
        }

        private DataTable buscandoEmpleados( string buscar)
        {
            using (CarrengoContext con = new CarrengoContext())
            {
                string consulta = "sp_Buscar_Empleados";

                DataTable dt = new DataTable();
                using (SqlConnection conn = (SqlConnection)con.Database.GetDbConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SqlCommand command = new SqlCommand(consulta, conn);
                    command.CommandType = CommandType.StoredProcedure; // indica que el comando a ejecutar o query es un sp  ( storaged procedured  )
                    command.Parameters.AddWithValue("@buscar", buscar); // le paso el parametro a buscaar

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }

                }



                return dt;
            }


        }



    }
}
