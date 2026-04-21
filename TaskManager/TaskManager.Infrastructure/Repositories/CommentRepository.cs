using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using TaskManager.Infrastructure.Data;

namespace TaskManager.Infrastructure.Repositories
{
    public class CommentRepository : GenericRepository<TaskComment>, ICommentRepository
    {
        public CommentRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<TaskComment>> GetByTaskIdAsync(Guid taskId)
        {
            return await _dbSet
                .Where(c => c.TaskId == taskId && c.IsActive)
                .Include(c => c.User)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskComment>> GetByUserIdAsync(Guid userId)
        {
            return await _dbSet
                .Where(c => c.UserId == userId && c.IsActive)
                .Include(c => c.Task)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }
    }
}
