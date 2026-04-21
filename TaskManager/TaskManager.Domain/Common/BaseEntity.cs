using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManager.Domain.Common;

/// Clase base para todas las entidades del dominio.
/// Implementa propiedades comunes de auditoría y identificación.

public abstract class BaseEntity
{
    /// Identificador único de la entidad
    public Guid Id { get; set; }

    /// Fecha y hora de creación del registro
    public DateTime CreatedAt { get; set; }

    /// Usuario que creó el registro
    public string CreatedBy { get; set; } = string.Empty;

    /// Fecha y hora de la última modificación
    public DateTime? UpdatedAt { get; set; }

    /// Usuario que realizó la última modificación
    public string? UpdatedBy { get; set; }

    /// Indica si el registro está activo (soft delete)
    public bool IsActive { get; set; } = true;
}