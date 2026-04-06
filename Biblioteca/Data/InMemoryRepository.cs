using Biblioteca.Models;

namespace Biblioteca.Data
{
    public static class InMemoryRepository
    {
        public static List<Author> Autores { get; } = new List<Author>
        {
            new Author{ Id = 1, Nombre = "J.K. Rowling" },
            new Author{ Id = 2, Nombre = "George Orwell" },
            new Author{ Id = 3, Nombre = "Gabriel García Márquez" }
        };

        public static List<Editorial> Editoriales { get; } = new List<Editorial>
        {
            new Editorial{ Id = 1, Nombre = "Penguin" },
            new Editorial{ Id = 2, Nombre = "Planeta" }
        };

        public static List<Genero> Generos { get; } = new List<Genero>
        {
            new Genero{ Id = 1, Nombre = "Ficción" },
            new Genero{ Id = 2, Nombre = "Ciencia" }
        };

        public static List<Ubicacion> Ubicaciones { get; } = new List<Ubicacion>
        {
            new Ubicacion{ Id = 1, Nombre = "Estantería A" },
            new Ubicacion{ Id = 2, Nombre = "Estantería B" }
        };

        public static List<Libro> Libros { get; } = new List<Libro>
        {
            new Libro{ Id = 1, Titulo = "1984", AutorId = 2, EditorialId = 1, GeneroId = 1, UbicacionId = 1, CopiasDisponibles = 3 },
            new Libro{ Id = 2, Titulo = "Cien Años de Soledad", AutorId = 3, EditorialId = 2, GeneroId = 1, UbicacionId = 2, CopiasDisponibles = 2 }
        };
    }
}
