using Carrengo.Clases;
using Carrengo.Models;
using Carrengo.Views.InspeccionesView;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;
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

namespace Carrengo.Views.VehiculosView
{
    /// <summary>
    /// Lógica de interacción para vtaAgregarVehiculo.xaml
    /// </summary>
    public partial class vtaAgregarVehiculo : Window
    {

        public vtaAgregarVehiculo()
        {
            InitializeComponent();
        }

        public byte[] imagenVehiculoBytes; // Guardará la imagen en memoria como array de bytes
        public string idVehiculo;


        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {

            if (!txtPlaca.Text.IsNullOrEmpty() &&
                       !txtModelo.Text.IsNullOrEmpty() && !txtAnio.Text.IsNullOrEmpty() && !cmbTipoTransmision.Text.IsNullOrEmpty() &&
                       !txtKilometraje.Text.IsNullOrEmpty() && !txtPrecioDia.Text.IsNullOrEmpty() &&
                       imagenVehiculoBytes != null &&
                       imagenVehiculoBytes.Length > 0 && //si imagen no es nula y tiene datos
                       !txtMarca.Text.IsNullOrEmpty() && !cmbTipo.Text.IsNullOrEmpty() && !txtColor.Text.IsNullOrEmpty() &&
                       !txtNumeroAsientos.Text.IsNullOrEmpty() && !cmbEstado.Text.IsNullOrEmpty() && !txtPrecioHora.Text.IsNullOrEmpty()) //campos obligatorios
            {
                if (int.TryParse(txtKilometraje.Text, out int km) && km > 0)

                {

                    if (int.TryParse(txtNumeroAsientos.Text, out int asientos) && asientos > 0)

                    {

                        if (decimal.TryParse(txtPrecioDia.Text, out decimal precio) && precio > 0)

                        {
                            if (decimal.TryParse(txtPrecioHora.Text, out decimal preciohora) && preciohora > 0)

                            {
                                if (int.TryParse(txtAnio.Text, out int anio) && anio > 0) //validacion que cantidades no sean mayor a cero, y conversion a el tipo de dato correspondiente de los txt
                                {

                                    try 
                                    {
                                        using (var con = new CarrengoContext())
                                        {
                                            var a = new Vehiculo();

                                            a.Placa = txtPlaca.Text;
                                            a.Modelo = txtModelo.Text;
                                            a.Anio = anio;
                                            a.TipoTransmision = cmbTipoTransmision.Text;
                                            a.Kilometraje = km;
                                            a.PrecioPorDia = precio;
                                            a.ImagenVehiculo = imagenVehiculoBytes;
                                            a.Marca = txtMarca.Text;
                                            a.Tipo = cmbTipo.Text;
                                            a.Color = txtColor.Text;
                                            a.NumeroAsientos = asientos;
                                            a.Estado = cmbEstado.Text;
                                            a.PrecioPorHora = preciohora;


                                            if (con.Vehiculos.Any(v => v.Placa == a.Placa))
                                            {
                                                SystemSounds.Exclamation.Play();
                                                new MessageBoxCustom("Error: La placa ingresada ya existe en la base de datos.", MessageType.Error, MessageButtons.Ok).ShowDialog();
                                                return;
                                            }

                                            con.Vehiculos.Add(a);
                                            con.SaveChanges();
                                            SystemSounds.Asterisk.Play();

                                            new MessageBoxCustom("Datos guardados exitosamente", MessageType.Success, MessageButtons.Ok).ShowDialog();
                                            ServicioNavegacion.Instance.NavegarA(new VehiculosUserControl());
                                            LimpiarControles();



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
                                    new MessageBoxCustom("Año debe ser  entero positivo", MessageType.Error, MessageButtons.Ok).ShowDialog();
                                }



                            }
                            else
                            {
                                SystemSounds.Hand.Play();
                                new MessageBoxCustom("Precio por hora debe ser  entero positivo", MessageType.Error, MessageButtons.Ok).ShowDialog();
                            }

                        }
                        else
                        {
                            SystemSounds.Hand.Play();
                            new MessageBoxCustom("Precio por dia entero positivo", MessageType.Error, MessageButtons.Ok).ShowDialog();
                        }




                    }
                    else
                    {
                        SystemSounds.Hand.Play();
                        new MessageBoxCustom("El numero de asientos debe ser un entero positivo", MessageType.Error, MessageButtons.Ok).ShowDialog();
                    }



                }
                else
                {
                    SystemSounds.Hand.Play();
                    new MessageBoxCustom("kilometraje debe ser entero positivo", MessageType.Error, MessageButtons.Ok).ShowDialog();
                }


            }
        }

        private void btnActualizar_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                using (var con = new CarrengoContext())
                {
                    var vehiculoExistente = con.Vehiculos.Find(idVehiculo);

                    if (vehiculoExistente == null)
                    {
                        SystemSounds.Exclamation.Play();
                        new MessageBoxCustom("Error: No se encontró el vehículo con el ID especificado.", MessageType.Error, MessageButtons.Ok).ShowDialog();
                        return;
                    }

                    // Validación de campos obligatorios (sin exigir imagen)
                    if (!txtPlaca.Text.IsNullOrEmpty() &&
                        !txtModelo.Text.IsNullOrEmpty() &&
                        !txtAnio.Text.IsNullOrEmpty() &&
                        !cmbTipoTransmision.Text.IsNullOrEmpty() &&
                        !txtKilometraje.Text.IsNullOrEmpty() &&
                        !txtPrecioDia.Text.IsNullOrEmpty() &&
                        !txtMarca.Text.IsNullOrEmpty() &&
                        !cmbTipo.Text.IsNullOrEmpty() &&
                        !txtColor.Text.IsNullOrEmpty() &&
                        !txtNumeroAsientos.Text.IsNullOrEmpty() &&
                        !cmbEstado.Text.IsNullOrEmpty() &&
                        !txtPrecioHora.Text.IsNullOrEmpty())
                    {
                        if (int.TryParse(txtKilometraje.Text, out int km) && km > 0)
                        {
                            if (int.TryParse(txtNumeroAsientos.Text, out int asientos) && asientos > 0)
                            {
                                if (decimal.TryParse(txtPrecioDia.Text, out decimal precio) && precio > 0)
                                {
                                    if (decimal.TryParse(txtPrecioHora.Text, out decimal preciohora) && preciohora > 0)
                                    {
                                        if (int.TryParse(txtAnio.Text, out int anio) && anio > 0)
                                        {
                                            try
                                            {
                                                // Actualizamos los datos del vehículo
                                                vehiculoExistente.Placa = txtPlaca.Text;
                                                vehiculoExistente.Modelo = txtModelo.Text;
                                                vehiculoExistente.Anio = anio;
                                                vehiculoExistente.TipoTransmision = cmbTipoTransmision.Text;
                                                vehiculoExistente.Kilometraje = km;
                                                vehiculoExistente.PrecioPorDia = precio;
                                                vehiculoExistente.Marca = txtMarca.Text;
                                                vehiculoExistente.Tipo = cmbTipo.Text;
                                                vehiculoExistente.Color = txtColor.Text;
                                                vehiculoExistente.NumeroAsientos = asientos;
                                                vehiculoExistente.Estado = cmbEstado.Text;
                                                vehiculoExistente.PrecioPorHora = preciohora;

                                                // Solo se actualiza la imagen si el usuario seleccionó una nueva
                                                if (imagenVehiculoBytes != null && imagenVehiculoBytes.Length > 0)
                                                {
                                                    vehiculoExistente.ImagenVehiculo = imagenVehiculoBytes;
                                                }

                                                con.Vehiculos.Update(vehiculoExistente);
                                                con.SaveChanges();

                                                SystemSounds.Asterisk.Play();
                                                new MessageBoxCustom("Vehículo actualizado exitosamente.", MessageType.Success, MessageButtons.Ok).ShowDialog();

                                                ServicioNavegacion.Instance.NavegarA(new VehiculosUserControl());
                                                this.Close();
                                            }
                                            catch (DbException ex)
                                            {
                                                SystemSounds.Hand.Play();
                                                new MessageBoxCustom("Ocurrió un error al actualizar: " + ex.Message, MessageType.Error, MessageButtons.Ok).ShowDialog();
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
                                            new MessageBoxCustom("El año debe ser un número entero positivo.", MessageType.Error, MessageButtons.Ok).ShowDialog();
                                        }
                                    }
                                    else
                                    {
                                        SystemSounds.Hand.Play();
                                        new MessageBoxCustom("El precio por hora debe ser un número positivo.", MessageType.Error, MessageButtons.Ok).ShowDialog();
                                    }
                                }
                                else
                                {
                                    SystemSounds.Hand.Play();
                                    new MessageBoxCustom("El precio por día debe ser un número positivo.", MessageType.Error, MessageButtons.Ok).ShowDialog();
                                }
                            }
                            else
                            {
                                SystemSounds.Hand.Play();
                                new MessageBoxCustom("El número de asientos debe ser un número entero positivo.", MessageType.Error, MessageButtons.Ok).ShowDialog();
                            }
                        }
                        else
                        {
                            SystemSounds.Hand.Play();
                            new MessageBoxCustom("El kilometraje debe ser un número entero positivo.", MessageType.Error, MessageButtons.Ok).ShowDialog();
                        }
                    }
                    else
                    {
                        SystemSounds.Hand.Play();
                        new MessageBoxCustom("Todos los campos son obligatorios.", MessageType.Error, MessageButtons.Ok).ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                SystemSounds.Hand.Play();
                new MessageBoxCustom("Error inesperado: " + ex.Message, MessageType.Error, MessageButtons.Ok).ShowDialog();
            }
        }

        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {

            LimpiarControles();


        }

        public static BitmapImage ConvertirBytesAImagen(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
                return null; //si el array de bytes esta vacio retorna vacio

            BitmapImage imagen = new BitmapImage(); //crea una nueva imagen bitmap
            using (var ms = new MemoryStream(bytes))
            {
                imagen.BeginInit();
                imagen.CacheOption = BitmapCacheOption.OnLoad;
                imagen.StreamSource = ms;
                imagen.EndInit();
            }
            imagen.Freeze(); // mejora rendimiento en WPF
            return imagen;
        }



        private void LimpiarControles()
        {
            // 1. Limpiar todos los TextBox
            txtPlaca.Text = string.Empty;
            txtModelo.Text = string.Empty;
            txtAnio.Text = string.Empty;
            txtKilometraje.Text = string.Empty;
            txtPrecioDia.Text = string.Empty;
            txtMarca.Text = string.Empty;
            cmbTipo.Text = string.Empty;
            txtColor.Text = string.Empty;
            txtNumeroAsientos.Text = string.Empty;
            txtPrecioHora.Text = string.Empty;
            txtRutaImagen.Text = string.Empty;


            cmbTipoTransmision.SelectedIndex = -1;
            cmbEstado.SelectedIndex = 0;


            imagenVehiculoBytes = null;


            txtPlaca.Focus();


            imgVehiculo.Source = null;
        }

        private void btnAgregarImagen_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp";//filtra solo archivos de imagen 
            if (ofd.ShowDialog() == true)
            {
                txtRutaImagen.Text = ofd.FileName; //muestra la ruta completa en el textbox
                imagenVehiculoBytes = File.ReadAllBytes(ofd.FileName); // Convertimos la imagen en bytes

                // Mostrar la imagen en el control Image
                BitmapImage bitmap = new BitmapImage(); //crea la imagen BitMap
                bitmap.BeginInit(); //inicializa
                bitmap.UriSource = new Uri(ofd.FileName); //asigna uri al archivo
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();

                imgVehiculo.Source = bitmap; //asigna imagen al control Image para preview
            }
        }
    }
}
