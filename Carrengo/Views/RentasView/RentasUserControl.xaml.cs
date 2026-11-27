using Carrengo.Clases;
using Carrengo.Models;
using Carrengo.RentasView;
using Carrengo.Views.RentasView;
using Carrengo.Views.SegurosView;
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

namespace Carrengo.RentasView
{
    /// <summary>
    /// Lógica de interacción para RentasUserControl.xaml
    /// </summary>
    public partial class RentasUserControl : UserControl
    {
        public RentasUserControl()
        {
            InitializeComponent();
            gridRentasData.ItemsSource = cargarGrid().DefaultView;
            cargarEstadisticas();
        }

        private void btRegresar_Click(object sender, RoutedEventArgs e)
        {
            ServicioNavegacion.Instance.Regresar();
        }

        private void buscando(object sender, TextChangedEventArgs e)//texto cambie
        {
            gridRentasData.ItemsSource = buscar(txtBuscar.Text).DefaultView; //para que el grid cambie cuando el contenido del txtxBuscar cambie
        }

        private void cmbFiltroEstado_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string estado = (cmbFiltroEstado.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Todos"; //si es nulo que devuelva por defecto todos

            if (estado == "Todos")
            {
                gridRentasData.ItemsSource = cargarGrid().DefaultView;
            }
            else
            {
                gridRentasData.ItemsSource = metodoFiltrado(estado).DefaultView; 
            }
        }

        private void btnNuevaRenta_Click(object sender, RoutedEventArgs e)
        {
            //Ventana para seleccionar si el cliente es existente o nuevo
            var seleccionCliente = new SeleccionarClienteWindow();
            seleccionCliente.Owner = Window.GetWindow(this);//le indica a la ventana emergente que sera la "hija", y espera un showDialog = true, que significa que si se obtuvo lo necesario de esa ventana
            

            if (seleccionCliente.ShowDialog() == true)
            {
                Cliente clienteSeleccionado = seleccionCliente.ClienteSeleccionado;

                if (clienteSeleccionado != null)
                {
                    // Abrir formulario de nueva renta con el cliente
                    var nuevaRenta = new vtaAgregarRenta(clienteSeleccionado);
                    nuevaRenta.Owner = Window.GetWindow(this);
                    SystemSounds.Asterisk.Play(); //sonidito zukulento  que no debe faltar xd
                    if (nuevaRenta.ShowDialog() == true)
                    {
                        // Recargar grid
                        gridRentasData.ItemsSource = cargarGrid().DefaultView;
                        cargarEstadisticas();
                    }

                }
            }
        }
        public void btnGestionSeguros_Click(object sender, RoutedEventArgs e)
        {

            using (var context = new CarrengoContext())
            {
                var emp = context.Empleados.Find(MainWindow.idGlobal);

                if (emp.SegurosGestion == false)
                {
                    SystemSounds.Hand.Play();
                    new MessageBoxCustom($"Usuario '{emp.Nombre}' no tiene privilegios suficientes para ejecutar esta accion.", MessageType.Error, MessageButtons.Ok).ShowDialog();
                    return;
                }
            }
            Window owner = Window.GetWindow(this);
            vtaSeguros s = new vtaSeguros();
            s.Owner = owner; //su dueño es este xd el "Owner"
            s.ShowDialog();

        }
        #region btns grids

