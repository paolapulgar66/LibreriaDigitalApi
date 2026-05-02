namespace LibreriaDigitalApi.Models;

public class Book
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public int AnioPublicacion { get; set; }
    public string? ImagenPortada { get; set; } // Opcional
    public int Calificacion { get; set; } // De 1 a 5 estrellas
    public string Resena { get; set; } = string.Empty;
}