using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Domain.Common;
using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities
{
    public class User : BaseEntity
    {
        /// Nombre completo del usuario
        public string FullName { get; set; } = string.Empty;

        /// Email único del usuario (usado para login)
        public string Email { get; set; } = string.Empty;

        /// Hash de la contraseña (nunca se almacena en texto plano)
        public string PasswordHash { get; set; } = string.Empty;

        /// Rol del usuario en el sistema
        public UserRole Role { get; set; } = UserRole.User;

        /// URL o path del avatar del usuario
        
        public string? AvatarUrl { get; set; }

        // Navegación: Proyectos creados por este usuario
        public ICollection<Project> CreatedProjects { get; set; } = new List<Project>();

        // Navegación: Proyectos en los que participa como miembro
        public ICollection<Project> ProjectMemberships { get; set; } = new List<Project>();

        // Navegación: Tareas asignadas a este usuario
        public ICollection<ProjectTask> AssignedTasks { get; set; } = new List<ProjectTask>();

        // Navegación: Comentarios creados por este usuario
        public ICollection<TaskComment> Comments { get; set; } = new List<TaskComment>();

    }
}
