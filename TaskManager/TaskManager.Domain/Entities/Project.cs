using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Domain.Common;
using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities
{
    public class Project : BaseEntity
    {
        /// <summary>
        /// Nombre del proyecto
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Descripción detallada del proyecto
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Estado actual del proyecto
        /// </summary>
        public ProjectStatus Status { get; set; } = ProjectStatus.Planned;

        /// <summary>
        /// Fecha de inicio planificada o real
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Fecha límite de finalización
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// ID del usuario que creó el proyecto
        /// </summary>
        public Guid CreatedById { get; set; }

        // Navegación: Usuario que creó este proyecto (1:N - un proyecto tiene un creador)
        public User Creator { get; set; } = null!;

        // Navegación: Miembros asignados al proyecto (N:M - muchos usuarios pueden estar en muchos proyectos)
        public ICollection<User> Members { get; set; } = new List<User>();

        // Navegación: Tareas asociadas a este proyecto (1:N - un proyecto tiene muchas tareas)
        public ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
    }
}

