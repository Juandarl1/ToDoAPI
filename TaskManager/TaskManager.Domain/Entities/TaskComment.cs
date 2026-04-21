using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Domain.Common;

namespace TaskManager.Domain.Entities
{
    public class TaskComment: BaseEntity
    {
        /// Contenido del comentario
        
        public string Content { get; set; } = string.Empty;

        /// ID de la tarea a la que pertenece este comentario
        public Guid TaskId { get; set; }

        /// ID del usuario que creó el comentario
        public Guid UserId { get; set; }

        // Navegación: Tarea a la que pertenece este comentario (N:1)
        public ProjectTask Task { get; set; } = null!;

        // Navegación: Usuario que creó el comentario (N:1)
        public User User { get; set; } = null!;
    }
}
