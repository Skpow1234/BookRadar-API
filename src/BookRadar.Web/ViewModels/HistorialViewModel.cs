namespace BookRadar.Web.ViewModels;

public class HistorialViewModel
{
    public required string Autor { get; set; }
    public required string Titulo { get; set; }
    public int? AnioPublicacion { get; set; }
    public string? Editorial { get; set; }
    public DateTime FechaConsulta { get; set; }
}


