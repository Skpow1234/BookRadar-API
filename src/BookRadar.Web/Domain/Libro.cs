namespace BookRadar.Web.Domain;

public class Libro
{
    public required string Titulo { get; set; }
    public int? AnioPublicacion { get; set; }
    public string? Editorial { get; set; }
}


