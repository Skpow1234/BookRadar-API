using System.ComponentModel.DataAnnotations;

namespace BookRadar.Web.ViewModels;

public class BuscarAutorInput
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Autor { get; set; } = string.Empty;
}


