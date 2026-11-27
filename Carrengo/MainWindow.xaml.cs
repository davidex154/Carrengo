using Carrengo.Models;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Carrengo.Views;
using Carrengo.Clases;
using System.Security.RightsManagement;
using System.Media;
using Carrengo.Views.clientesView;
using Carrengo.Views.Proveedores;
using Carrengo.Views.InspeccionesView;
using Carrengo.Views.VehiculosView;
using Carrengo.RentasView;

namespace Carrengo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static Empleado emp = new Empleado();
        public static int idGlobal;
        public MainWindow(Empleado c)
        {
            InitializeComponent();
            emp = c;
            idGlobal=emp.IdEmpleado;
            txtbCuenta.Text = emp.Nombre;
            Accesos(); //para ver que botnoes se mostraran al empleado
            ServicioNavegacion.Instance.Inicializar(contenedorVistas);
            //ServicioNavegacion.Instance.NavigationChanged += (s, e) => ActualizarBotonRegresar(); //  Suscribirse al evento NavigationChange  Cada vez que NavigationService cambie de vista o regrese,
            //                                                                                      // se ejecutará ActualizarBotonRegresar() automáticamente pero esto ya no lo ocupo porque decidi no tener el boton 
                                                                                             // regresar en la ventana principal, pero dejo comentado por si acaso " "  llego a cambiar de opinion
            ServicioNavegacion.Instance.NavegarA(new DashboardUserControl());
            //ServicioNavegacion.Instance.NavigationChanged += (s, e) => ActualizarBotonRegresar(); // el evento listener para lo del boton en el mainwindow que ya no ocupo

            //ActualizarBotonRegresar(); // mas de lo mismo que ya no va xD
            btnDashboard.Focus();
        }
        //private void ActualizarBotonRegresar()
        //{
        //    btnRegresar.IsEnabled = ServicioNavegacion.Instance.PuedeRegresar();
        //}

        private readonly SolidColorBrush colorActivo = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FBFBFC")); //ED8A2A
        private readonly SolidColorBrush colorNormal = new SolidColorBrush(Colors.Transparent);
        
        private void MarcarBotonActivo( ListViewItem lstv)
        {
            // Restablecer todos los botones a color normal
            //btnDashboard.Background = colorNormal;
            //btnRentas.Background = colorNormal;
            //btnVehiculos.Background = colorNormal;
            //btnClientes.Background = colorNormal;
            //btnInspecciones.Background = colorNormal;
            //btnEnmpleados.Background = colorNormal;
            //btnReportes.Background = colorNormal;
            //btnProveedores.Background = colorNormal;
            //reestablecer el color de los listv

            lstvDashboard.Background = colorNormal;
            lstvRentas.Background = colorNormal;
            lstvVehiculos.Background= colorNormal;
            lstvClientes.Background= colorNormal;
            lstvInspecciones.Background = colorNormal;
            lstvEmpleados.Background= colorNormal;
            lstvReportes.Background= colorNormal;
            lstvReportes.Background = colorNormal;
            lstvProveedores.Background = colorNormal;

            //borderbrush
            lstvDashboard.BorderBrush = colorNormal;
            lstvRentas.BorderBrush = colorNormal;
            lstvVehiculos.BorderBrush = colorNormal;
            lstvClientes.BorderBrush = colorNormal;
            lstvInspecciones.BorderBrush = colorNormal;
            lstvEmpleados.BorderBrush = colorNormal;
            lstvReportes.BorderBrush = colorNormal;
            lstvReportes.BorderBrush = colorNormal;
            lstvProveedores.BorderBrush = colorNormal;  
            // Marcar el botón activo
            //botonActivo.Background = colorActivo;
            lstv.Background = colorActivo;
            lstv.BorderBrush = colorActivo;
        }
        private void btnEnmpleados_Click(object sender, RoutedEventArgs e)
        {
            ServicioNavegacion.Instance.NavegarA(new EmpleadoUserControl());
            MarcarBotonActivo( lstvEmpleados);
            btnShowHide.IsChecked = false;
        }


        private void btnMinimizar_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void btnMaximizarRestaurar_Click(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Normal)
            {
                imgMximizarRestaurar.Source = new BitmapImage(new Uri("pack://Application:,,, /scs/icons/normalScreen.png"));
                WindowState = WindowState.Maximized;
            }
            else
            {
                imgMximizarRestaurar.Source = new BitmapImage(new Uri("pack://Application:,,, /scs/icons/fullScreen.png"));
                WindowState = WindowState.Normal;

            }
        }

        private void btnCerrar_Click(object sender, RoutedEventArgs e)
        {
            SystemSounds.Beep.Play();
            if (new MessageBoxCustom("¿Desea salir del programa?",MessageType.Warning,MessageButtons.YesNo).ShowDialog()==true)
            {
                Environment.Exit(0);
            }
            
        }

        private void TBShow(object sender, RoutedEventArgs e)
        {
            grdContent.Opacity = 0.5;
        }

        private void TBHide(object sender, RoutedEventArgs e)
        {
            grdContent.Opacity = 1;
        }

        private void PreviewMouseLeftButtonDownBG(object sender, MouseButtonEventArgs e)
        {
            btnShowHide.IsChecked = false;

        }

        private void btnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {

            SystemSounds.Exclamation.Play();   
            if (new MessageBoxCustom("¿Desea cerrar sesión?",MessageType.Warning,MessageButtons.YesNo).ShowDialog()==true)
            {
                var login = new vtaLogin();    
                this.Close();   
                login.Show();   
            }
        }

        private void btnReportes_Click(object sender, RoutedEventArgs e)
        {
            ServicioNavegacion.Instance.NavegarA(new ReportesControl());
            MarcarBotonActivo(lstvReportes);
            btnShowHide.IsChecked = false;
        }

        private void Accesos()
        {
            if (emp.VehiculosGestion==false)
            {
                lstvVehiculos.Visibility = Visibility.Collapsed;
            }
            if (emp.ClientesGestion == false)
            {
                lstvClientes.Visibility = Visibility.Collapsed;  
            }
            if (emp.RentasGestion==false)
            {
                lstvRentas.Visibility = Visibility.Collapsed;
            }
            
            if (emp.InspeccionesGestion==false)
            {
                lstvInspecciones.Visibility = Visibility.Collapsed;  
            }
            if (emp.ReportesAcceso==false)
            {
                lstvReportes.Visibility = Visibility.Collapsed;
            }
            if (emp.ProveedoresGestion==false)
            {
                lstvProveedores.Visibility = Visibility.Collapsed;
            }
            if (emp.EmpleadosGestion==false)
            {
                lstvEmpleados.Visibility = Visibility.Collapsed;
            }
        }

        private void btnClientes_Click(object sender, RoutedEventArgs e)
        {
            ServicioNavegacion.Instance.NavegarA(new ClientesUserControl());
            MarcarBotonActivo( lstvClientes);
            btnShowHide.IsChecked = false;
        }

        private void btnProveedores_Click(object sender, RoutedEventArgs e)
        {
            ServicioNavegacion.Instance.NavegarA(new ProveedoresUserControl());
            MarcarBotonActivo(lstvProveedores);
            btnShowHide.IsChecked = false;
        }

        private void btnInspecciones_Click(object sender, RoutedEventArgs e)
        {
            ServicioNavegacion.Instance.NavegarA(new InspeccionesUserControl());
            MarcarBotonActivo(lstvInspecciones);
            btnShowHide.IsChecked = false;
        }

        private void btnVehiculos_Click(object sender, RoutedEventArgs e)
        {
            ServicioNavegacion.Instance.NavegarA(new VehiculosUserControl());
            MarcarBotonActivo (lstvVehiculos);  
            btnShowHide.IsChecked = false;
        }

        private void btnRentas_Click(object sender, RoutedEventArgs e)
        {
            ServicioNavegacion.Instance.NavegarA(new RentasUserControl());
            MarcarBotonActivo(lstvRentas);
            btnShowHide.IsChecked = false;

        }

        private void btnDashboard_Click(object sender, RoutedEventArgs e)
        {
            ServicioNavegacion.Instance.NavegarA(new DashboardUserControl());
            MarcarBotonActivo(lstvDashboard);
            btnShowHide.IsChecked = false;
        }
    }
}