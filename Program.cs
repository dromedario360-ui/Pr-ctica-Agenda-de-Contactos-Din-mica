using System;
using System.Text;

namespace AgendaContactos
{
    
    /// Punto de entrada del programa: ejecuta una demostración que
    /// recorre los casos de prueba de la agenda.
 
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            IAgenda agenda = new ListaEnlazadaAgenda();
            var vista = new PresentadorConsola();

            vista.MostrarMensaje("=== 1. Agregar contactos al final ===");
            agenda.AgregarAlFinal(new Contacto("Sofía Martínez", "809-555-0111", "sofia@correo.com"));
            agenda.AgregarAlFinal(new Contacto("Andrés Castillo", "809-555-0222", "andres@correo.com"));
            agenda.AgregarAlFinal(new Contacto("Valentina Rojas", "809-555-0333", "valentina@correo.com"));
            agenda.AgregarAlFinal(new Contacto("Miguel Herrera", "809-555-0444", "miguel@correo.com"));
            vista.MostrarContactos(agenda.ObtenerTodos());

            vista.MostrarMensaje("\n=== 2. Eliminar un contacto del medio (Andrés Castillo) ===");
            vista.MostrarMensaje(agenda.EliminarPorNombre("Andrés Castillo") ? "  Eliminado." : "  No encontrado.");
            vista.MostrarContactos(agenda.ObtenerTodos());

            vista.MostrarMensaje("\n=== 3. Eliminar el primero (Sofía Martínez) ===");
            vista.MostrarMensaje(agenda.EliminarPorNombre("Sofía Martínez") ? "  Eliminado." : "  No encontrado.");
            vista.MostrarContactos(agenda.ObtenerTodos());

            vista.MostrarMensaje("\n=== 4. Eliminar un nombre inexistente (Roberto) ===");
            vista.MostrarMensaje(agenda.EliminarPorNombre("Roberto") ? "  Eliminado." : "  No encontrado.");
            vista.MostrarContactos(agenda.ObtenerTodos());

            vista.MostrarMensaje("\n=== 5. Eliminar el último (Miguel Herrera) ===");
            vista.MostrarMensaje(agenda.EliminarPorNombre("Miguel Herrera") ? "  Eliminado." : "  No encontrado.");
            vista.MostrarContactos(agenda.ObtenerTodos());

            vista.MostrarMensaje("\n=== 6. Eliminar el único restante (Valentina Rojas) y mostrar vacía ===");
            vista.MostrarMensaje(agenda.EliminarPorNombre("Valentina Rojas") ? "  Eliminado." : "  No encontrado.");
            vista.MostrarContactos(agenda.ObtenerTodos());
        }
    }
}