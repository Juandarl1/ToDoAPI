using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManager.Domain.Entities;

namespace TaskManager.Infrastructure.Data.Configurations
{

    /// Configuración de la entidad User usando Fluent API.
    /// Define estructura de tabla, relaciones, índices y restricciones
    public class ProjectConfiguration : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            builder.ToTable("Projects");

            builder.HasKey(p => p.Id);

            // Propiedades
            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.Description)
                .HasMaxLength(1000);

            builder.Property(p => p.Status)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(p => p.StartDate);

            builder.Property(p => p.EndDate);

            builder.Property(p => p.CreatedById)
                .IsRequired();

            // Propiedades de auditoría
            builder.Property(p => p.CreatedAt)
                .IsRequired();

            builder.Property(p => p.CreatedBy)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.UpdatedAt);

            builder.Property(p => p.UpdatedBy)
                .HasMaxLength(100);

            builder.Property(p => p.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            // Índices
            builder.HasIndex(p => p.Status)
                .HasDatabaseName("IX_Projects_Status");

            builder.HasIndex(p => p.CreatedById)
                .HasDatabaseName("IX_Projects_CreatedById");

            builder.HasIndex(p => p.IsActive)
                .HasDatabaseName("IX_Projects_IsActive");

            // Relaciones

            // Un proyecto pertenece a un usuario creador (N:1)
            // Esta relación ya está configurada desde UserConfiguration
            // pero la definimos aquí también para claridad
            builder.HasOne(p => p.Creator)
                .WithMany(u => u.CreatedProjects)
                .HasForeignKey(p => p.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            // Un proyecto tiene muchas tareas (1:N)
            builder.HasMany(p => p.Tasks)
                .WithOne(t => t.Project)
                .HasForeignKey(t => t.ProjectId)
                .OnDelete(DeleteBehavior.Cascade); // Si se elimina el proyecto, se eliminan sus tareas

            // Relación N:M con Users (miembros del proyecto)
            // Ya configurada en UserConfiguration
        }
    }
}
