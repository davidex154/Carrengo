using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net; //la libreria de incriptacion 

namespace Carrengo.Clases
{
    class Login
    {

        public static string hashContrasenia(string psswd)
        {
            return BCrypt.Net.BCrypt.HashPassword(psswd, workFactor:12); // workfactor 12 nos va dar una mejor seguridad aunq  sea mas lento osea mejor 
        }

        public static bool verificarContrasenia(string psswd, string hashPsswd)
        {
            try
            {
                return BCrypt.Net.BCrypt.Verify(psswd, hashPsswd);
            }
            catch 
            {

                return false; // si hay un error al verificar entonces significa que no son iguales, que devuelva falso 
            }

        }


    }
}
