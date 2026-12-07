using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SIGE.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Reflection.Emit;

namespace SIGE.Data;

public partial class SigeDbContext : DbContext
{
    public SigeDbContext(DbContextOptions<SigeDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<asignaciones_mantenimiento> asignaciones_mantenimientos { get; set; }

    public virtual DbSet<configuracion_gastos_comune> configuracion_gastos_comunes { get; set; }

    public virtual DbSet<contrato> contratos { get; set; }

    public virtual DbSet<contrato_usuario> contrato_usuarios { get; set; }

    public virtual DbSet<cuotas_alquiler> cuotas_alquilers { get; set; }

    public virtual DbSet<documento> documentos { get; set; }

    public virtual DbSet<gastos_reale> gastos_reales { get; set; }

    public virtual DbSet<historial_accione> historial_acciones { get; set; }

    public virtual DbSet<mascota> mascotas { get; set; }

    public virtual DbSet<notificacione> notificaciones { get; set; }

    public virtual DbSet<obligaciones_gastos_comune> obligaciones_gastos_comunes { get; set; }

    public virtual DbSet<pago> pagos { get; set; }

    public virtual DbSet<proveedore> proveedores { get; set; }

    public virtual DbSet<solicitudes_mantenimiento> solicitudes_mantenimientos { get; set; }

    public virtual DbSet<unidade> unidades { get; set; }

    public virtual DbSet<usuario> usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<asignaciones_mantenimiento>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("asignaciones_mantenimiento");

            entity.HasIndex(e => e.administrador_id, "fk_asignacion_administrador");

            entity.HasIndex(e => e.proveedor_id, "fk_asignacion_proveedor");

            entity.HasIndex(e => e.solicitud_id, "fk_asignacion_solicitud");

            entity.Property(e => e.costo)
                .HasPrecision(12)
                .HasDefaultValueSql("'0.00'");
            entity.Property(e => e.estado)
                .HasDefaultValueSql("'ASIGNADA'")
                .HasColumnType("enum('ASIGNADA','EN_PROCESO','COMPLETADA','CANCELADA')");
            entity.Property(e => e.factura_archivo).HasMaxLength(255);
            entity.Property(e => e.fecha_asignacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.fecha_fin).HasColumnType("date");
            entity.Property(e => e.fecha_inicio).HasColumnType("date");
            entity.Property(e => e.resultado).HasColumnType("text");

            entity.HasOne(d => d.administrador).WithMany(p => p.asignaciones_mantenimientos)
                .HasForeignKey(d => d.administrador_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_asignacion_administrador");

            entity.HasOne(d => d.proveedor).WithMany(p => p.asignaciones_mantenimientos)
                .HasForeignKey(d => d.proveedor_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_asignacion_proveedor");

            entity.HasOne(d => d.solicitud).WithMany(p => p.asignaciones_mantenimientos)
                .HasForeignKey(d => d.solicitud_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_asignacion_solicitud");
        });

        modelBuilder.Entity<configuracion_gastos_comune>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.administrador_id, "fk_configuracion_administrador");

            entity.HasIndex(e => e.periodo, "uq_configuracion_periodo").IsUnique();

            entity.Property(e => e.fecha_creacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.fecha_vencimiento).HasColumnType("date");
            entity.Property(e => e.monto_mensual).HasPrecision(12);
            entity.Property(e => e.periodo).HasColumnType("date");

            entity.HasOne(d => d.administrador).WithMany(p => p.configuracion_gastos_comunes)
                .HasForeignKey(d => d.administrador_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_configuracion_administrador");
        });

