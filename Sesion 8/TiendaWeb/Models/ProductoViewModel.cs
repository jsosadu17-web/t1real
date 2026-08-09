using System.ComponentModel.DataAnnotations;

namespace TiendaWeb.Models;

public class ProductoViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [Display(Name = "Nombre del producto")]
    public string Nombre { get; set; } = string.Empty;

    [Range(0.01, 100000, ErrorMessage = "El precio debe ser mayor a 0")]
    public decimal Precio { get; set; }
}
