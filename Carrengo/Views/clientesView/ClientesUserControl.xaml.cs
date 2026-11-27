using Carrengo.Clases;
using Carrengo.Models;
using Carrengo.Views.empleadosView;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System;
using System.Collections.Generic;
using System.Data;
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
namespace Carrengo.Views.clientesView
{
    /// <summary>
    /// Lógica de interacción para ClientesUserControl.xaml
    /// </summary>
    public partial class ClientesUserControl : UserControl
    {
        public ClientesUserControl()
        {
            InitializeComponent();
            gridClientesData.ItemsSource = cargarGrid().DefaultView;
        }

        private DataTable cargarGrid()
        {
            using (CarrengoContext con = new CarrengoContext())
            {
                string consulta = "  select IdCliente, Nombre, FechaNacimiento, Sexo, DUI, Telefono, Email, DireccionCompleta  from clientes ";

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





        private void btRegresar_Click(object sender, RoutedEventArgs e)
        {
            ServicioNavegacion.Instance.Regresar();
        }

        private void buscando(object sender, TextChangedEventArgs e)
        {
            gridClientesData.ItemsSource = buscarClientes(txtBuscar.Text).DefaultView;
        }
        private DataTable buscarClientes(string buscar)
        {
            using (var c = new CarrengoContext())
            {
                DataTable dt = new DataTable();
                string consulta = "sp_Buscar_Clientes";

                using (SqlConnection con = (SqlConnection)c.Database.GetDbConnection())
                {

                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    SqlCommand command = new SqlCommand(consulta, con);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@buscar", buscar);

                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        da.Fill(dt);
                    }
                }

                return dt;
            }


        }


        private void btnEditar_Click(object sender, RoutedEventArgs e)
        {
            int ide = (int)((Button)sender).CommandParameter;


            SystemSounds.Exclamation.Play();
            if (new MessageBoxCustom($"¿Desea Actualizar el registro \npara el Cliente con id: {ide} ?", MessageType.Confirmation, MessageButtons.YesNo).ShowDialog() == true)
            {
                try
                {
                    using (var context = new CarrengoContext())
                    {

                        var emp = context.Empleados.Find(MainWindow.idGlobal);
                        if (emp != null)
                        {

                            if (emp.ClientesEditar != false)
                            {

                                var v = new AgregarClienteUserControl();

                                Cliente cliente = context.Clientes.Find(ide);
                                if (cliente is not null)
                                {
                                    v.lblPRINCIPAL.Text = "Actualizar  Cliente";
                                    v.id = ide;
                                    v.txtNombre.Text = cliente.Nombre;


                                    v.dpFechaNacimiento.SelectedDate = cliente.FechaNacimiento.ToDateTime(TimeOnly.MinValue);

                                    foreach (ComboBoxItem item in v.cmbSexo.Items)
                                    {
                                        if (item.Tag != null && item.Tag.ToString() == cliente.Sexo)
                                        {
                                            v.cmbSexo.SelectedItem = item;
                                            break;
                                        }
                                    }

                                    v.txtDUI.Text = cliente.Dui;

                                    v.txtPasaporte.Text = cliente.Pasaporte;
                                    v.txtNumeroLicencia.Text = cliente.NumeroLicencia;



                                    if (cliente.FechaVencimientoLicencia.HasValue)
                                    {
                                        // Si tiene valor, conviértelo de DateOnly a DateTime
                                        v.dpVencimientoLicencia.SelectedDate = cliente.FechaVencimientoLicencia.Value.ToDateTime(TimeOnly.MinValue);
                                    }
                                    else
                                    {
                                        // Si es null, deja el DatePicker vacío
                                        v.dpVencimientoLicencia.SelectedDate = null;
                                    }

                                    v.txtTelefono.Text = cliente.Telefono;
                                    v.txtTelefonoAdicional.Text = cliente.TelefonoAdicional;
                                    v.txtEmail.Text = cliente.Email;

                                    v.cmbTipoSangre.Text = cliente.TipoSangre;
                                    v.txtDireccion.Text = cliente.DireccionCompleta;
                                    v.txtPadecimientos.Text = cliente.Padecimientos;
                                    v.btnGuardar.Visibility = Visibility.Collapsed;
                                    v.btnActualizar.Visibility = Visibility.Visible;

                                    ServicioNavegacion.Instance.NavegarA(v);
                                    SystemSounds.Asterisk.Play();

                                }
                            }
                            else
                            {
                                SystemSounds.Hand.Play();
                                new MessageBoxCustom($"Usuario ' {emp.Usuario} ' no tiene privilegios suficientes \npara ejecutar esta accion", MessageType.Error, MessageButtons.Ok).ShowDialog();
                            }

                        }


                    }
                }
                catch (DbUpdateException dbEx)
                {
                    SystemSounds.Hand.Play();
                    new MessageBoxCustom("Error : " + dbEx.InnerException?.Message, MessageType.Error, MessageButtons.Ok).ShowDialog();

                }
                catch (Exception ex)
                {
                    SystemSounds.Hand.Play();
                    new MessageBoxCustom("Error" + ex.Message, MessageType.Error, MessageButtons.Ok).ShowDialog();


                }

            }






        }
        #region btn eliminarGrid
        private void btnEliminar_Click(object sender, RoutedEventArgs e)
        {


            int id = (int)((Button)sender).CommandParameter;
            SystemSounds.Exclamation.Play();
            if (new MessageBoxCustom("¿Desea eliminar el registro ?", MessageType.Confirmation, MessageButtons.YesNo).ShowDialog() == true)
            {

                try
                {
                    using (var con = new CarrengoContext())
                    {


                        var emp = con.Empleados.Find(MainWindow.idGlobal);
                        if (emp != null)
                        {

                            if (emp.ClientesEliminar != false)
                            {


                                var cliente = con.Clientes.Find(id);
                                if (cliente != null)
                                {
                                    string c = cliente.Nombre;

                                    con.Clientes.Remove(cliente);
                                    con.SaveChanges();
                                    SystemSounds.Asterisk.Play();
                                    new MessageBoxCustom($"Cliente \"{c}\" eliminado correctamente.", MessageType.Info, MessageButtons.Ok).ShowDialog();

                                    ServicioNavegacion.Instance.NavegarA(new ClientesUserControl());

                                }
                                else
                                {
                                    new MessageBoxCustom("Cliente no encontrado.", MessageType.Error, MessageButtons.Ok).ShowDialog();
                                    SystemSounds.Hand.Play();
                                }

                            }
                            else
                            {
                                SystemSounds.Hand.Play();
                                new MessageBoxCustom($"Usuario ' {emp.Usuario} ' no tiene privilegios suficientes \npara ejecutar esta accion", MessageType.Error, MessageButtons.Ok).ShowDialog();
                            }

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
        }
        #endregion



        private void btnConsultar_Click(object sender, RoutedEventArgs e)
        {
            int ide = (int)((Button)sender).CommandParameter;


            SystemSounds.Exclamation.Play();
            if (new MessageBoxCustom($"¿Desea consultar el registro \npara el usuario con id: {ide} ?", MessageType.Confirmation, MessageButtons.YesNo).ShowDialog() == true)
            {
                try
                {
                    using (var context = new CarrengoContext())
                    {
                        var v = new AgregarClienteUserControl();

                        Cliente cliente = context.Clientes.Find(ide);
                        if (cliente is not null)
                        {
                            v.lblPRINCIPAL.Text = "Actualizar  Cliente";
                            v.id = ide;
                            v.txtNombre.Text = cliente.Nombre;


                            v.dpFechaNacimiento.SelectedDate = cliente.FechaNacimiento.ToDateTime(TimeOnly.MinValue);

                            foreach (ComboBoxItem item in v.cmbSexo.Items)
                            {
                                if (item.Tag != null && item.Tag.ToString() == cliente.Sexo)
                                {
                                    v.cmbSexo.SelectedItem = item;
                                    break;
                                }
                            }

                            v.txtDUI.Text = cliente.Dui;

                            v.txtPasaporte.Text = cliente.Pasaporte;
                            v.txtNumeroLicencia.Text = cliente.NumeroLicencia;



                            if (cliente.FechaVencimientoLicencia.HasValue)
                            {
                                // Si tiene valor, conviértelo de DateOnly a DateTime
                                v.dpVencimientoLicencia.SelectedDate = cliente.FechaVencimientoLicencia.Value.ToDateTime(TimeOnly.MinValue);
                            }
                            else
                            {
                                // Si es null, deja el DatePicker vacío
                                v.dpVencimientoLicencia.SelectedDate = null;
                            }

                            v.txtTelefono.Text = cliente.Telefono;
                            v.txtTelefonoAdicional.Text = cliente.TelefonoAdicional;
                            v.txtEmail.Text = cliente.Email;

                            v.cmbTipoSangre.Text = cliente.TipoSangre;
                            v.txtDireccion.Text = cliente.DireccionCompleta;
                            v.txtPadecimientos.Text = cliente.Padecimientos;
                            v.btnGuardar.Visibility = Visibility.Collapsed;
                            v.btnActualizar.Visibility = Visibility.Collapsed;
                            v.btnLimpiar.Visibility = Visibility.Collapsed;

                            v.txtbFechaRegistro.Visibility = Visibility.Visible;
                            v.dpFechaRegistro.Visibility = Visibility.Visible;

                            if (cliente.FechaRegistro.HasValue)
                            {
                                // Solo llama a ToDateTime. Esto asume TimeOnly.MinValue por defecto.
                                v.dpFechaRegistro.SelectedDate = cliente.FechaRegistro.Value;
                            }
                            else
                            {
                                v.dpFechaRegistro.SelectedDate = null;
                            }


                            v.txtNombre.IsEnabled = false;
                            v.dpFechaNacimiento.IsEnabled = false;
                            v.cmbSexo.IsEnabled = false;
                            v.txtDUI.IsEnabled = false;
                            v.txtPasaporte.IsEnabled = false;
                            v.txtNumeroLicencia.IsEnabled = false;
                            v.dpVencimientoLicencia.IsEnabled = false;
                            v.txtTelefono.IsEnabled = false;
                            v.txtTelefonoAdicional.IsEnabled = false;
                            v.txtEmail.IsEnabled = false;
                            v.cmbTipoSangre.IsEnabled = false;
                            v.txtDireccion.IsEnabled = false;
                            v.txtPadecimientos.IsEnabled = false;
                            v.dpFechaRegistro.IsEnabled = false;


                            ServicioNavegacion.Instance.NavegarA(v);
                            SystemSounds.Asterisk.Play();

                        }


                    }
                }
                catch (DbUpdateException dbEx)
                {
                    SystemSounds.Hand.Play();
                    new MessageBoxCustom("Error : " + dbEx.InnerException?.Message, MessageType.Error, MessageButtons.Ok).ShowDialog();

                }
                catch (Exception ex)
                {
                    SystemSounds.Hand.Play();
                    new MessageBoxCustom("Error" + ex.Message, MessageType.Error, MessageButtons.Ok).ShowDialog();


                }

            }
        }

        private void btnAgregarCliente_Click(object sender, RoutedEventArgs e)
        {
            ServicioNavegacion.Instance.NavegarA(new AgregarClienteUserControl());
        }
    }
}
