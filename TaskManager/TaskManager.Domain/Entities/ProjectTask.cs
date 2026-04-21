using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Domain.Common;
using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities;

/// Representa una tarea dentro de un proyecto
/// Nota: Se llama "ProjectTask" para evitar conflicto con System.Threading.Tasks.Task
public class ProjectTask : BaseEntity
{
    /// Título de la tarea
    public string Title { get; set; } = string.Empty;

    /// Descripción detallada de la tarea
    public string? Description { get; set; }

    /// Estado actual de la tarea
    public Enums.TaskStatus Status { get; set; } = Enums.TaskStatus.Pending;

    /// Nivel de prioridad de la tarea
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    /// Fecha de inicio de la tarea
    public DateTime? StartDate { get; set; }

    /// Fecha límite de entrega
    public DateTime? DueDate { get; set; }

    /// Fecha en que se completó la tarea
    public DateTime? CompletedDate { get; set; }

    /// Estimación de horas de trabajo
    public decimal? EstimatedHours { get; set; }

    /// Horas reales trabajadas
    public decimal? ActualHours { get; set; }

    /// ID del proyecto al que pertenece esta tarea
    public Guid ProjectId { get; set; }

    /// ID del usuario asignado a esta tarea (puede ser null si no está asignada)
    public Guid? AssignedToId { get; set; }

    // Navegación: Proyecto al que pertenece esta tarea (N:1)
    public Project Project { get; set; } = null!;

    // Navegación: Usuario asignado a esta tarea (N:1, opcional)
    public User? AssignedTo { get; set; }

    // Navegación: Comentarios de esta tarea (1:N)
    public ICollection<TaskComment> Comments { get; set; } = new List<TaskComment>();
}