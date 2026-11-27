using Carrengo.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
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

namespace Carrengo.Views.RentasView.agregarRentaConsultores
{
    /// <summary>
    /// Lógica de interacción para vtaBuscarVehiculo.xaml
    /// </summary>
    public partial class vtaBuscarVehiculo : Window
    {
        public vtaBuscarVehiculo()
        {
            InitializeComponent();
            CargarVehiculos();
        }

        private void CargarVehiculos()
        {
            using (var context = new CarrengoContext())
            {
                DataTable dt = new DataTable();
                string consulta = "select Placa, Marca, Modelo, Anio, Color, Tipo, Estado, PrecioPorDia, PrecioPorHora , Kilometraje  from Vehiculos where Estado = 'Disponible' ";

                using (SqlConnection conn = (SqlConnection)context.Database.GetDbConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    using (SqlDataAdapter da = new SqlDataAdapter(consulta, conn))
                    {
                        da.Fill(dt);
                    }
                }

                gridVehiculos.ItemsSource = dt.DefaultView;
            }
        }

        private void txtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            string buscar = txtBuscar.Text.Trim();

            if (string.IsNullOrEmpty(buscar))
            {
                CargarVehiculos();
                return;
            }

            using (var context = new CarrengoContext())
            {
                DataTable dt = new DataTable();
                string consulta = "sp_Buscar_Vehiculos2";

                using (SqlConnection conn = (SqlConnection)context.Database.GetDbConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SqlCommand cmd = new SqlCommand(consulta, conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@buscar", buscar);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }

                gridVehiculos.ItemsSource = dt.DefaultView;
            }
        }

        private void gridVehiculos_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            SeleccionarCliente();
        }

        private void btnSeleccionar_Click(object sender, RoutedEventArgs e)
        {
            SeleccionarCliente();
        }

        public Vehiculo vehiculoSeleccionado;

        private void SeleccionarCliente()
        {
            if (gridVehiculos.SelectedItem != null)
            {
                DataRowView row = (DataRowView)gridVehiculos.SelectedItem;
                string placa = row["Placa"].ToString();

                // Obtener el cliente completo de la BD
                using (var context = new CarrengoContext())
                {
                    vehiculoSeleccionado = context.Vehiculos.FirstOrDefault(x=>x.Placa == placa);
                }

                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Por favor seleccione un vehiculo.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }


        private BitmapImage ConvertirBytesAImagen(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
                return null;

            BitmapImage imagen = new BitmapImage();
            using (var ms = new MemoryStream(bytes))
            {
                imagen.BeginInit();
                imagen.CacheOption = BitmapCacheOption.OnLoad;
                imagen.StreamSource = ms;
                imagen.EndInit();
            }
            imagen.Freeze(); // mejora rendimiento en WPF
            return imagen;
        }

        private void mostrarImagen(object sender, SelectedCellsChangedEventArgs e)
        {
            if (gridVehiculos.SelectedItem != null)
            {
                DataRowView row = (DataRowView)gridVehiculos.SelectedItem;
                string placa = row["Placa"].ToString();

                // Obtener el cliente completo de la BD
                using (var context = new CarrengoContext())
                {
                    var img = context.Vehiculos.FirstOrDefault(x => x.Placa == placa);
                    imgVehiculos.Source = ConvertirBytesAImagen(img.ImagenVehiculo);
                }


            }
            else
            {
                MessageBox.Show("Por favor seleccione un vehiculo.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                imgVehiculos.Source = new BitmapImage(new Uri("pack://application:,,,/scs/icons/AdminICON.png"));
            }
        }
    }
}
