namespace net.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public List<Pelicula> Peliculas { get; set; } = new List<Pelicula>();
    }

    public class Pelicula
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public int Año { get; set; }
    }

    public class PeliculaSugerida
    {
        public string? Titulo { get; set; }
        public string? Categoria { get; set; }
        public int Año { get; set; }
    }
}
