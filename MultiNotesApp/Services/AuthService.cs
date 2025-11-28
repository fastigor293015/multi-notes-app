using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MultiNotesApp.Models;
using MultiNotesApp.Repositories;
using MultiNotesApp.Validators;

namespace MultiNotesApp.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<(User user, string ErrorMessage)> LoginAsync(string login, string password)
        {
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
                return (null, "Логин и пароль не могут быть пустыми.");

            var user = await _userRepository.GetByLoginAsync(login);
            if (user == null)
                return (null, "Неверный логин или пароль.");
            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                return (null, "Неверный логин или пароль.");

            return (user, null);
        }

        public async Task<(bool Success, string ErrorMessage)> RegisterAsync(string login, string password)
        {
            try
            {
                AuthValidator.ValidateLogin(login);
                AuthValidator.ValidatePassword(password);

                if (await _userRepository.ExistsAsync(login))
                    return (false, "Логин уже занят.");

                var user = new User
                {
                    Login = login,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
                };
                await _userRepository.AddAsync(user);
                return (true, null);
            }
            catch (ArgumentException ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
