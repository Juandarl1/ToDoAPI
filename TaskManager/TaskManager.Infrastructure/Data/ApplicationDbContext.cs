using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using System.Reflection;

namespace TaskManager.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

        // DbSets - Representan las tablas en la base de datos
        public DbSet<User> Users => Set<User>();
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<ProjectTask> Tasks => Set<ProjectTask>();
        public DbSet<TaskComment> TaskComments => Set<TaskComment>();

        public Task<ProjectTask?> ProjectTasks { get; internal set; }

        /// <summary>
        /// Configuración del modelo usando Fluent API
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Aplica todas las configuraciones de entidades del assembly actual
            // Esto buscará todas las clases que implementen IEntityTypeConfiguration<T>
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // Configuración global: Conversión de enums a int en la BD
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType.IsEnum)
                    {
                        property.SetColumnType("int");
                    }
                }
            }
        }

        /// <summary>
        /// Intercepta el guardado para manejar automáticamente auditoría
        /// </summary>
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Aquí podríamos agregar lógica automática de auditoría
            // Por ahora, delega al método base
            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
