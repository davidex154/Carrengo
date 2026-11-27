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
using System.Windows.Navigation;
using System.Windows.Shapes;
using LiveCharts;
using LiveCharts.Wpf;
using System.Linq;
using Carrengo.Models;
using System.Globalization;
using System.Drawing;


namespace Carrengo.Views
{
    /// <summary>
    /// Lógica de interacción para DashboardUserControl.xaml
    /// </summary>
    public partial class DashboardUserControl : UserControl
    {
        private CarrengoContext _context; //contexto de la base de datos
        public DashboardUserControl()
        {
            InitializeComponent();
            _context = new CarrengoContext();
            CargarDashboard();
        }


        private void CargarDashboard() //organiza el dashboard en 4 partes
        {
            CargarContadores();
            vehiculosGraf();
            RentasGraf();
            segurosGraf();
        }

        private void CargarContadores()
        {
            try
            {
                txtTotalRentas.Text = $"RENTAS: {_context.Rentas.Count()}";
                txtTotalVehiculos.Text = $"VEHICULOS: {_context.Vehiculos.Count()}";
                txtTotalSeguros.Text = $"SEGUROS: {_context.Seguros.Count()}";

            }
            catch (Exception ex)
            {
                txtTotalRentas.Text = "RENTAS: -";
                txtTotalVehiculos.Text = "VEHICULOS: - ";
                txtTotalSeguros.Text = "SEGUROS: - ";
            }
        }

        //vehiculos
        private void vehiculosGraf()
        {
            //obtiene los registros de las tablas y las convierten en lista
            var vehiculos = _context.Vehiculos.ToList();
            var rentas = _context.Rentas.ToList();

            //join entre vehiculos y rentas para contar cuantas veces se ha rentado cada vehiculo
            var joined = from v in vehiculos
                         join r in rentas on v.Placa equals r.Placa into gj //relaciona vehiculos con rentas por el campo Placa, gj almacenara todas las coincidencias
                         select new //crea un objeto
                         {
                             Placa = v.Placa,
                             Nombre = v.Marca + " " + v.Modelo,
                             Count = gj.Count() //cuantas rentas tiene cada vehiculo
                         };

            var top = joined //para ordenar los mas rentados
                .Where(x => x.Count > 0)
                .OrderByDescending(x => x.Count)
                .Take(6)
                .ToList();

            //validacion por si no hay datos es decir count = 0
            if (!top.Any())
            {
                chartVehiculos.Series = new SeriesCollection
                {
                    new ColumnSeries
                    {
                        Values = new ChartValues<int> { 0 }
                    }
                };

                chartVehiculos.AxisX = new AxesCollection
                {
                    new Axis { Labels = new[] { "Sin datos" } }
                };

                return;
            }

            // Colores de las barras
            var colores = new[]
            {
                System.Windows.Media.Color.FromRgb(52, 152, 219),
                System.Windows.Media.Color.FromRgb(46, 204, 113),
                System.Windows.Media.Color.FromRgb(155, 89, 182),
                System.Windows.Media.Color.FromRgb(241, 196, 15),
                System.Windows.Media.Color.FromRgb(230, 126, 34),
                System.Windows.Media.Color.FromRgb(231, 76, 60)
            };

            var series = new SeriesCollection(); // Crea una colección vacía para las series del gráfico
            var labels = new List<string>();  // Crea una lista para las etiquetas del eje X
            int index = 0;

            foreach (var item in top) //itera sobre cada vehiculo en la lista
            {
                var nombreCorto = item.Nombre.Length > 15 //que el nombe tiene mas de 15 caracteres
                    ? item.Nombre.Substring(0, 12) + "..."
                    : item.Nombre;

                labels.Add(nombreCorto);

                series.Add(new ColumnSeries
                {
                    Title = nombreCorto,
                    Values = new ChartValues<int> { item.Count }, // Asigna el valor Y
                    DataLabels = true, //etiquetas
                    LabelPoint = p => p.Y.ToString(), //define como mostrar las etiquetas
                    MaxColumnWidth = 50, //ancho
                    ColumnPadding = 5, //espacio entre barras
                    Fill = new System.Windows.Media.SolidColorBrush(colores[index % colores.Length]) //asigna el color 
                });

                index++; //incrementa el indice para el siguiente color 
            }

            chartVehiculos.Series = series; //asignacion de series al grafico 

            chartVehiculos.AxisX = new AxesCollection //eje x
            {
                new Axis
                {
                    Labels = labels, //asigna los nombres de vehiculos
                    Separator = new LiveCharts.Wpf.Separator { IsEnabled = false } // Desactiva las líneas separadoras del grid en el eje X
                }
            };

            chartVehiculos.AxisY = new AxesCollection //eje y 
            {
                 new Axis
                {
                    MinValue = 0, //siempre inicia en 0
                    MaxValue = top.Max(x => x.Count) + 2,
                    Separator = new LiveCharts.Wpf.Separator
                    { 
                        Step = 1 // Cada línea del grid representa 1 unidad (1 renta)
                    },
                    Foreground = System.Windows.Media.Brushes.Gray 
                }
            };

            chartVehiculos.DisableAnimations = true; //desactiva animaciones
        }

