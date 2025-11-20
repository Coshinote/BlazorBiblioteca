namespace BlazorBiblioteca.Shared
{
    public class Libro
    {
        public int Id { get; set; }
        public string NombreLibro { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public int NumPaginas { get; set; }
        public DateTime FechaPublicacion { get; set; }
    }
}