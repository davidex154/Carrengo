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

namespace Carrengo.Views.RentasView
{
    /// <summary>
    /// Lógica de interacción para BuscarClienteWindow.xaml
    /// </summary>
    public partial class BuscarClienteWindow : Window
    {
        public BuscarClienteWindow()
        {
            InitializeComponent();
            CargarClientes();

        }

        private void CargarClientes()
        {
            using (var context = new CarrengoContext())
            {
                DataTable dt = new DataTable();
                string consulta = " select IdCliente, Nombre, FechaNacimiento, Sexo, DUI, Telefono, Email, DireccionCompleta  from clientes"; // O "sp_Listar_Clientes"

                using (SqlConnection conn = (SqlConnection)context.Database.GetDbConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    using (SqlDataAdapter da = new SqlDataAdapter(consulta, conn))
                    {
                        da.Fill(dt);
                    }
                }

                gridClientes.ItemsSource = dt.DefaultView;
            }
        }

        private void txtBuscarCliente_TextChanged(object sender, TextChangedEventArgs e)
        {
            string buscar = txtBuscarCliente.Text.Trim();

            if (string.IsNullOrEmpty(buscar))
            {
                CargarClientes();
                return;
            }

            using (var context = new CarrengoContext())
            {
                DataTable dt = new DataTable();
                string consulta = "sp_Buscar_Clientes";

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

                gridClientes.ItemsSource = dt.DefaultView;
            }
        }

        private void gridClientes_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            SeleccionarCliente();
        }

        private void btnSeleccionar_Click(object sender, RoutedEventArgs e)
        {
            SeleccionarCliente();
        }

        public  Cliente ClienteSeleccionado;

        private void SeleccionarCliente()
        {
            if (gridClientes.SelectedItem != null)
            {
                DataRowView row = (DataRowView)gridClientes.SelectedItem; //elemento seleccionado en el datagrid
                int idCliente = Convert.ToInt32(row["IdCliente"]);

                // Obtener el cliente completo de la BD
                using (var context = new CarrengoContext())
                {
                       ClienteSeleccionado = context.Clientes.Find(idCliente);
                }

                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Por favor seleccione un cliente.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}

