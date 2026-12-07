using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;

namespace SIGE.Models;

public partial class usuario
{
    public int id { get; set; }

    public string nombre { get; set; } = null!;

    public string apellido { get; set; } = null!;

    public string email { get; set; } = null!;

    public string password_hash { get; set; } = null!;

    public string? telefono { get; set; }

    public string rol { get; set; } = null!;

    public bool? activo { get; set; }

    public DateTime? fecha_creacion { get; set; }

    public virtual ICollection<asignaciones_mantenimiento> asignaciones_mantenimientos { get; set; } = new List<asignaciones_mantenimiento>();

    public virtual ICollection<configuracion_gastos_comune> configuracion_gastos_comunes { get; set; } = new List<configuracion_gastos_comune>();

    public virtual ICollection<contrato_usuario> contrato_usuarios { get; set; } = new List<contrato_usuario>();

    public virtual ICollection<gastos_reale> gastos_reales { get; set; } = new List<gastos_reale>();

    public virtual ICollection<historial_accione> historial_acciones { get; set; } = new List<historial_accione>();

    public virtual ICollection<mascota> mascota { get; set; } = new List<mascota>();

    public virtual ICollection<notificacione> notificaciones { get; set; } = new List<notificacione>();

    public virtual ICollection<pago> pagoadministradors { get; set; } = new List<pago>();

    public virtual ICollection<pago> pagousuarios { get; set; } = new List<pago>();

    public virtual ICollection<solicitudes_mantenimiento> solicitudes_mantenimientos { get; set; } = new List<solicitudes_mantenimiento>();
}
