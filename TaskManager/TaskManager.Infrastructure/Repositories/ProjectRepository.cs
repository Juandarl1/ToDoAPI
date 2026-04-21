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
    public class ProjectRepository : GenericRepository<Project>, IProjectRepository
    {
        public ProjectRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Project>> GetByStatusAsync(ProjectStatus status)
        {
            return await _dbSet
                .Where(p => p.Status == status && p.IsActive)
                .Include(p => p.Creator)
                .Include(p => p.Members)
                .ToListAsync();
        }

        public async Task<IEnumerable<Project>> GetByCreatorIdAsync(Guid creatorId)
        {
            return await _dbSet
                .Where(p => p.CreatedById == creatorId && p.IsActive)
                .Include(p => p.Members)
                .ToListAsync();
        }

        public async Task<IEnumerable<Project>> GetProjectsByMemberIdAsync(Guid memberId)
        {
            return await _dbSet
                .Where(p => p.Members.Any(m => m.Id == memberId) && p.IsActive)
                .Include(p => p.Creator)
                .ToListAsync();
        }

        public async Task AddMemberToProjectAsync(Guid projectId, Guid userId)
        {
            var project = await _dbSet
                .Include(p => p.Members)
                .FirstOrDefaultAsync(p => p.Id == projectId);

            var user = await _context.Users.FindAsync(userId);

            if (project != null && user != null)
            {
                if (!project.Members.Any(m => m.Id == userId))
                {
                    project.Members.Add(user);
                    await _context.SaveChangesAsync();
                }
            }
        }

        public async Task RemoveMemberFromProjectAsync(Guid projectId, Guid userId)
        {
            var project = await _dbSet
                .Include(p => p.Members)
                .FirstOrDefaultAsync(p => p.Id == projectId);

            if (project != null)
            {
                var member = project.Members.FirstOrDefault(m => m.Id == userId);
                if (member != null)
                {
                    project.Members.Remove(member);
                    await _context.SaveChangesAsync();
                }
            }
        }
    }
}
