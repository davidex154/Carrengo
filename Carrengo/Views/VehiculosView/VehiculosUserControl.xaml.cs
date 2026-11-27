using Carrengo.Clases;
using Carrengo.Models;
using Carrengo.Views.Proveedores;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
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
using Carrengo.Views.VehiculosView;

namespace Carrengo.Views.VehiculosView
{
    /// <summary>
    /// Lógica de interacción para VehiculosUserControl.xaml
    /// </summary>
    public partial class VehiculosUserControl : UserControl
    {
        public VehiculosUserControl()
        {
            InitializeComponent();
           
            gridVehiculosData.ItemsSource = cargarGrid().DefaultView;
            cargarEstadisticas();
            txtBuscar.Text = string.Empty;  
        }
        
        private void btRegresar_Click(object sender, RoutedEventArgs e)
        {
            ServicioNavegacion.Instance.Regresar();
        }

        private void buscando(object sender, TextChangedEventArgs e)
        {
           gridVehiculosData.ItemsSource = buscar(txtBuscar.Text).DefaultView;
        }

        private void cmbFiltroEstado_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string estado = (cmbFiltroEstado.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Todos";
            string tipo = (cmbFiltroTipo.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Todos";

            if (estado == "Todos" && tipo == "Todos")
            {
                gridVehiculosData.ItemsSource = cargarGrid().DefaultView;
            }
            else
            {
                gridVehiculosData.ItemsSource = metodoFiltrado(estado, tipo).DefaultView;
            }
        }

        private void cmbFiltroTipo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string estado = (cmbFiltroEstado.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Todos";
            string tipo = (cmbFiltroTipo.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Todos";

            if (estado == "Todos" && tipo == "Todos")
            {
                gridVehiculosData.ItemsSource = cargarGrid().DefaultView;
            }
            else
            {
                gridVehiculosData.ItemsSource = metodoFiltrado(estado, tipo).DefaultView;
            }
        }

        private void btnAgregarVehiculo_Click(object sender, RoutedEventArgs e)
        {
            var v = new vtaAgregarVehiculo();
            v.Owner = Window.GetWindow(this);
            v.ShowDialog();
        }

        private void btnConsultar_Click(object sender, RoutedEventArgs e)
        {
            string placa = (string)((Button)sender).CommandParameter;

            SystemSounds.Asterisk.Play();

            try
            {
                using (var con = new CarrengoContext())
                {
                    var vehiculo = con.Vehiculos.FirstOrDefault(v => v.Placa == placa);

                    if (vehiculo != null)
                    {
                        // Crear ventana de consulta
                        vtaAgregarVehiculo v = new vtaAgregarVehiculo();
                        v.lblPRINCIPAL.Text = "Consulta de Vehículo";
                        v.btnActualizar.Visibility = Visibility.Collapsed;
                        v.btnGuardar.Visibility = Visibility.Collapsed;
                        v.btnLimpiar.Visibility = Visibility.Collapsed;
                        v.btnActualizar.IsEnabled = false;
                        v.btnGuardar.IsEnabled = false;
                        v.btnLimpiar.IsEnabled = false;
                        v.btnAgregarImagen.IsEnabled = false;
                        v.btnAgregarImagen.IsEnabled = false; // Deshabilitar botón de imagen si existe
                        
                        // Deshabilitar todos los TextBox, ComboBox y DatePicker
                        v.txtPlaca.IsEnabled = false;
                        v.txtModelo.IsEnabled = false;
                        v.txtAnio.IsEnabled = false;
                        v.cmbTipoTransmision.IsEnabled = false;
                        v.txtKilometraje.IsEnabled = false;
                        v.txtMarca.IsEnabled = false;
                        v.cmbTipo.IsEnabled = false;
                        v.txtColor.IsEnabled = false;
                        v.txtNumeroAsientos.IsEnabled = false;
                        v.cmbEstado.IsEnabled = false;
                        v.txtPrecioDia.IsEnabled = false;
                        v.txtPrecioHora.IsEnabled = false;
                        v.txtRutaImagen.IsEnabled = false;

                        // Rellenamos los datos
                        v.txtPlaca.Text = vehiculo.Placa;
                        v.txtModelo.Text = vehiculo.Modelo;
                        v.txtAnio.Text = vehiculo.Anio.ToString();
                        v.cmbTipoTransmision.Text = vehiculo.TipoTransmision;
                        v.txtKilometraje.Text = vehiculo.Kilometraje.ToString();
                        v.txtMarca.Text = vehiculo.Marca;
                        v.cmbTipo.Text = vehiculo.Tipo;
                        v.txtColor.Text = vehiculo.Color;
                        v.txtNumeroAsientos.Text = vehiculo.NumeroAsientos.ToString();
                        v.cmbEstado.Text = vehiculo.Estado;
                        v.txtPrecioDia.Text = vehiculo.PrecioPorDia.ToString("0.00");
                        v.txtPrecioHora.Text = vehiculo.PrecioPorHora.HasValue ? vehiculo.PrecioPorHora.Value.ToString("0.00") : "0.00";

                        // Mostrar imagen si existe
                        if (vehiculo.ImagenVehiculo != null && vehiculo.ImagenVehiculo.Length > 0)
                        {
                            v.imgVehiculo.Source = vtaAgregarVehiculo.ConvertirBytesAImagen(vehiculo.ImagenVehiculo);
                        }

                        // Deshabilitar la imagen para que no puedan interactuar
                        v.imgVehiculo.IsEnabled = false;

                        // Mostrar la ventana en modo de solo lectura
                        Window owner = Window.GetWindow(this);
                        v.Owner = owner;
                        v.ShowDialog();
                    }
                    else
                    {
                        SystemSounds.Hand.Play();
                        new MessageBoxCustom("Error: No se encontró el vehículo en la base de datos.",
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

        private void btnEditar_Click(object sender, RoutedEventArgs e)
        {

            string placa = (string)((Button)sender).CommandParameter;

            SystemSounds.Exclamation.Play();
            if (new MessageBoxCustom($"¿Desea actualizar el registro del vehículo con placa: {placa}?",
                MessageType.Confirmation, MessageButtons.YesNo).ShowDialog() == true)
            {
                try
                {
                    using (var con = new CarrengoContext())
                    {
                        var vehiculo = con.Vehiculos.FirstOrDefault(v => v.Placa == placa);

                        if (vehiculo != null)
                        {
                            // Crear ventana de edición
                            vtaAgregarVehiculo v = new vtaAgregarVehiculo();
                            v.lblPRINCIPAL.Text = "Actualizar Vehículo";
                            v.btnActualizar.Visibility = Visibility.Visible;
                            v.btnGuardar.Visibility = Visibility.Collapsed;

                            // Pasamos la placa (clave primaria)
                            v.idVehiculo = placa;

                            // Rellenamos los controles con los datos actuales
                            v.txtPlaca.Text = vehiculo.Placa; v.txtPlaca.IsEnabled = false;
                            v.txtModelo.Text = vehiculo.Modelo;
                            v.txtAnio.Text = vehiculo.Anio.ToString();
                            v.cmbTipoTransmision.Text = vehiculo.TipoTransmision;
                            v.txtKilometraje.Text = vehiculo.Kilometraje.ToString();
                            v.txtMarca.Text = vehiculo.Marca;
                            v.cmbTipo.Text = vehiculo.Tipo;
                            v.txtColor.Text = vehiculo.Color;
                            v.txtNumeroAsientos.Text = vehiculo.NumeroAsientos.ToString();
                            v.cmbEstado.Text = vehiculo.Estado;
                            v.txtPrecioDia.Text = vehiculo.PrecioPorDia.ToString("0.00");
                            v.txtPrecioHora.Text = vehiculo.PrecioPorHora.HasValue ? vehiculo.PrecioPorHora.Value.ToString("0.00") : "0.00";

                            // Cargar la imagen si existe
                            if (vehiculo.ImagenVehiculo != null && vehiculo.ImagenVehiculo.Length > 0)
                            {
                                BitmapImage image = new BitmapImage();
                                using (var ms = new MemoryStream(vehiculo.ImagenVehiculo))
                                {
                                    image.BeginInit();
                                    image.CacheOption = BitmapCacheOption.OnLoad;
                                    image.StreamSource = ms;
                                    image.EndInit();
                                }
                                v.imgVehiculo.Source = image;
                                v.imgVehiculo.Source = vtaAgregarVehiculo.ConvertirBytesAImagen(vehiculo.ImagenVehiculo);
                            }

                            SystemSounds.Asterisk.Play();
                            Window owner = Window.GetWindow(this);
                            v.Owner = owner;
                            v.ShowDialog();
                        }
                        else
                        {
                            SystemSounds.Hand.Play();
                            new MessageBoxCustom("Error: No se encontró el vehículo en la base de datos.",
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

        private void btnEliminar_Click(object sender, RoutedEventArgs e)
        {



            string placa = (string)((Button)sender).CommandParameter;


            using (var context = new CarrengoContext())
            {
                var emp = context.Empleados.Find(MainWindow.idGlobal);

                if (emp.VehiculosEliminar == false)
                {
                    SystemSounds.Hand.Play();
                    new MessageBoxCustom($"Usuario '{emp.Nombre}' no tiene privilegios suficientes para ejecutar esta accion.", MessageType.Error, MessageButtons.Ok).ShowDialog();
                    return;
                }

                SystemSounds.Exclamation.Play();
                if (new MessageBoxCustom($"¿Desea Eliminar el registro ?", MessageType.Confirmation, MessageButtons.YesNo).ShowDialog() == true)
                {
                    try
                    {
                        using (var con = new CarrengoContext())
                        {

                            var p = con.Vehiculos.FirstOrDefault(x => x.Placa == placa);
                            if (p != null)
                            {
                                con.Vehiculos.Remove(p);
                                con.SaveChanges();
                                new MessageBoxCustom("Registro  Eliminado correctamente", MessageType.Info, MessageButtons.Ok).ShowDialog();
                                SystemSounds.Asterisk.Play();
                                ServicioNavegacion.Instance.NavegarA(new VehiculosUserControl());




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
        }

        private DataTable cargarGrid()
        {
            using (var context = new CarrengoContext())
            {
                DataTable dt = new DataTable();
                string consulta = "SELECT Placa,Marca, Modelo,Anio,Color,Tipo,Estado,PrecioPorDia,Kilometraje FROM Vehiculos ORDER BY Placa;";

                using (SqlConnection con = (SqlConnection)context.Database.GetDbConnection())
                {
                    if (con.State is  ConnectionState.Closed)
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



        private void cargarEstadisticas()
        {
            try
            {
                using (var con = new CarrengoContext())
                {

                    using (SqlConnection conn = (SqlConnection)con.Database.GetDbConnection())
                    {
                        conn.Open();
                        string query = @"
                SELECT 
                    COUNT(*) AS Total,
                    SUM(CASE WHEN Estado = 'Disponible' THEN 1 ELSE 0 END) AS Disponibles,
                    SUM(CASE WHEN Estado = 'Rentado' THEN 1 ELSE 0 END) AS Rentados,
                    SUM(CASE WHEN Estado = 'Mantenimiento' THEN 1 ELSE 0 END) AS Mantenimiento
                FROM Vehiculos; ";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {

                                if (reader.Read())
                                {
                                    int total = reader["Total"] != DBNull.Value ? Convert.ToInt32(reader["Total"]) : 0;
                                    int disponibles = reader["Disponibles"] != DBNull.Value ? Convert.ToInt32(reader["Disponibles"]) : 0;
                                    int rentados = reader["Rentados"] != DBNull.Value ? Convert.ToInt32(reader["Rentados"]) : 0;
                                    int mantenimiento = reader["Mantenimiento"] != DBNull.Value ? Convert.ToInt32(reader["Mantenimiento"]) : 0;

                                    // asigna los valores a los txt
                                    txtTotalVehiculos.Text = $"Total: {total}";
                                    txtDisponibles.Text = $"Disponibles: {disponibles}";
                                    txtRentados.Text = $"Rentados: {rentados}";
                                    txtMantenimiento.Text = $"Mantenimiento: {mantenimiento}";
                                }



                            }
                        }
                    }


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar las estadísticas: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        private DataTable buscar(string buscar)
        {
            using (var context = new CarrengoContext())
            {
                DataTable dt = new DataTable();
                string consulta = "sp_Buscar_Vehiculos";
                using (SqlConnection con = (SqlConnection)context.Database.GetDbConnection())
                {
                    if (con.State is not ConnectionState.Closed)
                    {
                        con.Open();
                    }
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

        private DataTable metodoFiltrado(string estado, string tipo)
        {
            using (var context = new CarrengoContext())
            {
                DataTable dt = new DataTable();
                string consulta = "sp_FiltrarVehiculos";
                using (SqlConnection con = (SqlConnection)context.Database.GetDbConnection())
                {
                    if (con.State is not ConnectionState.Closed)
                    {
                        con.Open();
                    }
                    SqlCommand cmd = new SqlCommand(consulta, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    // Si es "Todos", enviamos NULL
                    cmd.Parameters.AddWithValue("@estado", estado == "Todos" ? DBNull.Value : estado);
                    cmd.Parameters.AddWithValue("@tipo", tipo == "Todos" ? DBNull.Value : tipo);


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
