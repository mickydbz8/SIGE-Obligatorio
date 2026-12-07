using System.ComponentModel.DataAnnotations;

namespace SIGE.Models;

public class NuevoUsuarioForm
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100)]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "El apellido es obligatorio")]
    [StringLength(100)]
    public string Apellido { get; set; } = "";

    [Required(ErrorMessage = "El email es obligatorio")]
    [EmailAddress(ErrorMessage = "Ingresá un email válido")]
    [StringLength(150)]
    public string Email { get; set; } = "";

    [StringLength(30)]
    public string? Telefono { get; set; }

    [Required]
    public string Rol { get; set; } = "INQUILINO";

    [Required(ErrorMessage = "La contraseña es obligatoria")]
    [MinLength(8, ErrorMessage = "Debe tener al menos 8 caracteres")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Debés confirmar la contraseña")]
    [Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden")]
    public string ConfirmarPassword { get; set; } = "";
}
