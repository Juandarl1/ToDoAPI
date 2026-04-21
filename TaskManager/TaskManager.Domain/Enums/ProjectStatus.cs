using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManager.Domain.Enums
{
    public enum ProjectStatus
    {
        Planned = 1,
        Active = 2,
        OnHold = 3,
        Completed = 4,
        Cancelled = 5
    }
}
