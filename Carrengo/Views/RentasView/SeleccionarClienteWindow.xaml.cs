using Carrengo.Models;
using Carrengo.Views.clientesView;
using System;
using System.Collections.Generic;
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
    /// Lógica de interacción para SeleccionarClienteWindow.xaml
    /// </summary>
    public partial class SeleccionarClienteWindow : Window
    {
        public SeleccionarClienteWindow()
        {
            InitializeComponent();
        }

        public  Cliente ClienteSeleccionado;
        private void ClienteExistente_Click(object sender, MouseButtonEventArgs e)
        {
            // Abrir ventana de búsqueda de cliente
            var buscarCliente = new BuscarClienteWindow();
            buscarCliente.Owner = this;

            if (buscarCliente.ShowDialog() == true)
            {
                ClienteSeleccionado = buscarCliente.ClienteSeleccionado;
                DialogResult = true;
                Close();
            }
        }

        private void ClienteNuevo_Click(object sender, MouseButtonEventArgs e)
        {
            // Abrir ventana de agregar cliente
            var agregarCliente = new vtaAgregarCliente();
            agregarCliente.Owner = this;

            if (agregarCliente.ShowDialog() == true)
            {
                ClienteSeleccionado = agregarCliente.cliente;
                DialogResult = true;
                Close();
            }
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }


    }
}
