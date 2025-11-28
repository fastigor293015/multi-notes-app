using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MultiNotesApp.Models;

namespace MultiNotesApp.Services
{
    public interface IAuthService
    {
        Task<(User user, string ErrorMessage)> LoginAsync(string login, string password);
        Task<(bool Success, string ErrorMessage)> RegisterAsync(string login, string password);
    }
}
