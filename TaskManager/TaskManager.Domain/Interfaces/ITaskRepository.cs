using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Interfaces
{
    public interface ITaskRepository : IGenericRepository<ProjectTask>
    {
        Task<IEnumerable<ProjectTask>> GetByProjectIdAsync(Guid projectId);
        Task<IEnumerable<ProjectTask>> GetByAssignedUserIdAsync(Guid userId);
        Task<IEnumerable<ProjectTask>> GetByStatusAsync(System.Threading.Tasks.TaskStatus status);
        Task<IEnumerable<ProjectTask>> GetByPriorityAsync(TaskPriority priority);
        Task<IEnumerable<ProjectTask>> GetOverdueTasksAsync();
    }
}
