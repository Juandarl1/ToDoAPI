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
    public class ProjectTaskConfiguration: IEntityTypeConfiguration<ProjectTask>
    {
        public void Configure(EntityTypeBuilder<ProjectTask> builder)
        {
            builder.ToTable("Tasks");

            builder.HasKey(t => t.Id);

            // Propiedades
            builder.Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(300);

            builder.Property(t => t.Description)
                .HasMaxLength(2000);

            builder.Property(t => t.Status)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(t => t.Priority)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(t => t.StartDate);

            builder.Property(t => t.DueDate);

            builder.Property(t => t.CompletedDate);

            builder.Property(t => t.EstimatedHours)
                .HasColumnType("decimal(5,2)"); // Hasta 999.99 horas

            builder.Property(t => t.ActualHours)
                .HasColumnType("decimal(5,2)");

            builder.Property(t => t.ProjectId)
                .IsRequired();

            builder.Property(t => t.AssignedToId); // Nullable

            // Propiedades de auditoría 
            builder.Property(t => t.CreatedAt)
                .IsRequired();

            builder.Property(t => t.CreatedBy)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(t => t.UpdatedAt);

            builder.Property(t => t.UpdatedBy)
                .HasMaxLength(100);

            builder.Property(t => t.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            // Índices para optimización de consultas 
            builder.HasIndex(t => t.Status)
                .HasDatabaseName("IX_Tasks_Status");

            builder.HasIndex(t => t.Priority)
                .HasDatabaseName("IX_Tasks_Priority");

            builder.HasIndex(t => t.ProjectId)
                .HasDatabaseName("IX_Tasks_ProjectId");

            builder.HasIndex(t => t.AssignedToId)
                .HasDatabaseName("IX_Tasks_AssignedToId");

            builder.HasIndex(t => t.DueDate)
                .HasDatabaseName("IX_Tasks_DueDate");

            builder.HasIndex(t => t.IsActive)
                .HasDatabaseName("IX_Tasks_IsActive");

            // Relaciones

            // Una tarea pertenece a un proyecto (N:1)
            builder.HasOne(t => t.Project)
                .WithMany(p => p.Tasks)
                .HasForeignKey(t => t.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // Una tarea puede estar asignada a un usuario (N:1, opcional)
            builder.HasOne(t => t.AssignedTo)
                .WithMany(u => u.AssignedTasks)
                .HasForeignKey(t => t.AssignedToId)
                .OnDelete(DeleteBehavior.SetNull);

            // Una tarea tiene muchos comentarios (1:N)
            builder.HasMany(t => t.Comments)
                .WithOne(c => c.Task)
                .HasForeignKey(c => c.TaskId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
