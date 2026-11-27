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
using System.Windows.Shapes;

namespace Carrengo.Views.SegurosView
{
    /// <summary>
    /// Lógica de interacción para vtaSeguros.xaml
    /// </summary>
    public partial class vtaSeguros : Window
    {
        public vtaSeguros()
        {
            InitializeComponent();
            gridSegurosData.ItemsSource = cargarGrid().DefaultView;
            CargarProveedores();
        }

     

        // CARGAR PROVEEDORES EN COMBOBOX
        public void CargarProveedores()
        {
            using (CarrengoContext con = new CarrengoContext())
            {
                using (SqlConnection conn = (SqlConnection)con.Database.GetDbConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    string consulta = "select IdProveedor, NombreEmpresa   FROM Proveedores";

                    SqlCommand command = new SqlCommand(consulta, conn);

                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbFiltroProveedor.ItemsSource = dt.DefaultView;
                        cmbFiltroProveedor.DisplayMemberPath = "NombreEmpresa";
                        cmbFiltroProveedor.SelectedValuePath = "IdProveedor";
                    }
                }
            }
        }

        private void cmbFiltroProveedor_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbFiltroProveedor.SelectedValue != null )
            {
                int proveedor = Convert.ToInt32(cmbFiltroProveedor.SelectedValue);
                txtBuscar.Text = string.Empty;
                gridSegurosData.ItemsSource = buscarSegurosCMB(proveedor).DefaultView;
            } 
        }

        private DataTable buscarSegurosCMB(int buscar)
        {
            using (var context = new CarrengoContext())
            {
                DataTable dt = new DataTable();
                string consulta = @"sp_FiltrarSeguro2";

                using (SqlConnection con = (SqlConnection)context.Database.GetDbConnection())
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();

                    SqlCommand cmd = new SqlCommand(consulta, con);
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

        private void btnAgregarSeguro_Click(object sender, RoutedEventArgs e)
        {
            
            Window owner = Window.GetWindow(this);
            var v = new vtaAgregarSeguro();
            v.Owner = owner;
            bool? result = v.ShowDialog();

            if (result == true)
            { gridSegurosData.ItemsSource = cargarGrid().DefaultView; }

        }

        // ELIMINAR
        private void btnEliminar_Click(object sender, RoutedEventArgs e)
        {
            int idSeguro = (int)((Button)sender).CommandParameter;

            SystemSounds.Exclamation.Play();
            if (new MessageBoxCustom($"¿Desea eliminar el seguro con ID: {idSeguro}?",
                MessageType.Confirmation, MessageButtons.YesNo).ShowDialog() == true)
            {
                try
                {
                    using (var con = new CarrengoContext())
                    {
                        var seguro = con.Seguros.Find(idSeguro);
                        if (seguro != null)
                        {
                            con.Seguros.Remove(seguro);
                            con.SaveChanges();
                            new MessageBoxCustom("Seguro eliminado correctamente.",
                                MessageType.Info, MessageButtons.Ok).ShowDialog();
                            SystemSounds.Asterisk.Play();
                            gridSegurosData.ItemsSource = cargarGrid().DefaultView;
                        }
                        else
                        {
                            SystemSounds.Hand.Play();
                            new MessageBoxCustom("Error: No se encontró el seguro.",
                                MessageType.Error, MessageButtons.Ok).ShowDialog();
                        }
                    }
                }
                catch (DbUpdateException dbEx)
                {
                    SystemSounds.Hand.Play();
                    new MessageBoxCustom("Error de base de datos: " + dbEx.InnerException?.Message,
                        MessageType.Error, MessageButtons.Ok).ShowDialog();
                }
                catch (Exception ex)
                {
                    SystemSounds.Hand.Play();
                    new MessageBoxCustom("Error inesperado: " + ex.Message,
                        MessageType.Error, MessageButtons.Ok).ShowDialog();
                }
            }
        }

        // EDITAR
        private void btnEditar_Click(object sender, RoutedEventArgs e)
        {
            int idSeguro = (int)((Button)sender).CommandParameter;

            SystemSounds.Exclamation.Play();
            if (new MessageBoxCustom($"¿Desea actualizar el seguro con ID: {idSeguro}?",
                MessageType.Confirmation, MessageButtons.YesNo).ShowDialog() == true)
            {
                try
                {
                    using (var con = new CarrengoContext())
                    {
                        // Se usa AsNoTracking para evitar conflictos de tracking
                        var s = con.Seguros
                            .AsNoTracking()
                            .FirstOrDefault(x => x.IdSeguro == idSeguro);

                        if (s != null)
                        {
                            vtaAgregarSeguro v = new vtaAgregarSeguro();
                            v.lblPRINCIPAL.Text = "Actualizar Seguro";
                            v.btnActualizar.Visibility = Visibility.Visible;
                            v.btnGuardar.Visibility = Visibility.Collapsed;
                            v.id = idSeguro;

                            //  Llenar campos
                            v.cmbProveedor.SelectedValue = s.IdProveedor;
                            v.cmbTipoSeguro.Text = s.Tipo;
                            v.txtCosto.Text = s.Costo.ToString("F2");
                            v.txtCobertura.Text = s.Cobertura;
                            //v.txtDescripcion.Text = s.Descripcion;
                            v.txtNumeroPoliza.Text = s.NumeroPoliza;
                            v.dpFechaInicio.SelectedDate = s.FechaVigenciaInicio.HasValue ? s.FechaVigenciaInicio.Value.ToDateTime(TimeOnly.MinValue) : null;
                            v.dpFechaFin.SelectedDate = s.FechaVigenciaFin.HasValue ? s.FechaVigenciaFin.Value.ToDateTime(TimeOnly.MinValue) : null;
                            v.chkActivo.IsChecked = s.Activo;

                            SystemSounds.Asterisk.Play();
                            Window owner = Window.GetWindow(this);
                            v.Owner = owner;
                            v.ShowDialog();
                        }
                        else
                        {
                            SystemSounds.Hand.Play();
                            new MessageBoxCustom("Error: No se encontró el seguro.",
                                MessageType.Error, MessageButtons.Ok).ShowDialog();
                        }
                    }
                }
                catch (DbUpdateException dbEx)
                {
                    SystemSounds.Hand.Play();
                    new MessageBoxCustom("Error de base de datos: " + dbEx.InnerException?.Message,
                        MessageType.Error, MessageButtons.Ok).ShowDialog();
                }
                catch (Exception ex)
                {
                    SystemSounds.Hand.Play();
                    new MessageBoxCustom("Error inesperado: " + ex.Message,
                        MessageType.Error, MessageButtons.Ok).ShowDialog();
                }
            }
        }

        // CONSULTAR
        private void btnConsultar_Click(object sender, RoutedEventArgs e)
        {
            int idSeguro = (int)((Button)sender).CommandParameter;

            SystemSounds.Exclamation.Play();
            if (new MessageBoxCustom($"¿Desea consultar el seguro con ID: {idSeguro}?",
                MessageType.Confirmation, MessageButtons.YesNo).ShowDialog() == true)
            {
                try
                {
                    using (var con = new CarrengoContext())
                    {
                        var s = con.Seguros
                            .AsNoTracking()
                            .FirstOrDefault(x => x.IdSeguro == idSeguro);

                        if (s != null)
                        {
                            vtaAgregarSeguro v = new vtaAgregarSeguro();
                            v.lblPRINCIPAL.Text = "Detalles del Seguro";
                            v.btnGuardar.Visibility = Visibility.Collapsed;
                            v.btnActualizar.Visibility = Visibility.Collapsed;
                            v.btnLimpiar.Visibility = Visibility.Collapsed;

                            // Llenar campos (solo lectura)
                            v.cmbProveedor.SelectedValue = s.IdProveedor;
                            v.cmbProveedor.IsEnabled = false;
                            v.cmbTipoSeguro.Text = s.Tipo; v.cmbTipoSeguro.IsEnabled = false;
                            v.txtCosto.Text = s.Costo.ToString("F2"); v.txtCosto.IsEnabled = false;
                            v.txtCobertura.Text = s.Cobertura; v.txtCobertura.IsEnabled = false;
                            //v.txtDescripcion.Text = s.Descripcion; v.txtDescripcion.IsEnabled = false;
                            v.txtNumeroPoliza.Text = s.NumeroPoliza; v.txtNumeroPoliza.IsEnabled = false;
                            v.dpFechaInicio.SelectedDate = s.FechaVigenciaInicio.HasValue ? s.FechaVigenciaInicio.Value.ToDateTime(TimeOnly.MinValue) : null;
                            v.dpFechaInicio.IsEnabled = false;
                            v.dpFechaFin.SelectedDate = s.FechaVigenciaFin.HasValue ? s.FechaVigenciaFin.Value.ToDateTime(TimeOnly.MinValue) : null;
                            v.dpFechaFin.IsEnabled = false;
                            v.chkActivo.IsChecked = s.Activo;
                            v.chkActivo.IsEnabled = false;

                            SystemSounds.Asterisk.Play();
                            Window owner = Window.GetWindow(this);
                            v.Owner = owner;
                            v.ShowDialog();
                        }
                        else
                        {
                            SystemSounds.Hand.Play();
                            new MessageBoxCustom("Error: No se encontró el seguro.",
                                MessageType.Error, MessageButtons.Ok).ShowDialog();
                        }
                    }
                }
                catch (DbUpdateException dbEx)
                {
                    SystemSounds.Hand.Play();
                    new MessageBoxCustom("Error de base de datos: " + dbEx.InnerException?.Message,
                        MessageType.Error, MessageButtons.Ok).ShowDialog();
                }
                catch (Exception ex)
                {
                    SystemSounds.Hand.Play();
                    new MessageBoxCustom("Error inesperado: " + ex.Message,
                        MessageType.Error, MessageButtons.Ok).ShowDialog();
                }
            }
        }

        // BÚSQUEDA
        private void buscando(object sender, TextChangedEventArgs e)
        {
           // cmbFiltroProveedor.SelectedIndex = -1;
            gridSegurosData.ItemsSource = buscarSeguros(txtBuscar.Text).DefaultView;
        }

        // CARGAR GRID
        private DataTable cargarGrid()
        {
            using (var context = new CarrengoContext())
            {
                DataTable dt = new DataTable();
                string consulta = @"
                    select s.IdSeguro, s.Tipo, s.Costo, s.Cobertura, s.NumeroPoliza, p.NombreEmpresa as ProveedorNombre, s.FechaVigenciaFin as Vigencia from seguros s inner join Proveedores p on s.IdProveedor = p.IdProveedor";

                using (SqlConnection con = (SqlConnection)context.Database.GetDbConnection())
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();

                    SqlCommand cmd = new SqlCommand(consulta, con);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
                return dt;
            }
        }

        // BUSCAR
        private DataTable buscarSeguros(string buscar)
        {
            using (var context = new CarrengoContext())
            {
                DataTable dt = new DataTable();
                string consulta = @"sp_BuscarSeguro2";

                using (SqlConnection con = (SqlConnection)context.Database.GetDbConnection())
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();

                    SqlCommand cmd = new SqlCommand(consulta, con);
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

      



    }




}

