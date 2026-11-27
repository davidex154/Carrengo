using Carrengo.Clases;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Carrengo.Views.empleadosView
{
    /// <summary>
    /// Lógica de interacción para CargosUserControl.xaml
    /// </summary>
    public partial class CargosUserControl : UserControl
    {
        public CargosUserControl()
        {
            InitializeComponent();
            gridCargosData.ItemsSource = cargarGrid().DefaultView;
        }

        private void btnEditar_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).CommandParameter;

            SystemSounds.Exclamation.Play();
            if (new MessageBoxCustom($"¿Desea Actualizar el registro \npara el usuario con id: {id} ?", MessageType.Confirmation, MessageButtons.YesNo).ShowDialog() == true)
            {

                var v = new vtaAgregarCargo();
                v.id = id;
                v.lblPRINCIPAL.Text = "Actualizar Cargo";

                using (CarrengoContext con = new CarrengoContext())
                {
                    Cargo carg = con.Cargos.Find(id);
                    if (carg != null)
                    {
                        v.txtNombreCargo.Text = carg.NombreCargo;

                        v.txtDescripcion.Text = carg.Descripcion;
                        v.Title = "Editar Cargo";


                        v.btnActualizar.Visibility = Visibility.Visible;
                        v.btnGuardar.Visibility = Visibility.Collapsed;

                        v.ShowDialog();

                    }
                    else
                    {
                        SystemSounds.Hand.Play();
                        new MessageBoxCustom("Hubo un error al obtener el ID del cargo a editar", MessageType.Error, MessageButtons.Ok).ShowDialog();
                    }

                }


            }
        }

        private void btnEliminar_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).CommandParameter;

            SystemSounds.Exclamation.Play();
            if (new MessageBoxCustom("¿Desea eliminar el registro ?", MessageType.Confirmation, MessageButtons.YesNo).ShowDialog() == true)
            {
                try
                {
                    using (var con = new CarrengoContext())
                    {
                        var carg = con.Cargos.Find(id);
                        if (carg != null)
                        {
                            string cargo = carg.NombreCargo;

                            con.Cargos.Remove(carg);
                            con.SaveChanges();
                            SystemSounds.Asterisk.Play();
                            new MessageBoxCustom($"Cargo \"{cargo}\" eliminado correctamente.", MessageType.Info, MessageButtons.Ok).ShowDialog();
                            //ServicioNavegacion.Instance.Regresar();
                            //ServicioNavegacion.Instance.Regresar();
                            ServicioNavegacion.Instance.NavegarA(new CargosUserControl());

                        }
                        else
                        {
                            SystemSounds.Hand.Play();
                            new MessageBoxCustom("Cargo no encontrado.", MessageType.Error, MessageButtons.Ok).ShowDialog();
                            
                        }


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
        }

        private void btRegresar_Click(object sender, RoutedEventArgs e)
        {
            ServicioNavegacion.Instance.Regresar();
        }

        private DataTable cargarGrid()
        {
            using (var c = new CarrengoContext())
            {
                string consulta = "select IdCargo, NombreCargo, Descripcion from Cargos";

                DataTable dt = new DataTable();

                using (SqlConnection con = (SqlConnection)c.Database.GetDbConnection())
                {
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    SqlCommand command = new SqlCommand(consulta,con);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }

                }
                return dt;
            }
        }


        private void btnAgregarCargo_Click(object sender, RoutedEventArgs e)
        {
            var v = new vtaAgregarCargo();
            v.ShowDialog();
        }
    }
}
