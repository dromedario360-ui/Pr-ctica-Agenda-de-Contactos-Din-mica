namespace AgendaContactos
{
   
    /// Representa a una persona de la agenda.
    /// Su única tarea es almacenar los datos de contacto: nombre,
    /// teléfono y correo. No se encarga de listas ni de mostrar nada.
  
    public class Contacto
    {
        public string Nombre { get; }
        public string Telefono { get; }
        public string Correo { get; }

        public Contacto(string nombre, string telefono, string correo)
        {
            Nombre = nombre;
            Telefono = telefono;
            Correo = correo;
        }

        public override string ToString()
        {
            return Nombre + " | " + Telefono + " | " + Correo;
        }
    }
}