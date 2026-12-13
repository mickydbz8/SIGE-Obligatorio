using Microsoft.AspNetCore.Identity;
using SIGE.Api.Interfaces;
using SIGE.Api.Models;
using SIGE.Models;

namespace SIGE.Services;

public class UsuariosService
{
    private readonly IUsuarioRepository _repository;

    public UsuariosService(IUsuarioRepository repository)
    {
        _repository = repository;
    }

    // Obtener todos los usuarios
    public async Task<List<UsuarioListadoDto>> ObtenerTodosAsync()
    {
        var usuarios = await _repository.GetAllAsync();

        return usuarios
            .OrderBy(u => u.apellido)
            .ThenBy(u => u.nombre)
            .Select(u => new UsuarioListadoDto(
                u.id,
                u.nombre,
                u.apellido,
                u.email,
                u.telefono,
                u.rol,
                u.activo
            ))
            .ToList();
    }

    // Obtener un usuario por ID
    public async Task<UsuarioListadoDto?> ObtenerPorIdAsync(int id)
    {
        var usuario = await _repository.GetByIdAsync(id);

        if (usuario == null)
        {
            return null;
        }

        return new UsuarioListadoDto(
            usuario.id,
            usuario.nombre,
            usuario.apellido,
            usuario.email,
            usuario.telefono,
            usuario.rol,
            usuario.activo
        );
    }


    public async Task<string> ActualizarAsync(
        int id,
        UsuarioActualizarDto datos)
    {
        var usuario = await _repository.GetByIdAsync(id);

        if (usuario == null)
        {
            return "NO_ENCONTRADO";
        }

        var email = datos.Email.Trim();

        if (await _repository.EmailExistsAsync(email, id))
        {
            return "EMAIL_DUPLICADO";
        }

        usuario.nombre = datos.Nombre.Trim();
        usuario.apellido = datos.Apellido.Trim();
        usuario.email = email;
        usuario.telefono = datos.Telefono?.Trim();

        await _repository.UpdateAsync(usuario);

        return "OK";
    }


    public async Task<(string Estado, UsuarioListadoDto? Usuario)>
        CrearAsync(UsuarioCrearDto datos)
    {
        var nombre = datos.Nombre.Trim();
        var apellido = datos.Apellido.Trim();
        var email = datos.Email.Trim();

        if (string.IsNullOrWhiteSpace(nombre) ||
            string.IsNullOrWhiteSpace(apellido) ||
            string.IsNullOrWhiteSpace(email))
        {
            return ("DATOS_INVALIDOS", null);
        }

        if (await _repository.EmailExistsAsync(email))
        {
            return ("EMAIL_DUPLICADO", null);
        }

        var nuevo = new usuario
        {
            nombre = nombre,
            apellido = apellido,
            email = email,
            telefono = datos.Telefono?.Trim(),
            rol = "INQUILINO",
            activo = true,
            fecha_creacion = DateTime.UtcNow
        };

        var hasher = new PasswordHasher<usuario>();

        nuevo.password_hash = hasher.HashPassword(
            nuevo,
            datos.Password
        );

        await _repository.AddAsync(nuevo);

        var respuesta = new UsuarioListadoDto(
            nuevo.id,
            nuevo.nombre,
            nuevo.apellido,
            nuevo.email,
            nuevo.telefono,
            nuevo.rol,
            nuevo.activo
        );

        return ("OK", respuesta);
    }



    // Activar o desactivar un usuario
    public async Task<string> CambiarEstadoAsync(
        int id, bool nuevoEstado)
    {
        var usuario = await _repository.GetByIdAsync(id);

        if (usuario == null)
        {
            return "NO_ENCONTRADO";
        }

        // Si ya tiene ese estado, no hacemos cambios
        if (usuario.activo == nuevoEstado)
        {
            return "SIN_CAMBIOS";
        }

        // Si queremos desactivar, comprobamos contratos
        if (!nuevoEstado)
        {
            bool tieneContrato =
                await _repository.TieneContratoActivoAsync(id);

            if (tieneContrato)
            {
                return "CONTRATO_ACTIVO";
            }
        }

        usuario.activo = nuevoEstado;

        await _repository.UpdateAsync(usuario);

        return "OK";
    }


}

// DTO para devolver datos de usuarios
public record UsuarioListadoDto(
    int Id,
    string Nombre,
    string Apellido,
    string Email,
    string? Telefono,
    string? Rol,
    bool? Activo
);
