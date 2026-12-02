using System;
using System.Collections.Generic;

namespace AgendaContactos
{
  
    /// Agenda implementada con una lista simplemente enlazada.
    /// Solo se ocupa de manejar los nodos (insertar, borrar y recorrer);
    /// mostrar los datos le corresponde a otra clase.
 
    public class ListaEnlazadaAgenda : IAgenda
    {
        private Nodo _cabeza; // primer nodo; es null cuando no hay contactos

        /// Inserta un contacto en la última posición. Costo O(n)
        public void AgregarAlFinal(Contacto contacto)
        {
            if (contacto == null)
                throw new ArgumentNullException(nameof(contacto));

            var nuevo = new Nodo(contacto);

            // Si no hay elementos, el nodo nuevo se convierte en el primero.
            if (_cabeza == null)
            {
                _cabeza = nuevo;
                return;
            }

            // En otro caso, se avanza hasta el último nodo y se le engancha el nuevo.
            var actual = _cabeza;
            while (actual.Siguiente != null)
                actual = actual.Siguiente;

            actual.Siguiente = nuevo;
        }

    
        /// Borra el primer contacto con ese nombre (sin importar mayúsculas
        /// o minúsculas). Retorna true si lo borró y false si no lo halló. Costo O(n).
       
        public bool EliminarPorNombre(string nombre)
        {
            if (_cabeza == null)
                return false;

            // Si coincide el primer nodo, basta con mover la cabeza al siguiente.
            if (CoincideNombre(_cabeza.Dato, nombre))
            {
                _cabeza = _cabeza.Siguiente;
                return true;
            }

            // Para el resto, se mira el nodo que sigue al actual; así, al
            // encontrarlo, se puede puentear y dejarlo fuera de la cadena.
            var anterior = _cabeza;
            while (anterior.Siguiente != null)
            {
                if (CoincideNombre(anterior.Siguiente.Dato, nombre))
                {
                    anterior.Siguiente = anterior.Siguiente.Siguiente;
                    return true;
                }
                anterior = anterior.Siguiente;
            }

            return false; // ningún contacto tenía ese nombre
        }

        /// Recorre la cadena de nodos y entrega cada contacto en orden. Costo O(n)
        public IEnumerable<Contacto> ObtenerTodos()
        {
            var actual = _cabeza;
            while (actual != null)
            {
                yield return actual.Dato;
                actual = actual.Siguiente;
            }
        }

        // Compara nombres ignorando diferencias de mayúsculas y minúsculas.
        private static bool CoincideNombre(Contacto contacto, string nombre)
        {
            return string.Equals(contacto.Nombre, nombre,
                                 StringComparison.OrdinalIgnoreCase);
        }
    }
}