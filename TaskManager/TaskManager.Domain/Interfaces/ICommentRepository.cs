using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Domain.Entities;

namespace TaskManager.Domain.Interfaces
{
    public interface ICommentRepository:IGenericRepository<TaskComment>
    {
        Task<IEnumerable<TaskComment>> GetByTaskIdAsync(Guid taskId);
        Task<IEnumerable<TaskComment>> GetByUserIdAsync(Guid userId);
    }
}
