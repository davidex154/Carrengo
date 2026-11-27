using System.Windows;
using System.Windows.Input;
using Carrengo.Clases;
using Microsoft.IdentityModel.Tokens;
using Carrengo.Models;
using System.Media;
using MaterialDesignThemes.Wpf;


namespace Carrengo
{
    /// <summary>
    /// Lógica de interacción para vtaLogin.xaml
    /// </summary>
    public partial class vtaLogin : Window
    {
        public vtaLogin()
        {
            InitializeComponent();

            //string password = "1234";
            //txtUsuario.Text = Login.hashContrasenia(password);
            recuerdame(); // cache para recordar un login 
            focus();//para tener en un enter el boton  de login si ya hay una sesion recordada o si no el txt para ingresar el usuario
        }
        //vars globales
        string psswd = string.Empty;



        private void btnCerrar_Click(object sender, RoutedEventArgs e)
        {
            Environment.Exit(0);
        }

        private bool mostrando = false;

        private void lblVercontrasea_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (!mostrando)
            {
                txtPassword2.Text = txtPassword.Password; // copia el valor
                txtPassword2.Visibility = Visibility.Visible;
                txtPassword.Visibility = Visibility.Collapsed;
                lblVercontrasea.Text = "Ocultar Contraseña";
                mostrando = true;
                txtPassword2.Focus();
            }
            else
            {
                txtPassword.Password = txtPassword2.Text; // regresa el valor
                txtPassword2.Visibility = Visibility.Collapsed;
                txtPassword.Visibility = Visibility.Visible;
                lblVercontrasea.Text = "Mostrar Contraseña";
                mostrando = false;
                txtPassword.Focus();


            }


        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                psswd = txtPassword.Password;
                btnLogin_Click(sender, e);

            }
        }

        private void txtPassword2_KeyDown(object sender, KeyEventArgs e)
         {
            if (e.Key == Key.Enter)
            {
                psswd = txtPassword2.Text;
                btnLogin_Click(sender, e);

            }
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        
        {

            if (lblVercontrasea.Text == "Mostrar Contraseña")
            {
                psswd = txtPassword.Password;
            }
            else
            {
                psswd = txtPassword2.Text;
            }

            if (!(psswd.IsNullOrEmpty()) && !txtUsuario.Text.IsNullOrEmpty())
            {
                using (var contexto = new CarrengoContext())
                {

                    Empleado emp = contexto.Empleados.FirstOrDefault(x => x.Usuario == txtUsuario.Text);

                    if (emp is not null)
                    {
                        if (Login.verificarContrasenia(psswd, emp.Contrasena)) //segundo parametro la contra hasheada de la base de datos, asi el metodo .Verify del Login la verifica
                        {
                            MainWindow m = new MainWindow(emp);
                            guardarRecuerdame(sender, e);
                            this.Close();
                            m.Show();
                            SystemSounds.Asterisk.Play();   
                            new MessageBoxCustom("Inicio de sesion exitoso",MessageType.Success,MessageButtons.Ok).ShowDialog();
                           

                        }
                        else {
                            SystemSounds.Hand.Play(); 
                            new MessageBoxCustom("Error: Usuario o contraseña incorrecto",MessageType.Error,MessageButtons.Ok).ShowDialog(); }


                    }
                    else { 
                        SystemSounds.Hand.Play();
                        new MessageBoxCustom("Error: Usuario o contraseña incorrecto", MessageType.Error, MessageButtons.Ok).ShowDialog(); 
                    }

                }



            }
            else
            {
                SystemSounds.Hand.Play();
                new MessageBoxCustom("Los campos no deben estar vacios...",MessageType.Error,MessageButtons.Ok).ShowDialog();
            }


        }

        private void guardarRecuerdame(object sender, EventArgs e)
        {

            if (chkRecuerdame.IsChecked == true)
            {

                Properties.Settings.Default.user = txtUsuario.Text;

                if (lblVercontrasea.Text == "Mostrar Contraseña")
                {
                    Properties.Settings.Default.psswd = txtPassword.Password;
                }
                else
                {
                    Properties.Settings.Default.psswd = txtPassword2.Text;
                }

                Properties.Settings.Default.login = "si"; 
                Properties.Settings.Default.Save();
            }
            else
            {
                Properties.Settings.Default.user = "";
                Properties.Settings.Default.psswd = "";
                Properties.Settings.Default.login = "";
                Properties.Settings.Default.Save();

            }



        }


        private void recuerdame()
        {

            if (Properties.Settings.Default["login"].ToString().Equals("si"))
            {

                txtUsuario.Text = Properties.Settings.Default["user"].ToString();
                txtPassword.Password = Properties.Settings.Default["psswd"].ToString();
                chkRecuerdame.IsChecked = true;
            }
        }

        private void focus()
        {
            if (txtUsuario.Text.IsNullOrEmpty() && txtPassword.Password.IsNullOrEmpty())
            {
                txtUsuario.Focus();
            }
            else
            {
                 
                btnLogin.Focus();   
            }

        }
    }
}
