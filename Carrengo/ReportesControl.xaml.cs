using Carrengo.Clases;
using Carrengo.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.EntityFrameworkCore;
using Microsoft.Web.WebView2.Core;
using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace Carrengo
{
    public partial class ReportesControl : UserControl
    {
        private readonly string rutaReportes;

        public ReportesControl()
        {
            InitializeComponent();

            rutaReportes = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "CarrengoReportes"
            );

            if (!Directory.Exists(rutaReportes))
                Directory.CreateDirectory(rutaReportes);
        }

        private void btRegresar_Click(object sender, RoutedEventArgs e)
        {
            ServicioNavegacion.Instance.Regresar();
        }

        
        private void cmbTipoReporte_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbTipoReporte.SelectedItem == null)
                return;

            string tipo = (cmbTipoReporte.SelectedItem as ComboBoxItem).Content.ToString();

            // Solo "Rentas" e "Ingresos" usan fechas
            bool usaFechas = (tipo == "Rentas" || tipo == "Ingresos");

            dpInicio.IsEnabled = usaFechas;
            dpFin.IsEnabled = usaFechas;

            // Si el reporte no usa fechas, se limpian los DatePickers
            if (!usaFechas)
            {
                dpInicio.SelectedDate = null;
                dpFin.SelectedDate = null;
            }
        }
        private void btnGenerarReporte_Click(object sender, RoutedEventArgs e)
        {
            string? tipoReporte = (cmbTipoReporte.SelectedItem as ComboBoxItem)?.Content.ToString();
            if (tipoReporte==null)
            {
                new MessageBoxCustom("Debe seleccionar un tipo de reporte antes de generar el reporte.", MessageType.Error, MessageButtons.Ok).ShowDialog();
                return;
            }

            //Validacion de las fechas solo para rentas e ingresos
            if ((tipoReporte == "Rentas" || tipoReporte == "Ingresos"))
            {
                if (dpInicio.SelectedDate != null && dpFin.SelectedDate != null)
                {
                    if (dpInicio.SelectedDate > dpFin.SelectedDate)
                    {
                        MessageBox.Show(
                            "El rango de fechas es inválido:\nLa fecha inicial no puede ser mayor que la fecha final.",
                            "Rango inválido",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error
                        );
                        return;
                    }
                }
            }

            if (cmbTipoReporte.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un tipo de reporte.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            tipoReporte = (cmbTipoReporte.SelectedItem as ComboBoxItem).Content.ToString();

            string rutaPDF = Path.Combine(rutaReportes, $"{tipoReporte}_Reporte_{DateTime.Now:yyyyMMdd_HHmm}.pdf");

            try
            {
                GenerarPDF(tipoReporte, rutaPDF);

                MessageBox.Show($"Reporte generado:\n{rutaPDF}", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

                MostrarPDF(rutaPDF);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar el reporte:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }


        //Generador de reportes
        private void GenerarPDF(string tipo, string rutaPDF)
        {
            using (var context = new CarrengoContext())
            {

                Document doc = new Document(PageSize.A4, 30, 30, 30, 30);
                PdfWriter.GetInstance(doc, new FileStream(rutaPDF, FileMode.Create));
                doc.Open();

                
                var titulo = new Paragraph($"REPORTE DE {tipo.ToUpper()}\n\n",
                    FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18));
                titulo.Alignment = Element.ALIGN_CENTER;
                doc.Add(titulo);

                
                DateTime? fechaInicio = dpInicio.SelectedDate;
                DateTime? fechaFin = dpFin.SelectedDate;

                // Si hay fecha fin, se suman 23:59 para incluir todo el día
                if (fechaFin != null)
                    fechaFin = fechaFin.Value.AddHours(23).AddMinutes(59);

                //Generación de reporte segun tipo seleccionado
                switch (tipo)
                {
                    case "Rentas":
                        var rentasQuery = context.Rentas
                            .Include(r => r.IdClienteNavigation)
                            .Include(r => r.PlacaNavigation)
                            .AsQueryable();

                        // ---- FILTRO POR FECHAS ----
                        if (fechaInicio != null)
                            rentasQuery = rentasQuery.Where(r => r.FechaHoraInicio >= fechaInicio);

                        if (fechaFin != null)
                            rentasQuery = rentasQuery.Where(r => r.FechaHoraInicio <= fechaFin);

                        var rentas = rentasQuery.ToList();

                        PdfPTable tablaRentas = new PdfPTable(6);
                        tablaRentas.AddCell("ID");
                        tablaRentas.AddCell("Cliente");
                        tablaRentas.AddCell("Vehículo");
                        tablaRentas.AddCell("Fecha Inicio");
                        tablaRentas.AddCell("Fecha Fin");
                        tablaRentas.AddCell("Estado");

                        foreach (var r in rentas)
                        {
                            tablaRentas.AddCell(r.IdRenta.ToString());
                            tablaRentas.AddCell($"{r.IdClienteNavigation?.Nombre}");
                            tablaRentas.AddCell(r.PlacaNavigation?.Placa ?? "N/A");
                            tablaRentas.AddCell(r.FechaHoraInicio.ToString());
                            tablaRentas.AddCell(r.FechaHoraFin.ToString());
                            tablaRentas.AddCell(r.Estado.ToString());
                        }

                        doc.Add(tablaRentas);
                        break;

                    case "Vehículos":
                        var vehiculos = context.Vehiculos.ToList();

                        PdfPTable tablaVeh = new PdfPTable(6);
                        tablaVeh.AddCell("Placa");
                        tablaVeh.AddCell("Marca");
                        tablaVeh.AddCell("Modelo");
                        tablaVeh.AddCell("Año");
                        tablaVeh.AddCell("Color");
                        tablaVeh.AddCell("Estado");

                        foreach (var v in vehiculos)
                        {
                            tablaVeh.AddCell(v.Placa);
                            tablaVeh.AddCell(v.Marca);
                            tablaVeh.AddCell(v.Modelo);
                            tablaVeh.AddCell(v.Anio?.ToString() ?? "-");
                            tablaVeh.AddCell(v.Color);
                            tablaVeh.AddCell(v.Estado ?? "-");
                        }

                        doc.Add(tablaVeh);
                        break;

                    case "Ingresos":
                        var ingresosQuery = context.Rentas.AsQueryable();

                        // Filtro de fechas
                        if (fechaInicio != null)
                            ingresosQuery = ingresosQuery.Where(i => i.FechaHoraInicio >= fechaInicio);

                        if (fechaFin != null)
                            ingresosQuery = ingresosQuery.Where(i => i.FechaHoraInicio <= fechaFin);

                        var ingresos = ingresosQuery.ToList();

                        PdfPTable tablaIng = new PdfPTable(3);
                        tablaIng.AddCell("ID Renta");
                        tablaIng.AddCell("Fecha de Ingreso");
                        tablaIng.AddCell("Total Estimado");

                        foreach (var i in ingresos)
                        {
                            tablaIng.AddCell(i.IdRenta.ToString());
                            tablaIng.AddCell(i.FechaHoraInicio.ToString());
                            tablaIng.AddCell("$" + i.Total.ToString());
                        }

                        doc.Add(tablaIng);
                        break;

                    case "Listado de clientes":
                        var clientes = context.Clientes.ToList();

                        PdfPTable tablaCli = new PdfPTable(7);
                        tablaCli.AddCell("ID");
                        tablaCli.AddCell("Nombre");
                        tablaCli.AddCell("Sexo");
                        tablaCli.AddCell("DUI");
                        tablaCli.AddCell("Pasaporte");
                        tablaCli.AddCell("Teléfono");
                        tablaCli.AddCell("Correo");

                        foreach (var c in clientes)
                        {
                            tablaCli.AddCell(c.IdCliente.ToString());
                            tablaCli.AddCell(c.Nombre);
                            tablaCli.AddCell(c.Sexo);
                            tablaCli.AddCell(c.Dui ?? "-");
                            tablaCli.AddCell(c.Pasaporte ?? "-");
                            tablaCli.AddCell(c.Telefono ?? "-");
                            tablaCli.AddCell(c.Email ?? "-");
                        }

                        doc.Add(tablaCli);
                        break;
                }

                doc.Add(new Paragraph($"\nReporte generado: {DateTime.Now}",
                    FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 10)));

                doc.Close();
            }
        }
        private async void MostrarPDF(string ruta)
        {
            if (visorPDF.CoreWebView2 == null)
            {
                await visorPDF.EnsureCoreWebView2Async(); //para que no se congele durante la inicializacion 
            }

            string uri = new Uri(ruta).AbsoluteUri; //para que funcione en el WebView2

            visorPDF.CoreWebView2.Navigate(uri);
        }
    }
}