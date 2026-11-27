using Carrengo.Clases;
using Carrengo.Models;
using Carrengo.Views.InspeccionesView;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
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

namespace Carrengo.Views.Proveedores
{
    /// <summary>
    /// Lógica de interacción para vtaAgregarInspeccion.xaml
    /// </summary>
    public partial class vtaAgregarInspeccion : Window
    {
        public vtaAgregarInspeccion()
        {
            InitializeComponent();
            CargarRentas();
            CargarEmpleados();
        }
        public int id;
        public void CargarRentas()
        {
            using (CarrengoContext con = new CarrengoContext())
            {
                using (SqlConnection conn = (SqlConnection)con.Database.GetDbConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    string consulta = "SELECT IdRenta FROM Rentas Where Estado = 'Activo'";

                    SqlCommand command = new SqlCommand(consulta, conn);

                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbRenta.ItemsSource = dt.DefaultView;
                        cmbRenta.DisplayMemberPath = "IdRenta"; // lo que se muestra
                        cmbRenta.SelectedValuePath = "IdRenta"; // lo que se guarda
                    }
                }
            }
        }

        public void CargarEmpleados()
        {
            using (CarrengoContext con = new CarrengoContext())
            {
                using (SqlConnection conn = (SqlConnection)con.Database.GetDbConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    string consulta = "SELECT IdEmpleado, Nombre FROM Empleados";

                    SqlCommand command = new SqlCommand(consulta, conn);

                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbEmpleado.ItemsSource = dt.DefaultView;
                        cmbEmpleado.DisplayMemberPath = "Nombre"; // lo que se muestra
                        cmbEmpleado.SelectedValuePath = "IdEmpleado";     // lo que se guarda
                    }
                }
            }
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (cmbRenta.SelectedIndex != -1
                         &&
                        dpFechaInspeccion.SelectedDate is not null &&
                        !txtTipo.Text.IsNullOrEmpty() && // O cmbTipo.SelectedIndex != -1 si es ComboBox
                        !txtCombustible.Text.IsNullOrEmpty() && // O cmbCombustible.SelectedIndex != -1 si es ComboBox
                        !txtKilometraje.Text.IsNullOrEmpty() && cmbEmpleado.SelectedIndex != -1)
            {
                if (int.TryParse(txtKilometraje.Text, out int km) && km > 0)

                {


                    try
                    {
                        using (var con = new CarrengoContext())
                        {
                            Inspeccione i = new Inspeccione();
                            i.IdRenta = (int)cmbRenta.SelectedValue;
                            i.IdEmpleado = (int)cmbEmpleado.SelectedValue;
                            i.FechaInspeccion = dpFechaInspeccion.SelectedDate.Value;
                            i.Tipo = txtTipo.Text;
                            i.Combustible = txtCombustible.Text;
                            i.Kilometraje = km;
                            i.Observaciones = txtObservaciones.Text;
                            i.Danios = txtDanios.Text;
                            i.RutaFotos = txtRutaFotos.Text;

                            con.Inspecciones.Add(i);
                            con.SaveChanges();
                            SystemSounds.Asterisk.Play();

                            new MessageBoxCustom("Datos guardados exitosamente", MessageType.Success, MessageButtons.Ok).ShowDialog();
                            ServicioNavegacion.Instance.NavegarA(new InspeccionesUserControl());
                            limpiarControles();
                        }
                    }
                    catch (DbException ex)
                    {
                        SystemSounds.Hand.Play();
                        new MessageBoxCustom("Ocurrio un  error al guardar: " + ex.Message, MessageType.Error, MessageButtons.Ok).ShowDialog();
                    }
                    catch (DbUpdateException dbEx)
                    {
                        SystemSounds.Hand.Play();
                        new MessageBoxCustom("Error al guardar en la base de datos: " + dbEx.InnerException?.Message, MessageType.Error, MessageButtons.Ok).ShowDialog();

                    }
                }
                else
                {
                    SystemSounds.Hand.Play();
                    new MessageBoxCustom("Kilometraje debe ser  entero positivo", MessageType.Error, MessageButtons.Ok).ShowDialog();
                }

            }
            else
            {
                SystemSounds.Hand.Play();
                new MessageBoxCustom("Ninguno de los campos debe estar vacio", MessageType.Error, MessageButtons.Ok).ShowDialog();
            }
        }

        private void btnActualizar_Click(object sender, RoutedEventArgs e)
        {
            if (cmbRenta.SelectedIndex != -1
                        &&
                       dpFechaInspeccion.SelectedDate is not null &&
                       !txtTipo.Text.IsNullOrEmpty() && // O cmbTipo.SelectedIndex != -1 si es ComboBox
                       !txtCombustible.Text.IsNullOrEmpty() && // O cmbCombustible.SelectedIndex != -1 si es ComboBox
                       !txtKilometraje.Text.IsNullOrEmpty() && cmbEmpleado.SelectedIndex != -1)
            {
                if (int.TryParse(txtKilometraje.Text, out int km) && km > 0)
                {


                    try
                    {
                        using (var con = new CarrengoContext())
                        {
                            var i = con.Inspecciones.Find(id);
                            if (i != null)
                            {
                                i.IdRenta = (int)cmbRenta.SelectedValue;
                                i.IdEmpleado = (int)cmbEmpleado.SelectedValue;
                                i.FechaInspeccion = dpFechaInspeccion.SelectedDate.Value;
                                i.Tipo = txtTipo.Text;
                                i.Combustible = txtCombustible.Text;
                                i.Kilometraje = km;
                                i.Observaciones = txtObservaciones.Text;
                                i.Danios = txtDanios.Text;
                                i.RutaFotos = txtRutaFotos.Text;

                                con.Inspecciones.Update(i);

                                con.SaveChanges();

                                SystemSounds.Asterisk.Play();

                                new MessageBoxCustom("Datos actulizados exitosamente", MessageType.Success, MessageButtons.Ok).ShowDialog();
                                ServicioNavegacion.Instance.NavegarA(new InspeccionesUserControl());
                                this.Close();
                            }
                            else
                            {

                                new MessageBoxCustom("error al encontrar la inspeccion", MessageType.Success, MessageButtons.Ok).ShowDialog();

                            }
                        }
                    }
                    catch (DbException ex)
                    {
                        SystemSounds.Hand.Play();
                        new MessageBoxCustom("Ocurrio un  error al guardar: " + ex.Message, MessageType.Error, MessageButtons.Ok).ShowDialog();
                    }
                    catch (DbUpdateException dbEx)
                    {
                        SystemSounds.Hand.Play();
                        new MessageBoxCustom("Error al guardar en la base de datos: " + dbEx.InnerException?.Message, MessageType.Error, MessageButtons.Ok).ShowDialog();

                    }
                }
                else
                {
                    SystemSounds.Hand.Play();
                    new MessageBoxCustom("Kilometraje debe ser  entero positivo", MessageType.Error, MessageButtons.Ok).ShowDialog();
                }

            }
            else
            {
                SystemSounds.Hand.Play();
                new MessageBoxCustom("Ninguno de los campos debe estar vacio", MessageType.Error, MessageButtons.Ok).ShowDialog();
            }
        }

        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            SystemSounds.Asterisk.Play();
            if (new MessageBoxCustom("¿Desea limpiar los controles?", MessageType.Confirmation, MessageButtons.YesNo).ShowDialog() == true)
            {
                limpiarControles();
            }
        }
        private void limpiarControles()
        {
            cmbRenta.SelectedIndex = -1;
            cmbEmpleado.SelectedIndex = -1;
            dpFechaInspeccion.SelectedDate = null;
            txtTipo.Clear();
            txtCombustible.Clear();
            txtKilometraje.Clear();
            txtObservaciones.Clear();
            txtDanios.Clear();
            txtRutaFotos.Clear();
            cmbRenta.Focus();
        }
    }
}
