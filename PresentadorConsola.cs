using System;
using System.Collections.Generic;
using System.Linq;

namespace AgendaContactos
{
    
    /// Se encarga únicamente de escribir información en la consola.
    /// Al estar separada de la lista, la forma de mostrar los datos puede
    /// cambiar (web, archivo, etc.) sin modificar la estructura.

    public class PresentadorConsola
    {
        public void MostrarContactos(IEnumerable<Contacto> contactos)
        {
            var lista = contactos.ToList();

            if (lista.Count == 0)
            {
                Console.WriteLine("  (la agenda está vacía)");
                return;
            }

            for (int i = 0; i < lista.Count; i++)
                Console.WriteLine("  " + (i + 1) + ". " + lista[i]);
        }

        public void MostrarMensaje(string mensaje)
        {
            Console.WriteLine(mensaje);
        }
    }
}