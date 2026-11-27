using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Carrengo.Clases
{
    internal class ServicioNavegacion
    {

        // ═══════════════════════════════════════════════════════════════
        // PATRÓN SINGLETON: Solo puede existir UNA instancia de esta clase
        // ═══════════════════════════════════════════════════════════════

        // Variable privada que guarda la única instancia
        // El "?" indica que puede ser null al inicio
        private static ServicioNavegacion? _instance;

        // Propiedad pública para acceder a la instancia desde cualquier lugar
        // Ejemplo de uso: ServicioNavegacion.Instance.NavegarA(...)
        public static ServicioNavegacion Instance
        {
            get
            {
                // Si no existe la instancia, créala
                if (_instance == null)
                    _instance = new ServicioNavegacion();

                // Devuelve la instancia (siempre la misma)
                return _instance;
            }
        }

        

        // ═══════════════════════════════════════════════════════════════
        // VARIABLES PRIVADAS
        // ═══════════════════════════════════════════════════════════════

        // Referencia al ContentControl de MainWindow donde se muestran las vistas
        // El "= null!" le dice a C# "confía en mí, esto se inicializará después"
        private ContentControl _contenedorVistas = null!;

        // Pila (Stack) que guarda las vistas anteriores para poder regresar
        // Funciona como: último en entrar, primero en salir (LIFO)
        // Ejemplo: si navegas Dashboard → Rentas → Ventas
        // La pila guarda: [Dashboard, Rentas]
        private Stack<UserControl> _historial = new Stack<UserControl>();



        // ═══════════════════════════════════════════════════════════════
        // MÉTODO: INICIALIZAR
        // ═══════════════════════════════════════════════════════════════

        // Conecta el servicio con el ContentControl de MainWindow
        // DEBE llamarse UNA SOLA VEZ al inicio en el constructor de MainWindow
        // Parámetro: el ContentControl donde se mostrarán las vistas
        public void Inicializar(ContentControl contenedor)
        {
            _contenedorVistas = contenedor;
        }

        // ═══════════════════════════════════════════════════════════════
        // MÉTODO: NAVEGAR A UNA NUEVA VISTA
        // ═══════════════════════════════════════════════════════════════

        // Cambia la vista actual por una nueva
        // Parámetros:
        //   - nuevaVista: El UserControl que quieres mostrar
        //   - guardarEnHistorial: Si es true, guarda la vista actual para poder regresar
        public void NavegarA(UserControl nuevaVista, bool guardarEnHistorial = true)
        {

            // Verificar si la nueva vista es del mismo tipo que la actual
            // Para evitar agregar duplicados al historial
            bool esMismoTipo = _contenedorVistas.Content?.GetType() == nuevaVista.GetType();

            // Si se debe guardar en historial Y hay una vista actual
            // Verifica que el contenido actual sea un UserControl válido
            if (guardarEnHistorial && !esMismoTipo && _contenedorVistas.Content is UserControl vistaActual)
            {
                // Guarda la vista actual en la pila de historial
                // Push = agregar al tope de la pila
                _historial.Push(vistaActual);
            }

            // Cambia el contenido del ContentControl a la nueva vista
            // Esto hace que se muestre en la ventana
            _contenedorVistas.Content = nuevaVista;
        }



        // ═══════════════════════════════════════════════════════════════
        // MÉTODO: REGRESAR A LA VISTA ANTERIOR
        // ═══════════════════════════════════════════════════════════════

        // Regresa a la vista anterior guardada en el historial
        public void Regresar()
        {
            // Verifica que haya al menos una vista en el historial
            if (_historial.Count > 0)
            {
                // Saca (Pop) la vista anterior de la pila y la muestra
                // Pop = sacar y devolver el elemento del tope de la pila
                _contenedorVistas.Content = _historial.Pop();


            }
        }

       

    }
}
