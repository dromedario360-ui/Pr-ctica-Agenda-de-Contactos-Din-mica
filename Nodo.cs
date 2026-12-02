namespace AgendaContactos
{
    
    /// Eslabón de la lista simplemente enlazada.
    /// Solo guarda un contacto y apunta al nodo que viene después.

    public class Nodo
    {
        public Contacto Dato { get; }
        public Nodo Siguiente { get; set; }

        public Nodo(Contacto dato)
        {
            Dato = dato;
            Siguiente = null; // recién creado, todavía no tiene nodo posterior
        }
    }
}