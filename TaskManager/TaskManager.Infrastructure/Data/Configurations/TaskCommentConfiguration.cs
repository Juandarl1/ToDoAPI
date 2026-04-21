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
    internal class TaskCommentConfiguration : IEntityTypeConfiguration<TaskComment>
    {
        public void Configure(EntityTypeBuilder<TaskComment> builder)
        {
            builder.ToTable("TaskComments");

            builder.HasKey(c => c.Id);

            // Propiedades
            builder.Property(c => c.Content)
                .IsRequired()
                .HasMaxLength(2000);

            builder.Property(c => c.TaskId)
                .IsRequired();

            builder.Property(c => c.UserId)
                .IsRequired();

            // Propiedades de auditoría
            builder.Property(c => c.CreatedAt)
                .IsRequired();

            builder.Property(c => c.CreatedBy)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.UpdatedAt);

            builder.Property(c => c.UpdatedBy)
                .HasMaxLength(100);

            builder.Property(c => c.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            // Índices
            builder.HasIndex(c => c.TaskId)
                .HasDatabaseName("IX_TaskComments_TaskId");

            builder.HasIndex(c => c.UserId)
                .HasDatabaseName("IX_TaskComments_UserId");

            builder.HasIndex(c => c.CreatedAt)
                .HasDatabaseName("IX_TaskComments_CreatedAt");

            builder.HasIndex(c => c.IsActive)
                .HasDatabaseName("IX_TaskComments_IsActive");

            // Relaciones

            // Un comentario pertenece a una tarea (N:1)
            builder.HasOne(c => c.Task)
                .WithMany(t => t.Comments)
                .HasForeignKey(c => c.TaskId)
                .OnDelete(DeleteBehavior.Cascade);

            // Un comentario pertenece a un usuario (N:1)
            builder.HasOne(c => c.User)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
