using Carrengo.Clases;
using Carrengo.Models;
using Carrengo.Views.Proveedores;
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

namespace Carrengo.Views.InspeccionesView
{
    /// <summary>
    /// Lógica de interacción para InspeccionesUserControl.xaml
    /// </summary>
    public partial class InspeccionesUserControl : UserControl
    {
        public InspeccionesUserControl()
        {
            InitializeComponent();
            gridInspeccionesData.ItemsSource = cargarGrid().DefaultView;
            CargarTipos();
        }

        private void btRegresar_Click(object sender, RoutedEventArgs e)
        {
            ServicioNavegacion.Instance.Regresar();
        }


        public void CargarTipos()
        {
            using (CarrengoContext con = new CarrengoContext())
            {
                using (SqlConnection conn = (SqlConnection)con.Database.GetDbConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    string consulta = "SELECT Tipo FROM Inspecciones";

                    SqlCommand command = new SqlCommand(consulta, conn);

                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbFiltroTipo.ItemsSource = dt.DefaultView;
                        cmbFiltroTipo.DisplayMemberPath = "Tipo"; // lo que se muestra
                        cmbFiltroTipo.SelectedValuePath = "Tipo";     // lo que se guarda
                    }
                }
            }
        }
        private void cmbFiltroTipo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string  tipo =  (string)cmbFiltroTipo.SelectedValue;
            gridInspeccionesData.ItemsSource = buscarInspecciones(tipo).DefaultView;
        }

        private void btnAgregarInspeccion_Click(object sender, RoutedEventArgs e)
        {
            Window owner = Window.GetWindow(this);
            var v = new vtaAgregarInspeccion();
            v.Owner = owner;
            v.ShowDialog();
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

                        var p = con.Inspecciones.Find(ide);
                        if (p != null)
                        {
                            con.Inspecciones.Remove(p);
                            con.SaveChanges();
                            new MessageBoxCustom("Registro  Eliminado correctamente", MessageType.Info, MessageButtons.Ok).ShowDialog();
                            SystemSounds.Asterisk.Play();
                            ServicioNavegacion.Instance.NavegarA(new ProveedoresUserControl());




                        }
                        else
                        {
                            SystemSounds.Hand.Play();
                            new MessageBoxCustom("Error al  encontrar la inspeccion", MessageType.Error, MessageButtons.Ok).ShowDialog();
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
        private void btnEditar_Click(object sender, RoutedEventArgs e)
        {

            int ide = (int)((Button)sender).CommandParameter;


            SystemSounds.Exclamation.Play();
            if (new MessageBoxCustom($"¿Desea Actualizar el registro \npara la inspecciion con id: {ide} ?", MessageType.Confirmation, MessageButtons.YesNo).ShowDialog() == true)
            {
                try
                {
                    using (var con = new CarrengoContext())
                    {

                        var p = con.Inspecciones.Find(ide);
                        if (p != null)
                        {
                            vtaAgregarInspeccion v = new vtaAgregarInspeccion();
                            v.lblPRINCIPAL.Text = "Actualizar Proveedor";
                            v.btnActualizar.Visibility = Visibility.Visible;
                            v.btnGuardar.Visibility = Visibility.Collapsed;
                            v.id = ide;

                            v.cmbRenta.SelectedValue = p.IdRenta;
                            v.cmbEmpleado.SelectedValue = p.IdEmpleado;

                            v.dpFechaInspeccion.SelectedDate = p.FechaInspeccion;
                            v.txtTipo.Text = p.Tipo;    
                            v.txtCombustible.Text = p.Combustible;
                            v.txtKilometraje.Text = p.Kilometraje.ToString();
                            v.txtObservaciones.Text = p.Observaciones;
                            v.txtDanios.Text = p.Danios;
                            v.txtRutaFotos.Text = p.RutaFotos;  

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

        private void btnConsultar_Click(object sender, RoutedEventArgs e)
        {

            int ide = (int)((Button)sender).CommandParameter;


            SystemSounds.Exclamation.Play();
            if (new MessageBoxCustom($"¿Desea Actualizar el registro \npara la inspecciion con id: {ide} ?", MessageType.Confirmation, MessageButtons.YesNo).ShowDialog() == true)
            {
                try
                {
                    using (var con = new CarrengoContext())
                    {

                        var p = con.Inspecciones.Find(ide);
                        if (p != null)
                        {
                            vtaAgregarInspeccion v = new vtaAgregarInspeccion();
                            v.lblPRINCIPAL.Text = "Actualizar Proveedor";
                            v.btnActualizar.Visibility = Visibility.Collapsed;
                            v.btnGuardar.Visibility = Visibility.Collapsed;
                            v.btnLimpiar.Visibility = Visibility.Collapsed;
                            v.id = ide;

                            v.cmbRenta.SelectedValue = p.IdRenta; v.cmbRenta.IsEnabled = false;  
                            v.cmbEmpleado.SelectedValue = p.IdEmpleado; v.cmbEmpleado.IsEnabled = false;

                            v.dpFechaInspeccion.SelectedDate = p.FechaInspeccion; v.dpFechaInspeccion.IsEnabled = false;
                            v.txtTipo.Text = p.Tipo; v.txtTipo.IsEnabled = false;
                            v.txtCombustible.Text = p.Combustible; v.txtCombustible.IsEnabled = false;
                            v.txtKilometraje.Text = p.Kilometraje.ToString(); v.txtKilometraje.IsEnabled = false;
                            v.txtObservaciones.Text = p.Observaciones; v.txtObservaciones.IsEnabled = false;
                            v.txtDanios.Text = p.Danios; v.txtDanios.IsEnabled = false;
                            v.txtRutaFotos.Text = p.RutaFotos; v.txtRutaFotos.IsEnabled = false;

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


        private void buscando(object sender, TextChangedEventArgs e)
        {
            gridInspeccionesData.ItemsSource = buscarInspecciones(txtBuscar.Text).DefaultView;
        }

        private DataTable cargarGrid()
        {
            using (var context = new CarrengoContext())
            {
                DataTable dt = new DataTable();
                string consulta = "SELECT i.IdInspeccion,i.IdRenta,i.Tipo,i.FechaInspeccion,e.Nombre,i.Combustible,i.Kilometraje,i.Observaciones,i.Danios" +
                    " FROM Inspecciones i LEFT JOIN Empleados e ON i.IdEmpleado = e.IdEmpleado ORDER BY i.FechaInspeccion DESC";

                using (SqlConnection con = (SqlConnection)context.Database.GetDbConnection())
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

        private DataTable buscarInspecciones(string buscar)
        {
            using (var context = new CarrengoContext())
            {
                DataTable dt = new DataTable();
                string consulta = @"
                        SELECT 
                            i.IdInspeccion, i.IdRenta, i.Tipo, i.FechaInspeccion, e.Nombre,
                            i.Combustible, i.Kilometraje, i.Observaciones, i.Danios
                        FROM Inspecciones i
                        INNER JOIN Empleados e ON i.IdEmpleado = e.IdEmpleado
                        WHERE 
                            i.IdEmpleado = TRY_CAST(@buscar AS INT) OR
                            i.IdRenta = TRY_CAST(@buscar AS INT) OR
                            i.IdInspeccion = TRY_CAST(@buscar AS INT) OR
                            e.Nombre LIKE '%' + @buscar + '%' OR
                            i.Tipo LIKE '%' + @buscar + '%'
                        ORDER BY i.FechaInspeccion DESC "; // Usé tu versión simplificada aquí

                using (SqlConnection con = (SqlConnection)context.Database.GetDbConnection())
                {
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    using (SqlCommand cmd = new SqlCommand(consulta, con))
                    {
                        // CAMBIO CLAVE: Cambiar a CommandType.Text
                        cmd.CommandType = CommandType.Text;

                        // Usar @buscar como parámetro de la consulta directa
                        cmd.Parameters.AddWithValue("@buscar", buscar);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
                return dt;
            }

        }


    }
}
