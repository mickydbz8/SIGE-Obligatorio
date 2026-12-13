using System.ComponentModel.DataAnnotations;

namespace SIGE.Api.Models;

public class UsuarioActualizarDto
{
    [Required]
    public string Nombre { get; set; } = "";

    [Required]
    public string Apellido { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    public string? Telefono { get; set; }
}
