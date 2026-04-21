using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManager.Domain.Enums
{
    public enum TaskStatus
    {
        Pending = 1,      // Explícitamente 1
        InProgress = 2,   // Explícitamente 2
        InReview = 3,     // Explícitamente 3
        Completed = 4,     // Explícitamente 4
        Cancelled = 5      // Explícitamente 5
    }
}