        private void btnActivarRenta_Click(object sender, RoutedEventArgs e)
        {
            int idRenta = (int)((Button)sender).CommandParameter;

            SystemSounds.Exclamation.Play();

            // Confirmación al usuario
            if (new MessageBoxCustom($"¿Desea Activar el estado de la renta con ID: {idRenta}? ALERTA: este proceso es irreversible",
                MessageType.Confirmation, MessageButtons.YesNo).ShowDialog() == true)
            {

                try
                {
                    using (var con = new CarrengoContext())
                    {
                        // Buscar la renta en la base de datos
                        var renta = con.Rentas.FirstOrDefault(r => r.IdRenta == idRenta);

                        if (renta != null)
                        {
                            renta.Estado = "Activo";
                            con.Rentas.Update(renta);
                            con.SaveChanges();


                            SystemSounds.Asterisk.Play();
                            gridRentasData.ItemsSource = cargarGrid().DefaultView;
                            cargarEstadisticas();
                            new MessageBoxCustom("Estado Actualizado a Activo", MessageType.Info, MessageButtons.Ok);



                        }
                        else
                        {
                            SystemSounds.Hand.Play();
                            new MessageBoxCustom("Error: No se encontró la renta en la base de datos.",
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

        private void btnFinalizarRenta_Click(object sender, RoutedEventArgs e)
        {
            int idRenta = (int)((Button)sender).CommandParameter;

            SystemSounds.Exclamation.Play();

            // Confirmación al usuario
            if (new MessageBoxCustom($"¿Desea Finalizar el estado activo de la renta con ID: {idRenta}? ALERTA: este proceso es irreversible",
                MessageType.Confirmation, MessageButtons.YesNo).ShowDialog() == true)
            {
                using (var c = new CarrengoContext())
                {
                    var insp = c.Inspecciones.FirstOrDefault(x=> x.IdRenta == idRenta);
                    if (insp is null)
                    {
                        SystemSounds.Hand.Play();
                        new MessageBoxCustom($"Error: La renta seleccionada {idRenta} , no posee el minimo de 1 inspeccion para ser finalizada, se aconseja crear una inspeccion para despachar la renta", MessageType.Error, MessageButtons.Ok).ShowDialog();
                        return;
                    }
                }

                try
                {
                    using (var con = new CarrengoContext())
                    {
                        // Buscar la renta en la base de datos
                        var renta = con.Rentas.FirstOrDefault(r => r.IdRenta == idRenta);

                        if (renta != null)
                        {
                            renta.Estado = "Despachado";
                            con.Rentas.Update(renta);
                            con.SaveChanges();


                            SystemSounds.Asterisk.Play();
                            gridRentasData.ItemsSource = cargarGrid().DefaultView;
                            cargarEstadisticas();
                            new MessageBoxCustom("Estado Actualizado a Despachado", MessageType.Info, MessageButtons.Ok);

                            var v = con.Vehiculos.FirstOrDefault(x => x.Placa == renta.Placa); //el vehiculovuelve a estar disponible por que la renta ya fue despoachada
                            {
                                v.Estado = "Disponible";
                                con.Vehiculos.Update(v);
                                con.SaveChanges();
                            }

                        }
                        else
                        {
                            SystemSounds.Hand.Play();
                            new MessageBoxCustom("Error: No se encontró la renta en la base de datos.",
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
        private void btnVerDetalles_Click(object sender, RoutedEventArgs e)
        {
            int idRenta = (int)((Button)sender).CommandParameter;

            SystemSounds.Exclamation.Play();

            // Confirmación al usuario
            if (new MessageBoxCustom($"¿Desea consultar la renta con ID: {idRenta}?",
                MessageType.Confirmation, MessageButtons.YesNo).ShowDialog() == true)
            {
                try
                {
                    using (var con = new CarrengoContext())
                    {
                        // Buscar la renta en la base de datos
                        var renta = con.Rentas.FirstOrDefault(r => r.IdRenta == idRenta);

                        if (renta != null)
                        {
                            // Crear ventana en modo "editar"
                            var ventanaEditar = new vtaAgregarRenta(idRenta);
                            ventanaEditar.Title = "Detalles Renta";
                            ventanaEditar.lblPRINCIPAL.Text = "Detalles Renta";
                            ventanaEditar.btnGuardar.Visibility = Visibility.Collapsed;
                            ventanaEditar.btnActualizar.Visibility = Visibility.Collapsed;
                            ventanaEditar.btnLimpiar.Visibility = Visibility.Collapsed;
                            //Deshabilitar los controles
                            ventanaEditar.txtCliente.IsEnabled = false;
                            ventanaEditar.cmbTipoRenta.IsEnabled = false;
                            ventanaEditar.btnVerVehiculos.IsEnabled = false; ventanaEditar.txtVehiculo.IsEnabled = false;
                            ventanaEditar.btnVerSeguros.IsEnabled = false; ventanaEditar.txtSeguro.IsEnabled = false;
                            ventanaEditar.txtPrecio.IsEnabled = false;
                            ventanaEditar.dpInicio.IsEnabled = false;
                            ventanaEditar.tmInicio.IsEnabled = false;
                            ventanaEditar.dpFin.IsEnabled = false;
                            ventanaEditar.tmFin.IsEnabled = false;
                            ventanaEditar.txtDuracion.IsEnabled = false;
                            ventanaEditar.txtSubtotal.IsEnabled = false;
                            ventanaEditar.txtCostoSeguro.IsEnabled = false;
                            ventanaEditar.txtSubtotal.IsEnabled = false;
                            ventanaEditar.txtTotal.IsEnabled = false;
                            ventanaEditar.cmbEstado.IsEnabled = false;
                            ventanaEditar.txtObservaciones.IsEnabled = false;

                            ventanaEditar.cmbFormaPago.IsReadOnly = true;
                            ventanaEditar.cmbTipoPagoDetalle.IsEnabled = false;
                            ventanaEditar.txtImpuestos.IsReadOnly = true;
                            ventanaEditar.txtDescuento.IsReadOnly = true;
                            ventanaEditar.txtPromocion.IsReadOnly = true;
                            ventanaEditar.txtTotalPagar.IsReadOnly = true;


                            // Mostrar la ventana modal
                            Window owner = Window.GetWindow(this);
                            ventanaEditar.Owner = owner; //yo soy tu dueño




                            SystemSounds.Asterisk.Play();
                            bool? resultado = ventanaEditar.ShowDialog(); //permite nulo por que en la ventana editar no se realiza ningun DialogResult

                            //// Si se actualizó, recargar la lista de rentas
                            //if (resultado == true)
                            //{
                            //    gridRentasData.ItemsSource = cargarGrid().DefaultView;
                            //    cargarEstadisticas();

                            //}
                        }
                        else
                        {
                            SystemSounds.Hand.Play();
                            new MessageBoxCustom("Error: No se encontró la renta en la base de datos.",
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


        private void btnEditar_Click(object sender, RoutedEventArgs e)
        {
            int idRenta = (int)((Button)sender).CommandParameter;

            SystemSounds.Exclamation.Play();

            // Confirmación al usuario
            if (new MessageBoxCustom($"¿Desea actualizar la renta con ID: {idRenta}?",
                MessageType.Confirmation, MessageButtons.YesNo).ShowDialog() == true)
            {
                try
                {
                    using (var con = new CarrengoContext())
                    {

                        // validar privilegio para las rentas Reservadas
                        var emp = con.Empleados.Find(MainWindow.idGlobal);

                        if (emp.SegurosGestion == false)
                        {
                            SystemSounds.Hand.Play();
                            new MessageBoxCustom($"Usuario '{emp.Nombre}' no tiene privilegios suficientes para ejecutar esta accion.", MessageType.Error, MessageButtons.Ok).ShowDialog();
                            return;
                        }




                        // Buscar la renta en la base de datos
                        var renta = con.Rentas.FirstOrDefault(r => r.IdRenta == idRenta);

                        if (renta != null)
                        {
                            // Crear ventana en modo "editar"
                            var ventanaEditar = new vtaAgregarRenta(idRenta);
                            ventanaEditar.Title = "Actualizar Renta";
                            ventanaEditar.lblPRINCIPAL.Text = "Actualizar Renta";

                            //controles que no pueden editarse
                            ventanaEditar.cmbTipoRenta.IsEnabled = false;
                            ventanaEditar.btnVerVehiculos.IsEnabled = false;
                            ventanaEditar.btnVerSeguros.IsEnabled = false;
                            ventanaEditar.txtPrecio.IsEnabled = false;
                            ventanaEditar.dpInicio.IsEnabled = false;
                            ventanaEditar.tmInicio.IsEnabled = false;
                            ventanaEditar.dpFin.IsEnabled = false;
                            ventanaEditar.tmFin.IsEnabled = false;



                            //solo se permite alterar el txt observaciones, por rentabilidad de la empresa xd
                            ventanaEditar.cmbEstado.IsEnabled = false;
                            ventanaEditar.stckPago.Visibility = Visibility.Collapsed;




                            // Mostrar la ventana modal, obtener el MessageDialog de la ventana hijo
                            Window owner = Window.GetWindow(this);
                            ventanaEditar.Owner = owner;

                            SystemSounds.Asterisk.Play();
                            bool? resultado = ventanaEditar.ShowDialog();

                            // Si se actualizó, recargar la lista de rentas
                            if (resultado == true)
                            {
                                gridRentasData.ItemsSource = cargarGrid().DefaultView; //el defaultview es porque la tablas obtenidas de la base de datos incluye headers pero el grid no lo puede mostrar
                                cargarEstadisticas();

                            }
                        }
                        else
                        {
                            SystemSounds.Hand.Play();
                            new MessageBoxCustom("Error: No se encontró la renta en la base de datos.",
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


        private void btnCancelarReservado_Click(object sender, RoutedEventArgs e)
        {
            int idRenta = (int)((Button)sender).CommandParameter;

            SystemSounds.Exclamation.Play();

            // Confirmación al usuario
            if (new MessageBoxCustom($"¿Desea Cancelar la reservacion de renta con ID: {idRenta}? ALERTA: este proceso es irreversible",
                MessageType.Confirmation, MessageButtons.YesNo).ShowDialog() == true)
            {

                try
                {
                    using (var con = new CarrengoContext())
                    {
                        // Buscar la renta en la base de datos
                        var renta = con.Rentas.FirstOrDefault(r => r.IdRenta == idRenta);

                        if (renta != null)
                        {
                            renta.Estado = "Cancelado";
                            con.Rentas.Update(renta);
                            con.SaveChanges();

                            //como la renta ya fue cancelada se pone disponible el carro
                            var v = con.Vehiculos.FirstOrDefault(x => x.Placa == renta.Placa);
                            {
                                v.Estado = "Disponible";
                                con.Vehiculos.Update(v);
                                con.SaveChanges();
                            }

                            SystemSounds.Asterisk.Play();
                            gridRentasData.ItemsSource = cargarGrid().DefaultView; //luego de ejecutar el metodo se vuelve a cargar el grid
                            cargarEstadisticas();
                            new MessageBoxCustom("Estado Actualizado a Cancelado", MessageType.Info, MessageButtons.Ok);



                        }
                        else
                        {
                            SystemSounds.Hand.Play();
                            new MessageBoxCustom("Error: No se encontró la renta en la base de datos.",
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
        #endregion

        private DataTable cargarGrid()
        {
            using (var c = new CarrengoContext())
            {
                DataTable dt = new DataTable();
                string consulta = @"
            SELECT 
                r.IdRenta,
                c.Nombre AS NombreCliente,
                r.Placa,
                v.Marca,
                r.FechaHoraInicio,
                r.FechaHoraFin,
                r.DiasRentados,
                r.Total,
                r.Estado
            FROM Rentas r
            INNER JOIN Clientes c ON r.IdCliente = c.IdCliente
            INNER JOIN Vehiculos v ON r.Placa = v.Placa
            ORDER BY r.Estado ASC";

                using (SqlConnection conn = (SqlConnection)c.Database.GetDbConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    using (SqlDataAdapter da = new SqlDataAdapter(consulta, conn)) //adapter para llenar la tabla
                    {
                        da.Fill(dt);
                    }
                }

                //  Agregar columnas para controlar visibilidad de botones
                dt.Columns.Add("EsReservado", typeof(bool));  //por defecto estan en false, columnas booleanas
                dt.Columns.Add("EsActivo", typeof(bool));  
                dt.Columns.Add("EsDespachado", typeof(bool));
                dt.Columns.Add("EsCancelado", typeof(bool));

                foreach (DataRow row in dt.Rows) //obtiene el estado actual de la renta y le asigna true o false dependiendo del estado
                    //row es registro por registro
                {
                    string estado = row["Estado"].ToString();
                    row["EsReservado"] = estado == "Reservado";
                    row["EsActivo"] = estado == "Activo";
                    row["EsDespachado"] = estado == "Despachado";
                    row["EsCancelado"] = estado == "Cancelado";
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
                            SUM(CASE WHEN Estado = 'Despachado' THEN 1 ELSE 0 END) AS Despachados,
                            SUM(CASE WHEN Estado = 'Reservado' THEN 1 ELSE 0 END) AS Reservados,
                            SUM(CASE WHEN Estado = 'Activo' THEN 1 ELSE 0 END) AS Activos
                        FROM Rentas; ";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {

                                if (reader.Read())
                                {
                                    int total = reader["Total"] != DBNull.Value ? Convert.ToInt32(reader["Total"]) : 0;
                                    int despachados = reader["Despachados"] != DBNull.Value ? Convert.ToInt32(reader["Despachados"]) : 0;
                                    int reservado = reader["Reservados"] != DBNull.Value ? Convert.ToInt32(reader["Reservados"]) : 0;
                                    int activo = reader["Activos"] != DBNull.Value ? Convert.ToInt32(reader["Activos"]) : 0;

                                    // asigna los valores a los txt
                                    txtTotalRentas.Text = $"TOTAL: {total}";
                                    txtActivas.Text = $"ACTIVAS: {activo}";
                                    txtCompletadas.Text = $"COMPLETADAS: {despachados}";
                                    txtReservadas.Text = $"RESERVADAS: {reservado}";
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

        private DataTable metodoFiltrado(string estado)
        {
            using (var context = new CarrengoContext())
            {
                DataTable dt = new DataTable();
                string consulta = "sp_FiltrarRentas";
                using (SqlConnection con = (SqlConnection)context.Database.GetDbConnection())
                {
                    if (con.State is ConnectionState.Closed)
                    {
                        con.Open();
                    }
                    SqlCommand cmd = new SqlCommand(consulta, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    // Si es "Todos", enviamos NULL, por que aun no se ha filtrado
                    cmd.Parameters.AddWithValue("@estado", estado == "Todos" ? DBNull.Value : estado);


                    using (SqlDataAdapter da = new SqlDataAdapter(cmd)) //crea adapter para llenar la tabla
                    {
                        da.Fill(dt);
                    }


                }
                //  agregar columnas para controlar visibilidad de botones
                dt.Columns.Add("EsReservado", typeof(bool));
                dt.Columns.Add("EsActivo", typeof(bool));
                dt.Columns.Add("EsDespachado", typeof(bool));
                dt.Columns.Add("EsCancelado", typeof(bool));

                foreach (DataRow row in dt.Rows)
                {
                    string estado2 = row["Estado"].ToString(); //obtiene el estado actual de la renta
                    // asigna true/false según coincida con cada estado posible
                    row["EsReservado"] = estado2 == "Reservado";
                    row["EsActivo"] = estado2 == "Activo";
                    row["EsDespachado"] = estado2 == "Despachado";
                    row["EsCancelado"] = estado2 == "Cancelado";
                }

                return dt; // retorna el dt procesado


            }

        }

        private DataTable buscar(string buscar)
        {
            using (var context = new CarrengoContext())
            {
                DataTable dt = new DataTable();
                string consulta = "sp_BuscarRenta";
                using (SqlConnection con = (SqlConnection)context.Database.GetDbConnection()) //obtiene una conexion del contexto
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
                //  Agregar columnas para controlar visibilidad de botones
                dt.Columns.Add("EsReservado", typeof(bool));
                dt.Columns.Add("EsActivo", typeof(bool));
                dt.Columns.Add("EsDespachado", typeof(bool));
                dt.Columns.Add("EsCancelado", typeof(bool));

                foreach (DataRow row in dt.Rows)
                {
                    string estado2 = row["Estado"].ToString();
                    row["EsReservado"] = estado2 == "Reservado";
                    row["EsActivo"] = estado2 == "Activo";
                    row["EsDespachado"] = estado2 == "Despachado";
                    row["EsCancelado"] = estado2 == "Cancelado";
                }

                return dt;

            }






        }



    }



}
