using Carrengo.Clases;
using Carrengo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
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
    /// Lógica de interacción para vtaAgregarProveedor.xaml
    /// </summary>
    public partial class vtaAgregarProveedor : Window
    {
        public vtaAgregarProveedor()
        {
            InitializeComponent();
        }

        public int id;
        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (!txtNombreEmpresa.Text.IsNullOrEmpty() && !txtNombreContacto.Text.IsNullOrEmpty() && !txtTelefonoProveedor.Text.IsNullOrEmpty()
                && !txtTipoServicio.Text.IsNullOrEmpty() && !txtEmailProveedor.Text.IsNullOrEmpty() && !txtDireccionProveedor.Text.IsNullOrEmpty())
            {
                try
                {
                    using (var con = new CarrengoContext())
                    {
                        Proveedore p = new Proveedore();
                        p.NombreEmpresa = txtNombreEmpresa.Text;
                        p.NombreContacto = txtNombreContacto.Text;
                        p.Telefono = txtTelefonoProveedor.Text;
                        p.TipoServicio = txtTipoServicio.Text;
                        p.Email = txtEmailProveedor.Text;
                        p.Direccion = txtDireccionProveedor.Text;
                        con.Proveedores.Add(p);
                        con.SaveChanges();
                        SystemSounds.Asterisk.Play();

                        new MessageBoxCustom("Datos guardados exitosamente", MessageType.Success, MessageButtons.Ok).ShowDialog();
                        ServicioNavegacion.Instance.NavegarA(new ProveedoresUserControl());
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
                new MessageBoxCustom("Ninguno de los campos debe estar vacio", MessageType.Error, MessageButtons.Ok).ShowDialog();
            }
        }

        private void btnActualizar_Click(object sender, RoutedEventArgs e)
        {
            if (!txtNombreEmpresa.Text.IsNullOrEmpty() && !txtNombreContacto.Text.IsNullOrEmpty() && !txtTelefonoProveedor.Text.IsNullOrEmpty()
                && !txtTipoServicio.Text.IsNullOrEmpty() && !txtEmailProveedor.Text.IsNullOrEmpty() && !txtDireccionProveedor.Text.IsNullOrEmpty())
            {
                try
                {
                    using (var con = new CarrengoContext())
                    {
                        var p = con.Proveedores.Find(id);
                        if (p != null)
                        {
                            p.NombreEmpresa = txtNombreEmpresa.Text;
                            p.NombreContacto = txtNombreContacto.Text;
                            p.Telefono = txtTelefonoProveedor.Text;
                            p.TipoServicio = txtTipoServicio.Text;
                            p.Email = txtEmailProveedor.Text;
                            p.Direccion = txtDireccionProveedor.Text;
                            con.Proveedores.Update(p);
                            con.SaveChanges();

                            SystemSounds.Asterisk.Play();

                            new MessageBoxCustom("Datos actualizados exitosamente", MessageType.Success, MessageButtons.Ok).ShowDialog();
                            ServicioNavegacion.Instance.NavegarA(new ProveedoresUserControl());
                           this.Close();    

                        }
                        else
                        {
                            SystemSounds.Hand.Play();
                            new MessageBoxCustom("Error al encontrar el proveedor a actualizar", MessageType.Error, MessageButtons.Ok).ShowDialog();
                        }
                    }
                }
                catch (DbException ex)
                {
                    SystemSounds.Hand.Play();
                    new MessageBoxCustom("Ocurrio un  error al actualizar: " + ex.Message, MessageType.Error, MessageButtons.Ok).ShowDialog();
                }
                catch (DbUpdateException dbEx)
                {
                    SystemSounds.Hand.Play();
                    new MessageBoxCustom("Error al actualizar en la base de datos: " + dbEx.InnerException?.Message, MessageType.Error, MessageButtons.Ok).ShowDialog();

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

            txtNombreEmpresa.Clear();
            txtNombreContacto.Clear();
            txtTelefonoProveedor.Clear();
            txtTipoServicio.Clear();
            txtEmailProveedor.Clear();
            txtDireccionProveedor.Clear();

            txtNombreEmpresa.Focus();
        }

    }
}
