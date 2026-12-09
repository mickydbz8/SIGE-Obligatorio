using System.ComponentModel.DataAnnotations;

namespace SIGE.Api.Models;

public class UsuarioCrearDto
{
    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = "";

    [Required]
    [StringLength(100)]
    public string Apellido { get; set; } = "";

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = "";

    [StringLength(30)]
    public string? Telefono { get; set; }

    public string Rol { get; set; } = "INQUILINO";

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = "";
}
