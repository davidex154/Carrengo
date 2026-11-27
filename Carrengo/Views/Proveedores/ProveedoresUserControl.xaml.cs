using Carrengo.Clases;
using Carrengo.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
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

namespace Carrengo.Views.Proveedores
{
    /// <summary>
    /// Lógica de interacción para ProveedoresUserControl.xaml
    /// </summary>
    public partial class ProveedoresUserControl : UserControl
    {
        public ProveedoresUserControl()
        {
            InitializeComponent();
            gridProveedoresData.ItemsSource = cargarGrid().DefaultView;
        }

        private void btnAgregarProveedor_Click(object sender, RoutedEventArgs e)
        {
            var v = new vtaAgregarProveedor();
            Window owner = Window.GetWindow(this);
            v.Owner = owner;
            v.ShowDialog();
        }

        private void btnConsultar_Click(object sender, RoutedEventArgs e)
        {
            int ide = (int)((Button)sender).CommandParameter;


            SystemSounds.Exclamation.Play();

            try
            {
                using (var con = new CarrengoContext())
                {

                    var p = con.Proveedores.Find(ide);
                    if (p != null)
                    {
                        vtaAgregarProveedor v = new vtaAgregarProveedor();
                        v.lblPRINCIPAL.Text = "Consultando Proveedor";
                        v.btnActualizar.IsEnabled = false; 
                        v.btnGuardar.IsEnabled = false; v.btnGuardar.Visibility = Visibility.Collapsed; 
                        v.btnLimpiar.IsEnabled = false; v.btnLimpiar.Visibility = Visibility.Collapsed;
                        v.txtbFechaRegistro.IsEnabled = false; v.txtbFechaRegistro.Visibility = Visibility.Visible;
                        v.dpFechaRegistro.IsEnabled = false; v.dpFechaRegistro.Visibility = Visibility.Visible;

                        v.txtNombreEmpresa.Text = p.NombreEmpresa; v.txtNombreEmpresa.IsEnabled =false;
                        v.txtNombreContacto.Text = p.NombreContacto; v.txtNombreContacto.IsEnabled = false;
                        v.txtTelefonoProveedor.Text = p.Telefono; v.txtTelefonoProveedor.IsEnabled = false;
                        v.txtTipoServicio.Text = p.TipoServicio; v.txtTipoServicio.IsEnabled = false;
                        v.txtEmailProveedor.Text = p.Email; v.txtEmailProveedor.IsEnabled = false;
                        v.txtDireccionProveedor.Text = p.Direccion; v.txtDireccionProveedor.IsEnabled = false;
                        if (p.FechaRegistro.HasValue)
                        {
                            // Solo llama a ToDateTime. Esto asume TimeOnly.MinValue por defecto.
                            v.dpFechaRegistro.SelectedDate = p.FechaRegistro.Value;
                        }
                        else
                        {
                            v.dpFechaRegistro.SelectedDate = null;
                        }

                        SystemSounds.Asterisk.Play();
                        Window owner = Window.GetWindow(this);
                        v.Owner = owner;
                        v.ShowDialog();


                    }
                    else
                    {
                        SystemSounds.Hand.Play();
                        new MessageBoxCustom("Error al  encontrar el proveedor", MessageType.Error, MessageButtons.Ok).ShowDialog();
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

        private void btnEditar_Click(object sender, RoutedEventArgs e)
        {
            int ide = (int)((Button)sender).CommandParameter;


            SystemSounds.Exclamation.Play();
            if (new MessageBoxCustom($"¿Desea Actualizar el registro \npara el provedor con id: {ide} ?", MessageType.Confirmation, MessageButtons.YesNo).ShowDialog() == true)
            {
                try
                {
                    using (var con = new CarrengoContext())
                    {

                        Proveedore p = con.Proveedores.Find(ide);
                        if (p != null)
                        {
                            vtaAgregarProveedor v = new vtaAgregarProveedor();
                            v.lblPRINCIPAL.Text = "Actualizar Proveedor";
                            v.btnActualizar.Visibility = Visibility.Visible;
                            v.btnGuardar.Visibility = Visibility.Collapsed;
                            v.id = ide;
                            v.txtNombreEmpresa.Text = p.NombreEmpresa;
                            v.txtNombreContacto.Text = p.NombreContacto;
                            v.txtTelefonoProveedor.Text = p.Telefono;
                            v.txtTipoServicio.Text = p.TipoServicio;
                            v.txtEmailProveedor.Text = p.Email;
                            v.txtDireccionProveedor.Text = p.Direccion;
                            SystemSounds.Asterisk.Play();
                            Window owner = Window.GetWindow(this);
                            v.Owner = owner;
                            v.ShowDialog();


                        }
                        else
                        {
                            SystemSounds.Hand.Play();
                            new MessageBoxCustom("Error al  encontrar el proveedor", MessageType.Error, MessageButtons.Ok).ShowDialog();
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

        private void btnEliminar_Click(object sender, RoutedEventArgs e)
        {

            int ide = (int)((Button)sender).CommandParameter;


            SystemSounds.Exclamation.Play();
            if (new MessageBoxCustom($"¿Desea Eliminar el registro ?", MessageType.Confirmation, MessageButtons.YesNo).ShowDialog() == true)
            {
                try
                {
                    using (var con = new CarrengoContext())
                    {

                        var p = con.Proveedores.Find(ide);
                        if (p != null)
                        {
                            con.Proveedores.Remove(p);
                            con.SaveChanges();
                            new MessageBoxCustom("Registro  Eliminado correctamente", MessageType.Info, MessageButtons.Ok).ShowDialog();
                            SystemSounds.Asterisk.Play();
                            ServicioNavegacion.Instance.NavegarA(new ProveedoresUserControl());




                        }
                        else
                        {
                            SystemSounds.Hand.Play();
                            new MessageBoxCustom("Error al  encontrar el proveedor", MessageType.Error, MessageButtons.Ok).ShowDialog();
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

        private void buscando(object sender, TextChangedEventArgs e)
        {
            gridProveedoresData.ItemsSource = buscarProveedor(txtBuscar.Text).DefaultView;
        }

        private DataTable cargarGrid()
        {
            using (var context = new CarrengoContext())
            {
                DataTable dt = new DataTable();
                string consulta = "select IdProveedor, NombreEmpresa, NombreContacto, Telefono, Email, TipoServicio  from proveedores";

                using (SqlConnection con  = (SqlConnection)context.Database.GetDbConnection())
                {
                    if (con.State is not ConnectionState.Closed)
                    { con.Open(); }
                    SqlCommand cmd = new SqlCommand(consulta, con);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }


                }

                    return dt;
            }
        }

        private DataTable buscarProveedor(string buscar)
        {
            using(var context =  new CarrengoContext())
            {
                DataTable dt = new DataTable();
                string consulta = "sp_Buscar_Proveedor";
                using (SqlConnection con= (SqlConnection)context.Database.GetDbConnection()) 
                {
                    if (con.State is not ConnectionState.Closed)
                    {
                        con.Open();
                    }
                    SqlCommand cmd = new SqlCommand( consulta, con);
                   cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@buscar", buscar);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }

                return dt;
            }

        }


        private void btRegresar_Click(object sender, RoutedEventArgs e)
        {
            ServicioNavegacion.Instance.Regresar();
        }
    }
}
