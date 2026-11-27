using Carrengo.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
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
    /// Lógica de interacción para vtaBuscarSeguros.xaml
    /// </summary>
    public partial class vtaBuscarSeguros : Window
    {
        public vtaBuscarSeguros()
        {
            InitializeComponent();
            CargarSeguros();
        }
        private void CargarSeguros()
        {
            using (var context = new CarrengoContext())
            {
                DataTable dt = new DataTable();
                string consulta = " select IdSeguro, Tipo, Costo, Cobertura, Descripcion,NumeroPoliza from Seguros"; 

                using (SqlConnection conn = (SqlConnection)context.Database.GetDbConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    using (SqlDataAdapter da = new SqlDataAdapter(consulta, conn))
                    {
                        da.Fill(dt);
                    }
                }

                gridSeguros.ItemsSource = dt.DefaultView;
            }
        }

        private void txtBuscarSeguro_TextChanged(object sender, TextChangedEventArgs e)
        {
            string buscar = txtBuscarSeguro.Text.Trim();

            if (string.IsNullOrEmpty(buscar))
            {
                CargarSeguros();
                return;
            }

            using (var context = new CarrengoContext())
            {
                DataTable dt = new DataTable();
                string consulta = "sp_BuscarSeguro";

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

                gridSeguros.ItemsSource = dt.DefaultView;
            }
        }

        private void gridSeguros_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            SeleccionarCliente();
        }

        private void btnSeleccionar_Click(object sender, RoutedEventArgs e)
        {
            SeleccionarCliente();
        }

        public Seguro? seguroSeleccionado;

        private void SeleccionarCliente()
        {
            if (gridSeguros.SelectedItem != null)
            {
                DataRowView row = (DataRowView)gridSeguros.SelectedItem;
                int idSeguro = Convert.ToInt32(row["IdSeguro"]);

                // Obtener el cliente completo de la BD
                using (var context = new CarrengoContext())
                {
                    seguroSeleccionado = context.Seguros.Find(idSeguro);
                }

                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Por favor seleccione un seguro.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }

}