        private void RentasGraf()
        {
            DateTime desde = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(-11);

            var rentaMes = _context.Rentas
                .Where(r => r.FechaHoraInicio >= desde)
                .GroupBy(r => new { r.FechaHoraInicio.Year, r.FechaHoraInicio.Month })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Count = g.Count()
                })
                .ToList()
                // ordenar por fecha (year,month)
                .OrderBy(x => new DateTime(x.Year, x.Month, 1))
                .ToList();


            var labels = new List<string>();// Lista para etiquetas del eje X 
            var values = new ChartValues<int>(); // Valores para el eje Y

            for (int i = 0; i < 12; i++) //itera los 12 meses
            {
                var dt = desde.AddMonths(i);
                var found = rentaMes.FirstOrDefault(x => x.Year == dt.Year && x.Month == dt.Month);
                labels.Add(CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(dt.Month) + " " + dt.Year); //etiqueta x mesese abreviados
                values.Add(found != null ? found.Count : 0); // Si hay datos usa el count, si no usa 0 
            }

            chartRentasMes.Series = new SeriesCollection //inicia las series al grfico
            {
                new ColumnSeries //grafico de barras
                {
                    Title = "Rentas",
                    Values = values,
                    DataLabels = true,
                    LabelPoint = point => point.Y.ToString()
                }
            };

            chartRentasMes.AxisX = new AxesCollection
            {
                new Axis
                {
                    Labels = labels.ToArray(),
                    Separator = new LiveCharts.Wpf.Separator { Step = 1, IsEnabled = false } //wlimina las lineas verticales del grid
                }
            };

            chartRentasMes.AxisY = new AxesCollection
            {
                new Axis
                {
                    Title = "Cantidad",
                    LabelFormatter = val => val.ToString("N0")
                }
            };
        }
        //seguros 
        private void segurosGraf()
        {
            try
            {
                var segurosPorProveedor = (from r in _context.Rentas
                                           where r.IdSeguro != null
                                           join s in _context.Seguros on r.IdSeguro equals s.IdSeguro
                                           join p in _context.Proveedores on s.IdProveedor equals p.IdProveedor into pj
                                           from prov in pj.DefaultIfEmpty() //si no hay proveedor el prov sera null
                                           select new //muestra el resultado 
                                           {
                                               ProviderName = prov != null ? prov.NombreEmpresa : "Sin proveedor"
                                           })
                                           .GroupBy(x => x.ProviderName) //agrupa por nombre de proveedor
                                           .Select(g => new //almacena cada grupo
                                           {
                                               Provider = g.Key,
                                               Count = g.Count() //cuenta la cantidad de rentas relacionada con ese seguro
                                           })
                                           .OrderByDescending(x => x.Count)
                                           .ToList();

                // Verificar si hay datos, si la lista esta vacia
                if (!segurosPorProveedor.Any())
                {
                    // Mostrar mensaje cuando no hay datos
                    chartSeguros.Series = new SeriesCollection
                    {
                        new PieSeries //de pastel
                        {
                            Title = "Sin datos",
                            Values = new ChartValues<int> { 100 },
                            DataLabels = true,
                            LabelPoint = point => "Sin datos disponibles",
                            Fill = System.Windows.Media.Brushes.LightGray
                        }
                    };
                    return;
                }

                // Crear la colección de series para el gráfico de pastel
                var series = new SeriesCollection();

                foreach (var item in segurosPorProveedor)
                {
                    series.Add(new PieSeries
                    {
                        Title = item.Provider,
                        Values = new ChartValues<int> { item.Count },
                        DataLabels = true, //muestra las etiquetas en las porciones
                        LabelPoint = chartPoint => $"{chartPoint.Y} ({chartPoint.Participation:P0})",
                        FontSize = 12,
                        FontWeight = FontWeights.Bold
                    });
                }

                chartSeguros.Series = series;

                // Configuración adicional del gráfico
                chartSeguros.LegendLocation = LegendLocation.Right; //los nombres de los seguros a la derecha

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar gráfico de seguros: {ex.Message}",
                                        "Error",
                                        MessageBoxButton.OK,
                                        MessageBoxImage.Error);

                // Mostrar gráfico en case de error
                chartSeguros.Series = new SeriesCollection
                    {

                    new PieSeries 
                    {
                        Title = "Error",
                        Values = new ChartValues<int> { 100 },
                        DataLabels = true,
                        LabelPoint = point => "Error al cargar",
                        Fill = System.Windows.Media.Brushes.Red
                    }
                };


            }
        }

        private void btnActualizar_Click(object sender, RoutedEventArgs e) 
        {
            CargarDashboard();
        }
    }



}
