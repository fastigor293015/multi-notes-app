using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiNotesApp.Validators
{
    public static class NoteValidator
    {
        public static void ValidateNote(string title, string content)
        {
            if (string.IsNullOrEmpty(title))
                throw new ArgumentException("Заголовок не может быть пустым.");
            if (title.Length > 100)
                throw new ArgumentException("Заголовок не должен превышать 100 символов.");
            if (string.IsNullOrEmpty(content))
                throw new ArgumentException("Содержимое не может быть пустым.");
            if (content.Length > 1000)
                throw new ArgumentException("Содержимое не должно превышать 1000 символов.");
        }
    }
}
