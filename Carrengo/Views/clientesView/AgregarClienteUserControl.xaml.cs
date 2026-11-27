using Carrengo.Clases;
using Carrengo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
namespace Carrengo.Views.clientesView
{
    /// <summary>
    /// Lógica de interacción para AgregarClienteUserControl.xaml
    /// </summary>
    public partial class AgregarClienteUserControl : UserControl
    {
        public AgregarClienteUserControl()
        {
            InitializeComponent();
        }
        public int id;
        private void btnActualizar_Click(object sender, RoutedEventArgs e)
        {
            if (!txtNombre.Text.IsNullOrEmpty() && dpFechaNacimiento.SelectedDate is not null && cmbSexo.SelectedIndex != -1 && !txtDUI.Text.IsNullOrEmpty()
                && !txtNumeroLicencia.Text.IsNullOrEmpty() && dpVencimientoLicencia.SelectedDate is not null
               && !txtTelefono.Text.IsNullOrEmpty()  && !txtEmail.Text.IsNullOrEmpty() && cmbTipoSangre.SelectedIndex != -1
               && !txtDireccion.Text.IsNullOrEmpty() )
            {
                try
                {
                    using (var context = new CarrengoContext())
                    {
                        Cliente cliente = context.Clientes.FirstOrDefault(x=> x.IdCliente == id);
                        if (cliente is not null)
                        {
                            cliente.Nombre = txtNombre.Text;
                            cliente.FechaNacimiento = DateOnly.FromDateTime(dpFechaNacimiento.SelectedDate.Value);
                            ComboBoxItem cmb = (ComboBoxItem)cmbSexo.SelectedItem;
                            cliente.Sexo = cmb.Tag.ToString();

                            

                            cliente.Pasaporte = txtPasaporte.Text;
                            cliente.NumeroLicencia = txtNumeroLicencia.Text;
                            cliente.FechaVencimientoLicencia = DateOnly.FromDateTime(dpVencimientoLicencia.SelectedDate.Value);
                            cliente.Telefono = txtTelefono.Text;
                            cliente.TelefonoAdicional = txtTelefonoAdicional.Text;
                            cliente.Email = txtEmail.Text;
                            if (cliente.Dui != txtDUI.Text)
                            {
                                cliente.Dui = txtDUI.Text;
                            }
                             

                            cliente.TipoSangre = cmbTipoSangre.Text;
                            cliente.DireccionCompleta = txtDireccion.Text;
                            cliente.Padecimientos = txtPadecimientos.Text;


                            context.Update(cliente);
                            context.SaveChanges();
                            SystemSounds.Asterisk.Play();
                            new MessageBoxCustom("Datos actualizados exitosamente", MessageType.Success, MessageButtons.Ok).ShowDialog();
                            limpiarControles();
                            ServicioNavegacion.Instance.Regresar();
                            ServicioNavegacion.Instance.NavegarA(new ClientesUserControl());
                        }
                        else
                        {
                            SystemSounds.Hand.Play();
                            new MessageBoxCustom("No se encontró el cliente para actualizar.", MessageType.Error, MessageButtons.Ok).ShowDialog();
                            return;

                        }
                    }
                }
                catch (DbUpdateException dbEx)
                {
                    SystemSounds.Hand.Play();
                    new MessageBoxCustom("Error al actualizar en la base de datos: " + dbEx.InnerException?.Message, MessageType.Error, MessageButtons.Ok).ShowDialog();

                }
                catch (Exception ex)
                {
                    SystemSounds.Hand.Play();
                    new MessageBoxCustom("Error" + ex.Message, MessageType.Error, MessageButtons.Ok).ShowDialog();


                }

            }
            else
            {
                SystemSounds.Hand.Play();
                new MessageBoxCustom("Ninguno de los campos debe estar vacio", MessageType.Error, MessageButtons.Ok).ShowDialog();
            }
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (!txtNombre.Text.IsNullOrEmpty() && dpFechaNacimiento.SelectedDate is not null && cmbSexo.SelectedIndex != -1 && !txtDUI.Text.IsNullOrEmpty()
                && !txtNumeroLicencia.Text.IsNullOrEmpty() && dpVencimientoLicencia.SelectedDate is not null
               && !txtTelefono.Text.IsNullOrEmpty() && !txtEmail.Text.IsNullOrEmpty() && cmbTipoSangre.SelectedIndex != -1
               && !txtDireccion.Text.IsNullOrEmpty())
            {
                try
                {
                    using (var context = new CarrengoContext())
                    {
                        Cliente cliente = new Cliente();

                        cliente.Nombre = txtNombre.Text;
                        cliente.FechaNacimiento = DateOnly.FromDateTime(dpFechaNacimiento.SelectedDate.Value);
                        ComboBoxItem cmb = (ComboBoxItem)cmbSexo.SelectedItem;
                        cliente.Sexo = cmb.Tag.ToString();
                        cliente.Dui = txtDUI.Text;
                        cliente.Pasaporte = txtPasaporte.Text;
                        cliente.NumeroLicencia = txtNumeroLicencia.Text;
                        cliente.FechaVencimientoLicencia = DateOnly.FromDateTime(dpVencimientoLicencia.SelectedDate.Value);
                        cliente.Telefono = txtTelefono.Text;
                        cliente.TelefonoAdicional = txtTelefonoAdicional.Text;
                        cliente.Email = txtEmail.Text;

                        cliente.TipoSangre = cmbTipoSangre.Text;
                        cliente.DireccionCompleta = txtDireccion.Text;
                        cliente.Padecimientos = txtPadecimientos.Text;

                        context.Clientes.Add(cliente);
                        context.SaveChanges();
                        SystemSounds.Asterisk.Play();
                        new MessageBoxCustom("Datos guardados exitosamente", MessageType.Success, MessageButtons.Ok).ShowDialog();
                        limpiarControles();

                    }
                }
                catch (DbUpdateException dbEx)
                {
                    SystemSounds.Hand.Play();
                    new MessageBoxCustom("Error al guardar en la base de datos: " + dbEx.InnerException?.Message, MessageType.Error, MessageButtons.Ok).ShowDialog();

                }
                catch (Exception ex)
                {
                    SystemSounds.Hand.Play();
                    new MessageBoxCustom("Error" + ex.Message, MessageType.Error, MessageButtons.Ok).ShowDialog();


                }

            }
            else
            {
                SystemSounds.Hand.Play();
                new MessageBoxCustom("Ninguno de los campos debe estar vacio", MessageType.Error, MessageButtons.Ok).ShowDialog();
            }
        }


        private void limpiarControles()
        {
            txtNombre.Clear();
            txtDUI.Clear();
            txtPasaporte.Clear();
            txtNumeroLicencia.Clear();
            txtTelefono.Clear();
            txtTelefonoAdicional.Clear();
            txtEmail.Clear();
            txtDireccion.Clear();
            txtPadecimientos.Clear();

            cmbSexo.SelectedIndex = -1;
            cmbTipoSangre.SelectedIndex = -1;

            dpFechaNacimiento.SelectedDate = null;
            dpVencimientoLicencia.SelectedDate = null;

            txtNombre.Focus();
        }

        private void btnRegresar_Click(object sender, RoutedEventArgs e)
        {
            ServicioNavegacion.Instance.Regresar();
            ServicioNavegacion.Instance.NavegarA(new ClientesUserControl(), false);
        }

        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            SystemSounds.Asterisk.Play();
            if (new MessageBoxCustom("¿Desea limpiar los controles?", MessageType.Confirmation, MessageButtons.YesNo).ShowDialog() == true)
            {
                limpiarControles();
            }
        }

        
    }
}
