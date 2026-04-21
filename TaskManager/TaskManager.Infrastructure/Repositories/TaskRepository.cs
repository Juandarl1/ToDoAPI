using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;
using TaskManager.Infrastructure.Data;

namespace TaskManager.Infrastructure.Repositories
{
    public class TaskRepository : GenericRepository<ProjectTask>, ITaskRepository
    {
        public TaskRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ProjectTask>> GetByProjectIdAsync(Guid projectId)
        {
            return await _dbSet
                .Where(t => t.ProjectId == projectId && t.IsActive)
                .Include(t => t.AssignedTo)
                .OrderByDescending(t => t.Priority)
                .ThenBy(t => t.DueDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<ProjectTask>> GetByAssignedUserIdAsync(Guid userId)
        {
            return await _dbSet
                .Where(t => t.AssignedToId == userId && t.IsActive)
                .Include(t => t.Project)
                .OrderByDescending(t => t.Priority)
                .ThenBy(t => t.DueDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<ProjectTask>> GetByStatusAsync(Domain.Enums.TaskStatus status)
        {
            return await _dbSet
                .Where(t => t.Status == status && t.IsActive)
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .ToListAsync();
        }

        public async Task<IEnumerable<ProjectTask>> GetByPriorityAsync(TaskPriority priority)
        {
            return await _dbSet
                .Where(t => t.Priority == priority && t.IsActive)
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .ToListAsync();
        }

        public async Task<IEnumerable<ProjectTask>> GetOverdueTasksAsync()
        {
            var today = DateTime.UtcNow.Date;

            return await _dbSet
                .Where(t => t.DueDate < today
                    && t.Status != Domain.Enums.TaskStatus.Completed
                    && t.Status != Domain.Enums.TaskStatus.Cancelled
                    && t.IsActive)
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .OrderBy(t => t.DueDate)
                .ToListAsync();
        }

        public Task<IEnumerable<ProjectTask>> GetByStatusAsync(System.Threading.Tasks.TaskStatus status)
        {
            throw new NotImplementedException();
        }
    }
}
