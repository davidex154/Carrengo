using Carrengo.Models;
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
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;

namespace Carrengo.Views.SegurosView
{
    /// <summary>
    /// Lógica de interacción para vtaAgregarSeguro.xaml
    /// </summary>
    public partial class vtaAgregarSeguro : Window
    {
        public vtaAgregarSeguro()
        {
            InitializeComponent();
            CargarProveedores();
        }
        public int? id = null;
        public void CargarProveedores()
        {
            using (CarrengoContext con = new CarrengoContext())
            {
                using (SqlConnection conn = (SqlConnection)con.Database.GetDbConnection())
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    string consulta = "select IdProveedor, NombreEmpresa   FROM Proveedores";

                    SqlCommand command = new SqlCommand(consulta, conn);

                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbProveedor.ItemsSource = dt.DefaultView;
                        cmbProveedor.DisplayMemberPath = "NombreEmpresa";
                        cmbProveedor.SelectedValuePath = "IdProveedor";
                    }
                }
            }
        }
        private bool ValidarCampos()
        {
            if (cmbProveedor.SelectedValue == null)
            {
                SystemSounds.Hand.Play();
                new MessageBoxCustom("Debe seleccionar un proveedor.", MessageType.Warning, MessageButtons.Ok).ShowDialog();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbTipoSeguro.Text))
            {
                SystemSounds.Hand.Play();
                new MessageBoxCustom("Debe ingresar el tipo de seguro.", MessageType.Warning, MessageButtons.Ok).ShowDialog();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCosto.Text))
            {
                SystemSounds.Hand.Play();
                new MessageBoxCustom("Debe ingresar el costo.", MessageType.Warning, MessageButtons.Ok).ShowDialog();
                return false;
            }

            if (!decimal.TryParse(txtCosto.Text, out _))
            {
                SystemSounds.Hand.Play();
                new MessageBoxCustom("El costo debe ser un valor numérico.", MessageType.Warning, MessageButtons.Ok).ShowDialog();
                return false;
            }

            if (dpFechaInicio.SelectedDate == null)
            {
                SystemSounds.Hand.Play();
                new MessageBoxCustom("Debe seleccionar una fecha de inicio.", MessageType.Warning, MessageButtons.Ok).ShowDialog();
                return false;
            }

            if (dpFechaFin.SelectedDate == null)
            {
                SystemSounds.Hand.Play();
                new MessageBoxCustom("Debe seleccionar una fecha de fin.", MessageType.Warning, MessageButtons.Ok).ShowDialog();
                return false;
            }

            return true;
        }

        private void btnActualizar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (id == null)
                {
                    SystemSounds.Hand.Play();
                    new MessageBoxCustom("Error: no se ha cargado el seguro para actualizar.", MessageType.Error, MessageButtons.Ok).ShowDialog();
                    return;
                }

                if (ValidarCampos() == false)
                    return;

                if (new MessageBoxCustom("¿Desea actualizar los datos del seguro?", MessageType.Confirmation, MessageButtons.YesNo).ShowDialog() == true)
                {
                    using (var con = new CarrengoContext())
                    {
                        var seguro = con.Seguros.Find(id);

                        if (seguro != null)
                        {
                            seguro.IdProveedor = (int)cmbProveedor.SelectedValue;
                            seguro.Tipo = cmbTipoSeguro.Text.Trim();
                            seguro.Costo = decimal.Parse(txtCosto.Text);
                            seguro.Cobertura = txtCobertura.Text.Trim();
                            //seguro.Descripcion = txtDescripcion.Text.Trim();
                            seguro.NumeroPoliza = txtNumeroPoliza.Text.Trim();
                            seguro.FechaVigenciaInicio = dpFechaInicio.SelectedDate.HasValue ? DateOnly.FromDateTime(dpFechaInicio.SelectedDate.Value) : null;
                            seguro.FechaVigenciaFin = dpFechaFin.SelectedDate.HasValue ? DateOnly.FromDateTime(dpFechaFin.SelectedDate.Value) : null;
                            seguro.Activo = chkActivo.IsChecked ?? false;

                            con.SaveChanges();

                            SystemSounds.Asterisk.Play();
                            new MessageBoxCustom("Seguro actualizado correctamente.", MessageType.Success, MessageButtons.Ok).ShowDialog();
                            DialogResult = true;
                            Close();
                        }
                        else
                        {
                            SystemSounds.Hand.Play();
                            new MessageBoxCustom("No se encontró el registro del seguro.", MessageType.Error, MessageButtons.Ok).ShowDialog();
                        }
                    }
                }
            }
            catch (FormatException)
            {
                SystemSounds.Hand.Play();
                new MessageBoxCustom("Error: el campo 'Costo' debe ser numérico.", MessageType.Error, MessageButtons.Ok).ShowDialog();
            }
            catch (Exception ex)
            {
                SystemSounds.Hand.Play();
                new MessageBoxCustom($"Error al actualizar: {ex.Message}", MessageType.Error, MessageButtons.Ok).ShowDialog();
            }
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ValidarCampos() == false)
                    return;

                if (new MessageBoxCustom("¿Desea guardar el seguro?", MessageType.Confirmation, MessageButtons.YesNo).ShowDialog() == true)
                {
                    using (var con = new CarrengoContext())
                    {
                        var seguro = new Seguro
                        {
                            IdProveedor = (int)cmbProveedor.SelectedValue,
                            Tipo = cmbTipoSeguro.Text.Trim(),
                            Costo = decimal.Parse(txtCosto.Text),
                            Cobertura = txtCobertura.Text.Trim(),
                            //Descripcion = txtDescripcion.Text.Trim(),
                            NumeroPoliza = txtNumeroPoliza.Text.Trim(),
                            FechaVigenciaInicio = dpFechaInicio.SelectedDate.HasValue ? DateOnly.FromDateTime(dpFechaInicio.SelectedDate.Value) : null,
                            FechaVigenciaFin = dpFechaFin.SelectedDate.HasValue ? DateOnly.FromDateTime(dpFechaFin.SelectedDate.Value) : null,

                            Activo = chkActivo.IsChecked ?? false
                        };

                        con.Seguros.Add(seguro);
                        con.SaveChanges();
                    }

                    SystemSounds.Asterisk.Play();
                    new MessageBoxCustom("Seguro guardado exitosamente.", MessageType.Success, MessageButtons.Ok).ShowDialog();
                    DialogResult = true;
                    Close();
                }
            }
            catch (FormatException)
            {
                SystemSounds.Hand.Play();
                new MessageBoxCustom("Error: el campo 'Costo' o 'Monto Prima' debe ser numérico.", MessageType.Error, MessageButtons.Ok).ShowDialog();
            }
            catch (Exception ex)
            {
                SystemSounds.Hand.Play();
                new MessageBoxCustom($"Error al guardar: {ex.Message}", MessageType.Error, MessageButtons.Ok).ShowDialog();
            }
        }

        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            if (new MessageBoxCustom("Desea limpiar el formulario ?", MessageType.Warning, MessageButtons.YesNo).ShowDialog() == true)
            {
                limpiar();
            }
        }
        private void limpiar()
        {
            cmbProveedor.SelectedIndex = 0;
            cmbTipoSeguro.SelectedIndex = 0;
            txtCosto.Clear();
            txtCobertura.Clear();
            //txtDescripcion.Clear();
            txtNumeroPoliza.Clear();
            chkActivo.IsChecked = false;
            dpFechaInicio.SelectedDate = null;
            dpFechaFin.SelectedDate = null;
        }

        private void cmbTipoSeguro_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbTipoSeguro.SelectedItem is ComboBoxItem item)
            { 
                string tipoSeguro = item.Content.ToString();

            switch (tipoSeguro)
            {
                case "Seguro a Terceros":
                    txtCobertura.Text = "-Daños materiales.\n-Daños personales a terceros.\n-Defensa Juridica.\n-Asistencia en carretera.";
                    break;
                case "Terceros Ampliado":
                    txtCobertura.Text = "-Incendio.\n-Lunas.\n-Cobertura seguro a terceros.";
                    break;
                case "A Todo Riesgo":
                    txtCobertura.Text = "-Daños propios.\n-Desperfectos carroceria.\n-Siniestro Total.\n-Coberturas de un tercero ampliado.";
                    break;
                case "Con Franquicia":
                    txtCobertura.Text = "-Mismas coberturas que un seguro a todo riesgo.\n-La franquicia estipula un precio maximo de reparacion.";
                    break;
                default:
                    txtCobertura.Text = "[SELECCIONE UN TIPO DE SEGURO]";
                    break;
            }
        }
    }

}
}
