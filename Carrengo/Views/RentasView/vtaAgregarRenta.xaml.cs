using Carrengo.Models;
using Carrengo.Views.RentasView.agregarRentaConsultores;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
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
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace Carrengo.Views.RentasView
{
    /// <summary>
    /// Lógica de interacción para vtaAgregarRenta.xaml
    /// </summary>
    public partial class vtaAgregarRenta : Window
    {
        public vtaAgregarRenta(Cliente c)
        {
            InitializeComponent();
            cliente = c;
            txtCliente.Text = cliente.Nombre;

            // Configurar eventos para calcular automáticamente
            dpInicio.SelectedDateChanged += CalcularTotal;
            dpFin.SelectedDateChanged += CalcularTotal;
            tmInicio.SelectedTimeChanged += CalcularTotal;
            tmFin.SelectedTimeChanged += CalcularTotal;



        }


        public vtaAgregarRenta(int idRenta)
        {
            InitializeComponent();
            idRentaActualizar = idRenta;
            ConfigurarEventos();
            CargarDatosRenta(idRenta);

            // Cambiar interfaz para modo actualizar
            btnGuardar.Visibility = Visibility.Collapsed;
            btnActualizar.Visibility = Visibility.Visible;
        }
        private int? idRentaActualizar = null;

        private void ConfigurarEventos()
        {
            dpInicio.SelectedDateChanged += CalcularTotal;
            dpFin.SelectedDateChanged += CalcularTotal;
            tmInicio.SelectedTimeChanged += CalcularTotal;
            tmFin.SelectedTimeChanged += CalcularTotal;
        }

        #region actualizar

        private void CargarDatosRenta(int idRenta)
        {
            try
            {
                using (var context = new CarrengoContext())
                {
                    //  Cargar la renta SIN rastreo
                    var renta = context.Rentas
                        .AsNoTracking() //no debe ser una referencia directa a la base de datos
                        .FirstOrDefault(r => r.IdRenta == idRenta);

                    if (renta == null)
                    {
                        MessageBox.Show("No se encontró la renta.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        Close();
                        return;
                    }

                    //  Cargar cliente sin tracking
                    cliente = context.Clientes
                        .AsNoTracking()
                        .FirstOrDefault(c => c.IdCliente == renta.IdCliente);
                    if (cliente != null)
                    {
                        txtCliente.Text = cliente.Nombre;
                    }

                    // 🔹 Cargar vehículo sin tracking
                    vehiculoSeleccionado = context.Vehiculos
                        .AsNoTracking()
                        .FirstOrDefault(v => v.Placa == renta.Placa);
                    if (vehiculoSeleccionado != null)
                    {
                        txtVehiculo.Text = $"{vehiculoSeleccionado.Marca} {vehiculoSeleccionado.Modelo} - {vehiculoSeleccionado.Placa}";
                    }

                    // 🔹 Cargar seguro sin tracking (si existe)
                    if (renta.IdSeguro.HasValue)
                    {
                        seguroSeleccionado = context.Seguros
                            .AsNoTracking()
                            .FirstOrDefault(s => s.IdSeguro == renta.IdSeguro.Value);

                        if (seguroSeleccionado != null)
                        {
                            txtSeguro.Text = $"{seguroSeleccionado.Tipo} - ${seguroSeleccionado.Costo:N2}"; //n2 tipo de formateo de string
                            txtCostoSeguro.Text = seguroSeleccionado.Costo.ToString("C2");
                        }
                    }
                    else
                    {
                        txtSeguro.Text = "Sin seguro";
                        txtCostoSeguro.Text = "$0.00";
                    }

                    // 🔹 Determinar tipo de renta
                    if (renta.PrecioPorDia > 0)
                    {
                        tipoRenta = "Dia";
                        cmbTipoRenta.SelectedIndex = 0;
                    }
                    else if (renta.PrecioPorHora.HasValue && renta.PrecioPorHora.Value > 0)
                    {
                        tipoRenta = "Hora";
                        cmbTipoRenta.SelectedIndex = 1;
                    }

                    // 🔹 Cargar fechas y horas
                    dpInicio.SelectedDate = renta.FechaHoraInicio.Date;
                    tmInicio.SelectedTime = renta.FechaHoraInicio;

                    dpFin.SelectedDate = renta.FechaHoraFin.Date;
                    tmFin.SelectedTime = renta.FechaHoraFin;

                    //  Cargar estado en el combo
                    switch (renta.Estado)
                    {
                        case "Reservado":
                            cmbEstado.SelectedIndex = 0;
                            break;
                        case "Activo":
                            cmbEstado.SelectedIndex = 1;
                            break;
                        case "Despachado":
                            cmbEstado.SelectedIndex = 2;
                            break;
                    }

                    //  Cargar observaciones
                    txtObservaciones.Text = renta.ObservacionesPrevias;

                    //  Actualizar precio y total
                    ActualizarPrecio();
                    CalcularTotal(null, null);


                    // -----------------------------------------------------------
                    // 🔹 Cargar datos del pago (si existen)
                    // -----------------------------------------------------------
                    var pago = context.Pagos
                        .AsNoTracking()
                        .FirstOrDefault(p => p.IdRenta == idRenta);

                    if (pago != null)
                    {
                        // Forma de pago
                        foreach (ComboBoxItem item in cmbFormaPago.Items)
                        {
                            if (item.Content.ToString() == pago.FormaPago)
                            {
                                cmbFormaPago.SelectedItem = item;
                                break;
                            }
                        }

                        // Tipo de pago (efectivo, tarjeta, etc.)
                        foreach (ComboBoxItem item in cmbTipoPagoDetalle.Items)
                        {
                            if (item.Content.ToString() == pago.TipoPago)
                            {
                                cmbTipoPagoDetalle.SelectedItem = item;
                                break;
                            }
                        }

                        // Impuestos
                        txtImpuestos.Text = pago.Impuestos > 0
                        ? ((decimal)(pago.Impuestos / renta.Total) * 100).ToString("0.##")
                        : "0";

                        // Descuento
                        txtDescuento.Text = pago.Descuento?.ToString("0.##");

                        // Promoción
                        txtPromocion.Text = pago.Promocion ?? "";

                        // Total pagar (calculado)
                        decimal? totalFinal = renta.Total + pago.Impuestos - pago.Descuento;
                        txtTotalPagar.Text = totalFinal?.ToString("C2");

                        // Si fue pago en efectivo y hay cambio, podrías calcularlo
                        if (pago.FormaPago == "Efectivo")
                        {
                            pnlEfectivo.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            pnlEfectivo.Visibility = Visibility.Collapsed;
                        }
                    }
                    else
                    {
                        // Si no hay pago, limpiar los campos
                        cmbFormaPago.SelectedIndex = -1;
                        cmbTipoPagoDetalle.SelectedIndex = -1;
                        txtImpuestos.Text = "0";
                        txtDescuento.Text = "0";
                        txtPromocion.Clear();
                        txtTotalPagar.Clear();
                        pnlEfectivo.Visibility = Visibility.Collapsed;
                    }



                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar la renta: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }


        private void btnActualizar_Click(object sender, RoutedEventArgs e)
        {
            // Validaciones
            if (vehiculoSeleccionado == null)
            {
                SystemSounds.Hand.Play();
                MessageBox.Show("Debe seleccionar un vehículo.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (dpInicio.SelectedDate == null || dpFin.SelectedDate == null)
            {
                SystemSounds.Hand.Play();
                MessageBox.Show("Debe seleccionar las fechas de inicio y fin.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (tmInicio.SelectedTime == null || tmFin.SelectedTime == null)
            {
                SystemSounds.Hand.Play();
                MessageBox.Show("Debe seleccionar las horas de inicio y fin.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbEstado.SelectedIndex == -1)
            {
                SystemSounds.Hand.Play();
                MessageBox.Show("Debe seleccionar un estado.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Confirmar actualización
            var confirmacion = MessageBox.Show(
                "¿Está seguro que desea actualizar esta renta?",
                "Confirmar Actualización",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirmacion != MessageBoxResult.Yes)
                return;

            try
            {
                using (var context = new CarrengoContext())
                {
                    // Buscar la renta existente
                    var renta = context.Rentas.Find(idRentaActualizar);

                    if (renta == null)
                    {
                        SystemSounds.Hand.Play();
                        MessageBox.Show("No se encontró la renta a actualizar.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    // Crear fecha-hora completa
                    DateTime fechaInicio = dpInicio.SelectedDate.Value.Add(tmInicio.SelectedTime.Value.TimeOfDay);
                    DateTime fechaFin = dpFin.SelectedDate.Value.Add(tmFin.SelectedTime.Value.TimeOfDay);

                    // Calcular valores
                    int duracion = tipoRenta == "Dia"
                        ? Math.Max((fechaFin - fechaInicio).Days, 1)
                        : Math.Max((int)(fechaFin - fechaInicio).TotalHours, 1);

                    decimal precioPorUnidad = tipoRenta == "Dia"
                        ? vehiculoSeleccionado.PrecioPorDia
                        : (vehiculoSeleccionado.PrecioPorHora ?? 0);

                    decimal subtotal = precioPorUnidad * duracion;
                    decimal costoSeguro = seguroSeleccionado?.Costo ?? 0;
                    decimal total = subtotal + costoSeguro;

                    // Actualizar datos de la renta
                    string estadoAnterior = renta.Estado;
                    string placaAnterior = renta.Placa;

                    renta.IdCliente = cliente.IdCliente;
                    renta.Placa = vehiculoSeleccionado.Placa;
                    renta.IdSeguro = seguroSeleccionado?.IdSeguro;
                    renta.FechaHoraInicio = fechaInicio;
                    renta.FechaHoraFin = fechaFin;
                    renta.PrecioPorDia = tipoRenta == "Dia" ? precioPorUnidad : 0;
                    renta.PrecioPorHora = tipoRenta == "Hora" ? precioPorUnidad : null;
                    renta.Subtotal = subtotal;
                    renta.CostoSeguro = costoSeguro;
                    renta.Total = total;
                    renta.ObservacionesPrevias = txtObservaciones.Text;
                    renta.Estado = ((ComboBoxItem)cmbEstado.SelectedItem).Content.ToString();

                    context.Rentas.Update(renta);

                    // Actualizar estado del vehículo anterior (si cambió)
                    if (placaAnterior != vehiculoSeleccionado.Placa)
                    {
                        var vehiculoAnterior = context.Vehiculos.Find(placaAnterior);
                        if (vehiculoAnterior != null)
                        {
                            vehiculoAnterior.Estado = "Disponible";
                            context.Vehiculos.Update(vehiculoAnterior);
                        }
                    }

                    // Actualizar estado del vehículo nuevo
                    vehiculoSeleccionado.Estado = renta.Estado == "Reservado" ? "Reservado" :
                                                  renta.Estado == "Activo" ? "Rentado" :
                                                  "Disponible";
                    context.Vehiculos.Update(vehiculoSeleccionado);

                    context.SaveChanges();

                    SystemSounds.Asterisk.Play();
                    MessageBox.Show("Renta actualizada exitosamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
            }
            catch (DbUpdateException dbEx)
            {
                SystemSounds.Hand.Play();
                MessageBox.Show($"Error al actualizar en la base de datos: {dbEx.InnerException?.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                SystemSounds.Hand.Play();
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }




        #endregion


        private string tipoRenta = "";
        //en estos objetos se van a guardar los objetos seleccionados 
        Cliente cliente = new Cliente();
        Seguro seguroSeleccionado = new Seguro();

        Vehiculo vehiculoSeleccionado = new Vehiculo();
        private void cmbTipoRenta_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBoxItem item = (ComboBoxItem)cmbTipoRenta.SelectedItem;
            tipoRenta = item.Tag.ToString(); //tag es la etiqueta del items

            // actualizar etiqueta de precio

            if (tipoRenta == "Dia")
            {
                txtbPrecio.Text = "Precio por Día:";
            }
            else
            {
                txtbPrecio.Text = "Precio por Hora:";
            }

            // actualizar precio si hay vehículo seleccionado
            if (vehiculoSeleccionado != null)
            {
                ActualizarPrecio();
            }

            CalcularTotal(null, null);
        }





        private void btnVerSeguros_Click(object sender, RoutedEventArgs e)
        {
            var ventana = new vtaBuscarSeguros();
            ventana.Owner = this;

            if (ventana.ShowDialog() == true)
            {
                seguroSeleccionado = ventana.seguroSeleccionado;
                txtSeguro.Text = $"{seguroSeleccionado.Tipo} - ${seguroSeleccionado.Costo:N2}";
                txtCostoSeguro.Text = seguroSeleccionado.Costo.ToString("C2");
                CalcularTotal(null, null);
            }
        }


        private void btnVerVehiculos_Click(object sender, RoutedEventArgs e)
        {
            var v = new vtaBuscarVehiculo();
            Window owner = Window.GetWindow(this);
            v.Owner = owner;
            if (v.ShowDialog() == true)
            {
                vehiculoSeleccionado = v.vehiculoSeleccionado;
                txtVehiculo.Text = $"{vehiculoSeleccionado.Marca} {vehiculoSeleccionado.Modelo} - {vehiculoSeleccionado.Placa}";
                ActualizarPrecio();
                CalcularTotal(null, null);
            }
        }

        private void ActualizarPrecio()
        {

            if (vehiculoSeleccionado == null)
                return;

            decimal precio = 0;


            if (tipoRenta == "Dia")
            {
                precio = vehiculoSeleccionado.PrecioPorDia;
            }

            else if (tipoRenta == "Hora")
            {
                // Si el vehiculo tiene precio por hora, usalo; si no, usa 0
                precio = vehiculoSeleccionado.PrecioPorHora.HasValue
                    ? vehiculoSeleccionado.PrecioPorHora.Value
                    : 0;
            }


            txtPrecio.Text = precio.ToString("C2");
        }

        private void CalcularTotal(object sender, EventArgs e)
        {
            if (vehiculoSeleccionado == null || dpInicio.SelectedDate == null || dpFin.SelectedDate == null)
                return;

            try
            {
                DateTime inicio = dpInicio.SelectedDate.Value;
                DateTime fin = dpFin.SelectedDate.Value;

                // Extraer solo la hora como TimeSpan
                if (tmInicio.SelectedTime != null)
                {
                    TimeSpan horaInicio = tmInicio.SelectedTime.Value.TimeOfDay; //  Agreg .TimeOfDay
                    inicio = inicio.Add(horaInicio);
                }

                if (tmFin.SelectedTime != null)
                {
                    TimeSpan horaFin = tmFin.SelectedTime.Value.TimeOfDay; // Agrega .TimeOfDay 
                    fin = fin.Add(horaFin);
                }

                // Validar fechas
                if (fin <= inicio && cmbTipoRenta.SelectedIndex == 0)
                {
                    MessageBox.Show("La fecha de fin debe ser posterior a la fecha de inicio.",
                        "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (fin < inicio && cmbTipoRenta.SelectedIndex != 0)
                {
                    MessageBox.Show("La fecha de fin debe ser posterior a la fecha de inicio.",
                        "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                decimal subtotal = 0;
                int duracion = 0;

                if (tipoRenta == "Dia")
                {
                    duracion = (fin - inicio).Days; //conteo de dias 
                    if (duracion == 0) duracion = 1;
                    subtotal = vehiculoSeleccionado.PrecioPorDia * duracion;
                    txtDuracion.Text = $"{duracion} día(s)";
                }
                else // Por hora
                {
                    duracion = (int)(fin - inicio).TotalHours; //conteo de horas
                    if (duracion == 0) duracion = 1;
                    subtotal = (vehiculoSeleccionado.PrecioPorHora ?? 0) * duracion;
                    txtDuracion.Text = $"{duracion} hora(s)";
                }

                decimal costoSeguro = seguroSeleccionado?.Costo ?? 0; //asignacion arbitraria
                decimal total = subtotal + costoSeguro;

                txtSubtotal.Text = subtotal.ToString("C2");
                txtTotal.Text = total.ToString("C2");
            }
            catch (Exception ex)
            {
                // Error silencioso durante el cálculo
            }
        }

        #region Guardar
        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            // ... validaciones ...

            try
            {
                using (var context = new CarrengoContext())
                {
                    // 
                    DateTime fechaInicio = dpInicio.SelectedDate.Value;
                    DateTime fechaFin = dpFin.SelectedDate.Value;

                    if (tmInicio.SelectedTime != null)
                    {
                        fechaInicio = fechaInicio.Add(tmInicio.SelectedTime.Value.TimeOfDay); // TimeOfDay hora del dia
                    }

                    if (tmFin.SelectedTime != null)
                    {
                        fechaFin = fechaFin.Add(tmFin.SelectedTime.Value.TimeOfDay); // TimeOfDay hora del dia
                    }

                    // Calcular valores
                    int duracion = tipoRenta == "Dia"
                        ? Math.Max((fechaFin - fechaInicio).Days, 1)
                        : Math.Max((int)(fechaFin - fechaInicio).TotalHours, 1);

                    decimal precioPorUnidad = tipoRenta == "Dia"
                        ? vehiculoSeleccionado.PrecioPorDia
                        : (vehiculoSeleccionado.PrecioPorHora ?? 0);

                    decimal subtotal = precioPorUnidad * duracion;
                    decimal costoSeguro = seguroSeleccionado?.Costo ?? 0;
                    decimal total = subtotal + costoSeguro;

                    // Crear la renta
                    var renta = new Renta
                    {
                        IdCliente = cliente.IdCliente,
                        Placa = vehiculoSeleccionado.Placa,
                        IdEmpleadoRegistra = ObtenerIdEmpleadoActual(),
                        IdSeguro = seguroSeleccionado?.IdSeguro,
                        FechaReserva = DateTime.Now,
                        FechaHoraInicio = fechaInicio,
                        FechaHoraFin = fechaFin,
                        NumeroContrato = GenerarNumeroContrato(),
                        PrecioPorDia = tipoRenta == "Dia" ? precioPorUnidad : 0,
                        PrecioPorHora = tipoRenta == "Hora" ? precioPorUnidad : null,
                        Subtotal = subtotal,
                        CostoSeguro = costoSeguro,
                        Total = total,
                        ObservacionesPrevias = txtObservaciones.Text,
                        Estado = !string.IsNullOrEmpty(cmbEstado?.Text) ? cmbEstado.Text : throw new Exception("Debe seleccionar un estado.")
                    }
                ;

                    context.Rentas.Add(renta);
                    SystemSounds.Hand.Play();
                    context.SaveChanges();
                    // Obtener el ID generado 
                    int idRentaGenerada = renta.IdRenta;

                    // Guardar el pago
                    GuardarPago(idRentaGenerada, renta.Total);

                    GenerarFacturaCarrengo(
                        cliente.Nombre,
                        vehiculoSeleccionado.Modelo + " " + vehiculoSeleccionado.Placa,
                        fechaInicio,
                        fechaFin,
                        duracion, tipoRenta,
                        precioPorUnidad,
                        seguroSeleccionado.Tipo,
                        seguroSeleccionado?.Costo ?? 0,
                        total,
                        ((Convert.ToDecimal(txtImpuestos.Text) / 100 )* total), // IVA si no lo usas 
                        Convert.ToDecimal(txtDescuento.Text),
                        txtPromocion.Text,
                        total
                    );


                    // Cambiar estado del vehículo

                    vehiculoSeleccionado.Estado = "Rentado";
                    context.Vehiculos.Update(vehiculoSeleccionado);
                    context.SaveChanges();

                    SystemSounds.Asterisk.Play();
                    MessageBox.Show("Renta guardada exitosamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
            }
            catch (DbUpdateException dbEx)
            {
                SystemSounds.Hand.Play();
                MessageBox.Show($"Error al guardar en la base de datos: {dbEx.InnerException?.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                SystemSounds.Hand.Play();
                MessageBox.Show($"Error ninguno de los campos debe estar vacios ", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }






        #endregion

        private string GenerarNumeroContrato()
        {
            // Formato: RENT-YYYYMMDD-XXXXX
            return $"RENT-{DateTime.Now:yyyyMMdd}-{new Random().Next(10000, 99999)}";
        }
        private int ObtenerIdEmpleadoActual()
        {

            return MainWindow.idGlobal;
        }


        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            vehiculoSeleccionado = null;
            seguroSeleccionado = null;

            txtVehiculo.Clear();
            txtSeguro.Clear();
            txtPrecio.Clear();
            dpInicio.SelectedDate = null;
            dpFin.SelectedDate = null;
            tmInicio.SelectedTime = null;
            tmFin.SelectedTime = null;
            txtDuracion.Clear();
            txtSubtotal.Clear();
            txtCostoSeguro.Clear();
            txtTotal.Clear();
            txtObservaciones.Clear();
        }




        #region EVENTOS DE PAGO


        private void GuardarPago(int idRenta, decimal montoTotal)
        {
            try
            {
                using (var context = new CarrengoContext())
                {
                    // Validar forma de pago
                    string formaPago = ((ComboBoxItem)cmbFormaPago.SelectedItem).Content.ToString();

                    // Si es efectivo, validar monto recibido
                    if (formaPago == "Efectivo")
                    {
                        if (string.IsNullOrEmpty(txtMontoRecibido.Text))
                        {
                            MessageBox.Show("Debe ingresar el monto recibido.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        decimal montoRecibido = decimal.Parse(txtMontoRecibido.Text);
                        decimal totalPagar = decimal.Parse(txtTotalPagar.Text.Replace("$", "").Replace(",", ""));

                        if (montoRecibido < totalPagar)
                        {
                            MessageBox.Show($"El monto recibido es insuficiente.\nFaltan: {(totalPagar - montoRecibido):C2}",
                                "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                    }

                    // Calcular impuestos
                    decimal impuestosPorcentaje = string.IsNullOrEmpty(txtImpuestos.Text) ? 0 : decimal.Parse(txtImpuestos.Text);
                    decimal impuestos = montoTotal * (impuestosPorcentaje / 100);

                    // Obtener descuento
                    decimal descuento = string.IsNullOrEmpty(txtDescuento.Text) ? 0 : decimal.Parse(txtDescuento.Text);

                    // Crear el pago
                    var pago = new Pago
                    {
                        IdRenta = idRenta,
                        FechaPago = DateTime.Now,
                        FormaPago = formaPago,
                        TipoPago = ((ComboBoxItem)cmbTipoPagoDetalle.SelectedItem).Content.ToString(),
                        Monto = montoTotal,
                        Impuestos = impuestos,
                        Descuento = descuento,
                        Promocion = string.IsNullOrEmpty(txtPromocion.Text) ? null : txtPromocion.Text,
                        // Total se calcula automáticamente en la BD (columna calculada)
                        Estado = "Completado",
                        IdEmpleadoRegistra = MainWindow.idGlobal
                    };

                    context.Pagos.Add(pago);
                    context.SaveChanges();

                    MessageBox.Show($"Pago registrado exitosamente.\n\n" +
                                   $"Total: {montoTotal + impuestos - descuento:C2}\n" +
                                   (formaPago == "Efectivo" ? $"Cambio: {txtCambio.Text}" : ""),
                                   "Pago Completado", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el pago: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }




        private void cmbFormaPago_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbFormaPago == null || pnlEfectivo == null) return;

            ComboBoxItem item = (ComboBoxItem)cmbFormaPago.SelectedItem;
            string formaPago = item.Content.ToString();

            // Mostrar/Ocultar panel de efectivo
            if (formaPago == "Efectivo")
            {
                pnlEfectivo.Visibility = Visibility.Visible;
            }
            else
            {
                pnlEfectivo.Visibility = Visibility.Collapsed;
                txtMontoRecibido.Clear();
                txtCambio.Clear();
            }
        }

        private void txtImpuestos_TextChanged(object sender, TextChangedEventArgs e)
        {
            CalcularTotalPagar();
        }

        private void txtDescuento_TextChanged(object sender, TextChangedEventArgs e)
        {
            CalcularTotalPagar();
        }

        private void txtMontoRecibido_TextChanged(object sender, TextChangedEventArgs e)
        {
            CalcularCambio();
        }

        private void CalcularTotalPagar()
        {
            if (txtTotal == null || txtTotalPagar == null) return;

            try
            {
                // Obtener subtotal de la renta
                decimal subtotal = decimal.Parse(txtTotal.Text.Replace("$", "").Replace(",", ""));

                // Obtener impuestos (porcentaje)
                decimal impuestosPorcentaje = string.IsNullOrEmpty(txtImpuestos.Text) ? 0 : decimal.Parse(txtImpuestos.Text);
                decimal impuestos = subtotal * (impuestosPorcentaje / 100);

                // Obtener descuento
                decimal descuento = string.IsNullOrEmpty(txtDescuento.Text) ? 0 : decimal.Parse(txtDescuento.Text);

                // Calcular total final
                decimal totalFinal = subtotal + impuestos - descuento;

                txtTotalPagar.Text = totalFinal.ToString("C2");
            }
            catch
            {
                txtTotalPagar.Text = txtTotal.Text; // Si hay error, usar el total original
            }
        }

        private void CalcularCambio()
        {
            if (txtTotalPagar == null || txtMontoRecibido == null || txtCambio == null) return;

            try
            {
                decimal totalPagar = decimal.Parse(txtTotalPagar.Text.Replace("$", "").Replace(",", ""));
                decimal montoRecibido = string.IsNullOrEmpty(txtMontoRecibido.Text) ? 0 : decimal.Parse(txtMontoRecibido.Text);

                decimal cambio = montoRecibido - totalPagar;

                if (cambio >= 0)
                {
                    txtCambio.Text = cambio.ToString("C2");
                    txtCambio.Foreground = new SolidColorBrush(Colors.Green);
                }
                else
                {
                    txtCambio.Text = $"-{Math.Abs(cambio):C2}";
                    txtCambio.Foreground = new SolidColorBrush(Colors.Red);
                }
            }
            catch
            {
                txtCambio.Clear();
            }
        }

        private void SoloNumerosDecimal(object sender, TextCompositionEventArgs e)
        {
            TextBox txt = (TextBox)sender;

            // Permitir solo números y un punto decimal
            if (!char.IsDigit(e.Text, 0) && e.Text != ".")
            {
                e.Handled = true;
                return;
            }

            // Solo permitir un punto decimal
            if (e.Text == "." && txt.Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        #endregion




        private void GenerarFacturaCarrengo(string nombreCliente, string vehiculo, DateTime fechaInicio, DateTime fechaFin,
                                           int cantidadDias, string diaOhora, decimal precioDia, string tipoSeguro,
                                           decimal precioSeguroDia, decimal subtotal, decimal iva, decimal descuento, string promocion, decimal total)
        {
            try
            {
                string nombreArchivo = $"Factura_{nombreCliente}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
                string ruta = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), nombreArchivo); //combina dos folders

                using (FileStream stream = new FileStream(ruta, FileMode.Create))
                {
                    Document doc = new Document(PageSize.A4, 50, 50, 50, 50);
                    PdfWriter.GetInstance(doc, stream);
                    doc.Open();

                    ////Corregir ruta del logo @Nahomyyyyy
                    

                    //try
                    //{
                    //    Uri uri = new Uri("pack://application:,,,/scs/icons/carrengomagotipo.png", UriKind.Absolute);
                    //    var info = Application.GetResourceStream(uri);
                    //    if (info != null)
                    //    {
                    //        using (var rs = info.Stream)
                    //        {
                    //            var logo = iTextSharp.text.Image.GetInstance(rs);
                    //            logo.ScaleToFit(140, 80);
                    //            logo.Alignment = Element.ALIGN_LEFT;
                    //            doc.Add(logo);
                    //        }
                    //    }
                    //}
                    //catch (Exception ex)
                    //{
                    //    MessageBox.Show("Error al cargar logo (pack uri): " + ex.Message);
                    //}



                    // 🔹 Encabezado principal
                    iTextSharp.text.Paragraph titulo = new iTextSharp.text.Paragraph("FACTURA", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18));
                    titulo.Alignment = Element.ALIGN_RIGHT;
                    doc.Add(titulo);

                    doc.Add(new iTextSharp.text.Paragraph("\n"));

                    // 🔹 Datos del cliente
                    iTextSharp.text.Paragraph datos = new iTextSharp.text.Paragraph(
                        $"Nombre: {nombreCliente}\n" +
                        $"Fecha: {DateTime.Now:dd/MM/yyyy}\n" +
                        $"Vehículo: {vehiculo}\n" +
                        $"Renta desde: {fechaInicio:dd/MM/yyyy HH:mm} hasta {fechaFin:dd/MM/yyyy HH:mm}\n\n",
                        FontFactory.GetFont(FontFactory.HELVETICA, 12)
                    );
                    datos.Alignment = Element.ALIGN_LEFT;
                    doc.Add(datos);

                    // 🔹 Tabla de factura
                    PdfPTable tabla = new PdfPTable(3);
                    tabla.WidthPercentage = 100;
                    tabla.SetWidths(new float[] { 60, 20, 20 }); // proporciones

                    // Encabezado tabla
                    BaseColor gris = new BaseColor(230, 230, 230);
                    Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.BLACK);

                    string[] headers = { "Descripción", "Cantidad", "Precio unitario" };
                    foreach (var h in headers)
                    {
                        PdfPCell celda = new PdfPCell(new Phrase(h, headerFont));
                        celda.BackgroundColor = gris;
                        celda.HorizontalAlignment = Element.ALIGN_CENTER;
                        celda.Padding = 8;
                        tabla.AddCell(celda);
                    }

                    //Detalles de la renta
                    Font normal = FontFactory.GetFont(FontFactory.HELVETICA, 11);

                    PdfPCell desc = new PdfPCell(new Phrase(
                        $"Renta de Vehículo\nSalida: {fechaInicio:dd/MM/yyyy HH:mm}\nEntrega: {fechaFin:dd/MM/yyyy HH:mm}",
                        normal));
                    desc.Padding = 6;
                    tabla.AddCell(desc);

                    tabla.AddCell(new PdfPCell(new Phrase($"{cantidadDias} {diaOhora}(s) Unitario: $"+precioDia, normal)) { HorizontalAlignment = Element.ALIGN_CENTER, Padding = 6 });
                    tabla.AddCell(new PdfPCell(new Phrase($"${precioDia * cantidadDias:N2}", normal)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 6 });

                    // 🔹 Seguro
                    PdfPCell descSeguro = new PdfPCell(new Phrase($"Seguro ({tipoSeguro})", normal));
                    descSeguro.Padding = 6;
                    tabla.AddCell(descSeguro);
                    tabla.AddCell(new PdfPCell(new Phrase("", normal)) { HorizontalAlignment = Element.ALIGN_CENTER, Padding = 6 });
                    tabla.AddCell(new PdfPCell(new Phrase($"${precioSeguroDia:N2}", normal)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 6 });

                    // Línea separadora
                    PdfPCell separador = new PdfPCell(new Phrase(" "));
                    separador.Colspan = 3;
                    separador.BorderWidthTop = 0.5f;
                    separador.BorderWidthBottom = 0;
                    separador.FixedHeight = 10;
                    tabla.AddCell(separador);

                    // 🔹 Subtotales y totales
                    PdfPCell vacio = new PdfPCell(new Phrase("")) { Border = 0 };
                    Font bold = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11);

                    tabla.AddCell(vacio);
                    tabla.AddCell(new PdfPCell(new Phrase("Subtotal", bold)) { HorizontalAlignment = Element.ALIGN_RIGHT, Border = 0 });
                    tabla.AddCell(new PdfPCell(new Phrase($"${subtotal:N2}", normal)) { HorizontalAlignment = Element.ALIGN_RIGHT, Border = 0 });

                    tabla.AddCell(vacio);
                    tabla.AddCell(new PdfPCell(new Phrase("IVA", bold)) { HorizontalAlignment = Element.ALIGN_RIGHT, Border = 0 });
                    tabla.AddCell(new PdfPCell(new Phrase($"${iva:N2}", normal)) { HorizontalAlignment = Element.ALIGN_RIGHT, Border = 0 });

                    tabla.AddCell(vacio);
                    tabla.AddCell(new PdfPCell(new Phrase("Descuento", bold)) { HorizontalAlignment = Element.ALIGN_RIGHT, Border = 0 });
                    tabla.AddCell(new PdfPCell(new Phrase($"${descuento:N2}", normal)) { HorizontalAlignment = Element.ALIGN_RIGHT, Border = 0 });

                    tabla.AddCell(vacio);
                    tabla.AddCell(new PdfPCell(new Phrase("Promoción", bold)) { HorizontalAlignment = Element.ALIGN_RIGHT, Border = 0 });
                    tabla.AddCell(new PdfPCell(new Phrase(promocion, normal)) { HorizontalAlignment = Element.ALIGN_RIGHT, Border = 0 });

                    tabla.AddCell(vacio);
                    tabla.AddCell(new PdfPCell(new Phrase("TOTAL", bold)) { HorizontalAlignment = Element.ALIGN_RIGHT, Border = 0 });
                    tabla.AddCell(new PdfPCell(new Phrase($"${(total + iva) - descuento:N2}", bold)) { HorizontalAlignment = Element.ALIGN_RIGHT, Border = 0 });

                    doc.Add(tabla);

                    doc.Close();
                    stream.Close();
                }

                MessageBox.Show($"Factura generada correctamente en Documentos:\n{nombreArchivo}", "Factura", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar factura: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }










    }
}
