using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiNotesApp.Validators
{
    public static class AuthValidator
    {
        public static void ValidateLogin(string login)
        {
            if (string.IsNullOrEmpty(login))
                throw new ArgumentException("Логин не может быть пустым.");
            if (login.Length < 5 || login.Length > 20)
                throw new ArgumentException("Логин должен содержать от 5 до 20 символов.");
            if (!login.All(c => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9')))
                throw new ArgumentException("Логин должен содержать только латинские буквы и цифры.");
        }

        public static void ValidatePassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Пароль не может быть пустым.");
            if (password.Length < 12 || password.Length > 20)
                throw new ArgumentException("Пароль должен содержать от 12 до 20 символов.");
            if (!password.Any(char.IsUpper))
                throw new ArgumentException("Пароль должен содержать хотя бы одну заглавную букву.");
            if (!password.Any(char.IsLower))
                throw new ArgumentException("Пароль должен содержать хотя бы одну строчную букву.");
            if (!password.Any(char.IsDigit))
                throw new ArgumentException("Пароль должен содержать хотя бы одну цифру.");
            if (!password.Any(ch => "!@#$%^&*()".Contains(ch)))
                throw new ArgumentException("Пароль должен содержать хотя бы один специальный символ (!@#$%^&*()).");
        }
    }
}