        modelBuilder.Entity<contrato>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.unidad_id, "fk_contrato_unidad");

            entity.HasIndex(e => e.unidad_activa_id, "uq_unidad_contrato_activo").IsUnique();
            entity.Property(e => e.unidad_activa_id)
    .ValueGeneratedOnAddOrUpdate();

            entity.Property(e => e.alquiler_mensual).HasPrecision(12);
            entity.Property(e => e.estado)
                .HasDefaultValueSql("'BORRADOR'")
                .HasColumnType("enum('BORRADOR','ACTIVO','VENCIDO','RESCINDIDO')");
            entity.Property(e => e.fecha_creacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.fecha_fin).HasColumnType("date");
            entity.Property(e => e.fecha_inicio).HasColumnType("date");
            entity.Property(e => e.tipo_garantia).HasMaxLength(50);

            entity.HasOne(d => d.unidad).WithMany(p => p.contratos)
                .HasForeignKey(d => d.unidad_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_contrato_unidad");
        });

        modelBuilder.Entity<contrato_usuario>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.usuario_id, "fk_cu_usuario");

            entity.HasIndex(e => new { e.contrato_id, e.usuario_id }, "uq_contrato_usuario").IsUnique();

            entity.HasOne(d => d.contrato).WithMany(p => p.contrato_usuarios)
                .HasForeignKey(d => d.contrato_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_cu_contrato");

            entity.HasOne(d => d.usuario).WithMany(p => p.contrato_usuarios)
                .HasForeignKey(d => d.usuario_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_cu_usuario");
        });

        modelBuilder.Entity<cuotas_alquiler>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("cuotas_alquiler");

            entity.HasIndex(e => new { e.contrato_id, e.periodo }, "uq_contrato_periodo").IsUnique();

            entity.Property(e => e.estado)
                .HasDefaultValueSql("'PENDIENTE'")
                .HasColumnType("enum('PENDIENTE','PARCIAL','PAGADA','VENCIDA')");
            entity.Property(e => e.fecha_creacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.fecha_vencimiento).HasColumnType("date");
            entity.Property(e => e.monto).HasPrecision(12);
            entity.Property(e => e.periodo).HasColumnType("date");

            entity.HasOne(d => d.contrato).WithMany(p => p.cuotas_alquilers)
                .HasForeignKey(d => d.contrato_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_cuota_contrato");
        });

        modelBuilder.Entity<documento>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.contrato_id, "fk_documento_contrato");

            entity.Property(e => e.descripcion).HasColumnType("text");
            entity.Property(e => e.fecha_carga)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.nombre_archivo).HasMaxLength(255);
            entity.Property(e => e.ruta_archivo).HasMaxLength(500);
            entity.Property(e => e.tipo).HasColumnType("enum('CONTRATO','GARANTIA','RENOVACION','RESCISION','OTRO')");

            entity.HasOne(d => d.contrato).WithMany(p => p.documentos)
                .HasForeignKey(d => d.contrato_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_documento_contrato");
        });

        modelBuilder.Entity<gastos_reale>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.administrador_id, "fk_gasto_administrador");

            entity.HasIndex(e => e.proveedor_id, "fk_gasto_proveedor");

            entity.Property(e => e.categoria).HasMaxLength(100);
            entity.Property(e => e.comprobante_archivo).HasMaxLength(255);
            entity.Property(e => e.descripcion).HasColumnType("text");
            entity.Property(e => e.fecha_gasto).HasColumnType("date");
            entity.Property(e => e.fecha_registro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.monto).HasPrecision(12);
            entity.Property(e => e.periodo).HasColumnType("date");

            entity.HasOne(d => d.administrador).WithMany(p => p.gastos_reales)
                .HasForeignKey(d => d.administrador_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_gasto_administrador");

            entity.HasOne(d => d.proveedor).WithMany(p => p.gastos_reales)
                .HasForeignKey(d => d.proveedor_id)
                .HasConstraintName("fk_gasto_proveedor");
        });

        modelBuilder.Entity<historial_accione>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.usuario_id, "fk_historial_usuario");

            entity.Property(e => e.accion).HasColumnType("enum('CREACION','MODIFICACION','ELIMINACION','APROBACION','RECHAZO','CAMBIO_ESTADO')");
            entity.Property(e => e.descripcion).HasColumnType("text");
            entity.Property(e => e.entidad).HasMaxLength(100);
            entity.Property(e => e.fecha_accion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.usuario).WithMany(p => p.historial_acciones)
                .HasForeignKey(d => d.usuario_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_historial_usuario");
        });

        modelBuilder.Entity<mascota>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.unidad_id, "fk_mascota_unidad");

            entity.HasIndex(e => e.usuario_id, "fk_mascota_usuario");

            entity.Property(e => e.activa).HasDefaultValueSql("'1'");
            entity.Property(e => e.especie).HasMaxLength(50);
            entity.Property(e => e.fecha_registro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.nombre).HasMaxLength(100);
            entity.Property(e => e.observaciones).HasColumnType("text");
            entity.Property(e => e.raza).HasMaxLength(100);

            entity.HasOne(d => d.unidad).WithMany(p => p.mascota)
                .HasForeignKey(d => d.unidad_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_mascota_unidad");

            entity.HasOne(d => d.usuario).WithMany(p => p.mascota)
                .HasForeignKey(d => d.usuario_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_mascota_usuario");
        });

        modelBuilder.Entity<notificacione>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.usuario_id, "fk_notificacion_usuario");

            entity.Property(e => e.fecha_creacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.fecha_lectura).HasColumnType("datetime");
            entity.Property(e => e.leida).HasDefaultValueSql("'0'");
            entity.Property(e => e.mensaje).HasColumnType("text");
            entity.Property(e => e.tipo).HasColumnType("enum('PAGO','VENCIMIENTO','MANTENIMIENTO','CONTRATO','GENERAL')");
            entity.Property(e => e.titulo).HasMaxLength(150);

            entity.HasOne(d => d.usuario).WithMany(p => p.notificaciones)
                .HasForeignKey(d => d.usuario_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_notificacion_usuario");
        });

        modelBuilder.Entity<obligaciones_gastos_comune>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.configuracion_id, "fk_obligacion_configuracion");

            entity.HasIndex(e => new { e.unidad_id, e.periodo }, "uq_unidad_periodo").IsUnique();

            entity.Property(e => e.estado)
                .HasDefaultValueSql("'PENDIENTE'")
                .HasColumnType("enum('PENDIENTE','PARCIAL','PAGADA','VENCIDA')");
            entity.Property(e => e.fecha_creacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.fecha_vencimiento).HasColumnType("date");
            entity.Property(e => e.monto).HasPrecision(12);
            entity.Property(e => e.periodo).HasColumnType("date");

            entity.HasOne(d => d.configuracion).WithMany(p => p.obligaciones_gastos_comunes)
                .HasForeignKey(d => d.configuracion_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_obligacion_configuracion");

            entity.HasOne(d => d.unidad).WithMany(p => p.obligaciones_gastos_comunes)
                .HasForeignKey(d => d.unidad_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_gastos_unidad");
        });

        modelBuilder.Entity<pago>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.administrador_id, "fk_pago_administrador");

            entity.HasIndex(e => e.cuota_alquiler_id, "fk_pago_cuota");

            entity.HasIndex(e => e.gasto_comun_id, "fk_pago_gasto");

            entity.HasIndex(e => e.usuario_id, "fk_pago_usuario");

            entity.Property(e => e.comprobante_archivo).HasMaxLength(255);
            entity.Property(e => e.estado)
                .HasDefaultValueSql("'REPORTADO'")
                .HasColumnType("enum('REPORTADO','EN_REVISION','APROBADO','RECHAZADO')");
            entity.Property(e => e.fecha_pago).HasColumnType("date");
            entity.Property(e => e.fecha_registro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.fecha_revision).HasColumnType("datetime");
            entity.Property(e => e.monto).HasPrecision(12);
            entity.Property(e => e.motivo_rechazo).HasMaxLength(500);

            entity.HasOne(d => d.administrador).WithMany(p => p.pagoadministradors)
                .HasForeignKey(d => d.administrador_id)
                .HasConstraintName("fk_pago_administrador");

            entity.HasOne(d => d.cuota_alquiler).WithMany(p => p.pagos)
                .HasForeignKey(d => d.cuota_alquiler_id)
                .HasConstraintName("fk_pago_cuota");

            entity.HasOne(d => d.gasto_comun).WithMany(p => p.pagos)
                .HasForeignKey(d => d.gasto_comun_id)
                .HasConstraintName("fk_pago_gasto");

            entity.HasOne(d => d.usuario).WithMany(p => p.pagousuarios)
                .HasForeignKey(d => d.usuario_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_pago_usuario");
        });

        modelBuilder.Entity<proveedore>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.Property(e => e.activo).HasDefaultValueSql("'1'");
            entity.Property(e => e.direccion).HasMaxLength(255);
            entity.Property(e => e.email).HasMaxLength(150);
            entity.Property(e => e.fecha_registro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.nombre).HasMaxLength(150);
            entity.Property(e => e.observaciones).HasColumnType("text");
            entity.Property(e => e.rubro).HasMaxLength(100);
            entity.Property(e => e.telefono).HasMaxLength(30);
        });

        modelBuilder.Entity<solicitudes_mantenimiento>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("solicitudes_mantenimiento");

            entity.HasIndex(e => e.unidad_id, "fk_mantenimiento_unidad");

            entity.HasIndex(e => e.usuario_id, "fk_mantenimiento_usuario");

            entity.Property(e => e.categoria).HasMaxLength(100);
            entity.Property(e => e.descripcion).HasColumnType("text");
            entity.Property(e => e.estado)
                .HasDefaultValueSql("'PENDIENTE'")
                .HasColumnType("enum('PENDIENTE','ASIGNADA','EN_PROCESO','COMPLETADA','CANCELADA')");
            entity.Property(e => e.fecha_resolucion).HasColumnType("datetime");
            entity.Property(e => e.fecha_solicitud)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.prioridad)
                .HasDefaultValueSql("'MEDIA'")
                .HasColumnType("enum('BAJA','MEDIA','ALTA')");
            entity.Property(e => e.ubicacion).HasColumnType("enum('UNIDAD','AREA_COMUN')");

            entity.HasOne(d => d.unidad).WithMany(p => p.solicitudes_mantenimientos)
                .HasForeignKey(d => d.unidad_id)
                .HasConstraintName("fk_mantenimiento_unidad");

            entity.HasOne(d => d.usuario).WithMany(p => p.solicitudes_mantenimientos)
                .HasForeignKey(d => d.usuario_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_mantenimiento_usuario");
        });

        modelBuilder.Entity<unidade>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.numero, "numero").IsUnique();

            entity.Property(e => e.activa).HasDefaultValueSql("'1'");
            entity.Property(e => e.descripcion).HasMaxLength(255);
            entity.Property(e => e.numero).HasMaxLength(20);
            entity.Property(e => e.tipo).HasColumnType("enum('APARTAMENTO','LOCAL')");
        });

        modelBuilder.Entity<usuario>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.email, "email").IsUnique();

            entity.Property(e => e.activo).HasDefaultValueSql("'1'");
            entity.Property(e => e.apellido).HasMaxLength(100);
            entity.Property(e => e.email).HasMaxLength(150);
            entity.Property(e => e.fecha_creacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.nombre).HasMaxLength(100);
            entity.Property(e => e.password_hash).HasMaxLength(255);
            entity.Property(e => e.rol).HasColumnType("enum('ADMIN','INQUILINO')");
            entity.Property(e => e.telefono).HasMaxLength(30);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
