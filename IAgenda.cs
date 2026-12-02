using System.Collections.Generic;

namespace AgendaContactos
{
    
    /// Define qué operaciones ofrece una agenda (inversión de dependencias).
    /// El código que la utilice se apoya en esta interfaz y no en una
    /// implementación concreta.
  
    public interface IAgenda
    {
        void AgregarAlFinal(Contacto contacto);
        bool EliminarPorNombre(string nombre);
        IEnumerable<Contacto> ObtenerTodos();
    }
}