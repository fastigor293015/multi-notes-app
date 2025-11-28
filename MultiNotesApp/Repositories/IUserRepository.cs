using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MultiNotesApp.Models;

namespace MultiNotesApp.Repositories
{
    public interface IUserRepository
    {
        Task<User> GetByLoginAsync(string login);
        Task<User> GetByIdAsync(int id);
        Task AddAsync(User user);
        Task<bool> ExistsAsync(string login);

        Task<List<User>> GetAllAsync();
    }
}
