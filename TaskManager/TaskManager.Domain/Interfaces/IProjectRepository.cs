using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Interfaces
{
    public interface IProjectRepository : IGenericRepository<Project>
    {
        Task<IEnumerable<Project>> GetByStatusAsync(ProjectStatus status);
        Task<IEnumerable<Project>> GetByCreatorIdAsync(Guid creatorId);
        Task<IEnumerable<Project>> GetProjectsByMemberIdAsync(Guid memberId);
        Task AddMemberToProjectAsync(Guid projectId, Guid userId);
        Task RemoveMemberFromProjectAsync(Guid projectId, Guid userId);

    }
}
