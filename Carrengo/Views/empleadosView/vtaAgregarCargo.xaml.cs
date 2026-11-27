using Carrengo.Clases;
using Carrengo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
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

namespace Carrengo.Views.empleadosView
{
    /// <summary>
    /// Lógica de interacción para vtaAgregarCargo.xaml
    /// </summary>
    public partial class vtaAgregarCargo : Window
    {
        public vtaAgregarCargo()
        {
            InitializeComponent();
        }
        public int id;
        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (!txtNombreCargo.Text.IsNullOrEmpty() && !txtDescripcion.Text.IsNullOrEmpty())
            {
                try
                {
                    using (var con = new CarrengoContext())
                    {
                        Cargo carg = new Cargo();
                        carg.NombreCargo = txtNombreCargo.Text;

                        carg.Descripcion = txtDescripcion.Text;

                        
                      
                        con.Cargos.Add(carg);
                        con.SaveChanges();
                        SystemSounds.Asterisk.Play();
                        new MessageBoxCustom("Datos guardados exitosamente", MessageType.Success, MessageButtons.Ok).ShowDialog();
                        ServicioNavegacion.Instance.NavegarA(new CargosUserControl());
                        this.Close();

                    }





                }
                catch (DbUpdateException dbEx)
                {
                    new MessageBoxCustom("Error al guardar en la base de datos: " + dbEx.InnerException?.Message, MessageType.Error, MessageButtons.Ok).ShowDialog();
                    SystemSounds.Hand.Play();

                }
                catch (Exception ex)
                {
                    new MessageBoxCustom("Error" + ex.Message, MessageType.Error, MessageButtons.Ok).ShowDialog();
                    SystemSounds.Hand.Play();

                }




            }
            else

            {

                new MessageBoxCustom("Ninguno de los campos debe estar vacio", MessageType.Error, MessageButtons.Ok).ShowDialog();
                SystemSounds.Hand.Play();
            }



        }

        private void btnActualizar_Click(object sender, RoutedEventArgs e)
        {

            if (!txtNombreCargo.Text.IsNullOrEmpty() && !txtDescripcion.Text.IsNullOrEmpty())
            {
                try
                {
                    using (var con = new CarrengoContext())
                    {
                        Cargo carg = con.Cargos.Find(id);
                        if (carg != null)
                        {
                            carg.NombreCargo = txtNombreCargo.Text;

                            carg.Descripcion = txtDescripcion.Text;



                            con.Cargos.Update(carg);
                            con.SaveChanges();
                            SystemSounds.Asterisk.Play();
                            new MessageBoxCustom("Datos actualizados exitosamente", MessageType.Success, MessageButtons.Ok).ShowDialog();
                            ServicioNavegacion.Instance.NavegarA(new CargosUserControl());
                            this.Close();
                        }
                        else
                        {
                            SystemSounds.Hand.Play();
                            new MessageBoxCustom($"Error a encontrar\nel cargo con id \"{id}\"",MessageType.Error,MessageButtons.Ok).ShowDialog();    
                        }
                    }





                }
                catch (DbUpdateException dbEx)
                {
                    new MessageBoxCustom("Error al guardar en la base de datos: " + dbEx.InnerException?.Message, MessageType.Error, MessageButtons.Ok).ShowDialog();
                    SystemSounds.Hand.Play();

                }
                catch (Exception ex)
                {
                    new MessageBoxCustom("Error" + ex.Message, MessageType.Error, MessageButtons.Ok).ShowDialog();
                    SystemSounds.Hand.Play();

                }




            }
            else

            {

                new MessageBoxCustom("Ninguno de los campos debe estar vacio", MessageType.Error, MessageButtons.Ok).ShowDialog();
                SystemSounds.Hand.Play();
            }



        }
    }
}
