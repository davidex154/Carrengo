using Carrengo.Clases;
using Carrengo.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;  // para el GetDbConnection()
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


namespace Carrengo.Views.empleadosView
{
    /// <summary>
    /// Lógica de interacción para AgregarEmpleadoUserControl.xaml
    /// </summary>
    public partial class AgregarEmpleadoUserControl : UserControl
    {
        public AgregarEmpleadoUserControl()
        {
            InitializeComponent();
            CargarCMBCargos();

        }

      public int id;


        private void btRegresar_Click(object sender, RoutedEventArgs e)
        {
            ServicioNavegacion.Instance.Regresar();
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {


            if (!txtNombre.Text.IsNullOrEmpty() && cmbCargo.SelectedIndex != -1 && dpDate.SelectedDate is not null && !txtUsuario.Text.IsNullOrEmpty())
            {
                try
                {
                    using (var con = new CarrengoContext())
                    {
                        Empleado emp = new Empleado();
                        emp.Nombre = txtNombre.Text;
                        emp.IdCargo = Convert.ToInt32(cmbCargo.SelectedValue);
                        emp.Usuario = txtUsuario.Text;

                        if (!string.IsNullOrEmpty(txtPsswd.Text))
                        {
                            emp.Contrasena = Login.hashContrasenia(txtPsswd.Text);

                        }
                        emp.Activo = chkActivo.IsChecked.GetValueOrDefault();
                        emp.FechaContratacion = DateOnly.FromDateTime(dpDate.SelectedDate.Value);

                        con.Empleados.Add(emp);
                        con.SaveChanges();
                        SystemSounds.Asterisk.Play();
                        new MessageBoxCustom("Datos guardados exitosamente",MessageType.Success,MessageButtons.Ok).ShowDialog();

                        ServicioNavegacion.Instance.Regresar();
                        ServicioNavegacion.Instance.Regresar();
                        ServicioNavegacion.Instance.NavegarA(new EmpleadoUserControl());

                    }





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
            else

            {

                new MessageBoxCustom("Ninguno de los campos debe estar vacio", MessageType.Error, MessageButtons.Ok).ShowDialog();
                SystemSounds.Hand.Play();
            }

        }



        public void CargarCMBCargos()
        {
            using (CarrengoContext con = new CarrengoContext())
            {
                using (SqlConnection conn = (SqlConnection)con.Database.GetDbConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    string consulta = " SELECT IdCargo, NombreCargo FROM Cargos";

                    SqlCommand command = new SqlCommand(consulta, conn);

                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbCargo.ItemsSource = dt.DefaultView;
                        cmbCargo.DisplayMemberPath = "NombreCargo"; // lo que se muestra
                        cmbCargo.SelectedValuePath = "IdCargo";     // lo que se guarda
                    }
                }
            }
        }

        private void btnActualizar_Click(object sender, RoutedEventArgs e)
        {


            if (!txtNombre.Text.IsNullOrEmpty() && cmbCargo.SelectedIndex != -1 && dpDate.SelectedDate is not null && !txtUsuario.Text.IsNullOrEmpty())
            {
                try
                {
                    using (var con = new CarrengoContext())
                    {
                        var emp = con.Empleados.Find(id);
                        if (emp != null)
                        {
                            emp.Nombre = txtNombre.Text;
                            emp.IdCargo = Convert.ToInt32(cmbCargo.SelectedValue);
                            emp.Usuario = txtUsuario.Text;
                            emp.Contrasena = emp.Contrasena;
                            
                            emp.Activo = chkActivo.IsChecked.GetValueOrDefault();
                            emp.FechaContratacion = DateOnly.FromDateTime(dpDate.SelectedDate.Value);

                            con.Empleados.Update(emp);
                            con.SaveChanges();
                            SystemSounds.Asterisk.Play();
                            new MessageBoxCustom("Cambios actualizado correctamente.", MessageType.Success, MessageButtons.Ok).ShowDialog();
                            ServicioNavegacion.Instance.Regresar();
                            ServicioNavegacion.Instance.Regresar();
                            ServicioNavegacion.Instance.NavegarA(new EmpleadoUserControl());

                        }
                        else
                        {
                            
                            new MessageBoxCustom("Empleado no encontrado.",MessageType.Error,MessageButtons.Ok).ShowDialog();
                            SystemSounds.Hand.Play();
                        }


                    }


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
            else

            {
             
                new MessageBoxCustom("Ninguno de los campos debe estar vacio", MessageType.Error, MessageButtons.Ok).ShowDialog();
                SystemSounds.Hand.Play();
            }



        }

        private void EmpleadoControlUsuario_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.Key == System.Windows.Input.Key.Escape)
            {
                btRegresar_Click(sender, e);
                e.Handled = true;   
            }
        }
    }
}
