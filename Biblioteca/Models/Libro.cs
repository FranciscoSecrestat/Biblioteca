namespace Biblioteca.Models
{
    public class Libro
    {
        public int Id { get; set; }
        public string? Titulo { get; set; }
        public int AutorId { get; set; }
        public int EditorialId { get; set; }
        public int GeneroId { get; set; }
        public int UbicacionId { get; set; }
        public int CopiasDisponibles { get; set; }

        public Author? Autor { get; set; }
        public Editorial? Editorial { get; set; }
        public Genero? Genero { get; set; }
        public Ubicacion? Ubicacion { get; set; }
    }
}