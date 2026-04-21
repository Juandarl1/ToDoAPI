using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Domain.Entities;

namespace TaskManager.Domain.Interfaces
{

    /// Repositorio específico para la entidad User.
    /// Hereda operaciones básicas y agrega métodos específicos de usuarios
    public interface IUserRepository : IGenericRepository<User>

    {
        Task<User?> GetByEmailAsync(string email);
        Task<bool> EmailExistsAsync(string email);
    }
}

