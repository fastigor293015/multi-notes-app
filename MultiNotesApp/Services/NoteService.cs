using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using MultiNotesApp.Enums;
using MultiNotesApp.Models;
using MultiNotesApp.Repositories;
using MultiNotesApp.Validators;

namespace MultiNotesApp.Services
{
    public class NoteService : INoteService
    {
        private readonly INoteRepository _noteRepository;
        private readonly IUserRepository _userRepository;

        public NoteService(INoteRepository noteRepository, IUserRepository userRepository)
        {
            _noteRepository = noteRepository;
            _userRepository = userRepository;
        }

        public async Task CreateAsync(string title, string content, int createdById, int assignedToId)
        {
            if (string.IsNullOrWhiteSpace(title) || title.Length > 100)
                throw new ArgumentException("Заголовок должен быть от 1 до 100 символов.");
            if (string.IsNullOrWhiteSpace(content) || content.Length > 1000)
                throw new ArgumentException("Содержимое должно быть от 1 до 1000 символов.");

            var note = new Note
            {
                Title = title,
                Content = content,
                Status = NoteStatus.InProgress,
                CreatedById = createdById,
                AssignedToId = assignedToId,
                CreatedAt = DateTime.UtcNow, 
                UpdatedAt = DateTime.UtcNow
            };

            await _noteRepository.AddAsync(note);

            var history = new NoteHistory
            {
                NoteId = note.Id,
                Action = NoteAction.creation,
                UserId = createdById,
                OldData = null, 
                NewData = note.ToString(),
                Timestamp = DateTime.UtcNow 
            };
            await _noteRepository.AddHistoryAsync(history);
        }

        public async Task UpdateAsync(int noteId, string title, string content, string status, int assignedToId, int userId)
        {
            var note = await _noteRepository.GetByIdAsync(noteId);
            if (note == null)
                throw new ArgumentException("Заметка не найдена.");

            if (string.IsNullOrWhiteSpace(title) || title.Length > 100)
                throw new ArgumentException("Заголовок должен быть от 1 до 100 символов.");
            if (string.IsNullOrWhiteSpace(content) || content.Length > 1000)
                throw new ArgumentException("Содержимое должно быть от 1 до 1000 символов.");

            var oldData = note.ToString();
            note.Title = title;
            note.Content = content;
            note.Status = Enum.Parse<NoteStatus>(status);
            note.AssignedToId = assignedToId;

            note.CreatedAt = DateTime.SpecifyKind(note.CreatedAt, DateTimeKind.Utc);
            note.UpdatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);

            await _noteRepository.UpdateAsync(note);

            var history = new NoteHistory
            {
                NoteId = note.Id,
                Action = NoteAction.editing,
                UserId = userId,
                OldData = oldData,
                NewData = note.ToString(),
                Timestamp = DateTime.UtcNow 
            };
            await _noteRepository.AddHistoryAsync(history);
        }

        public async Task SoftDeleteAsync(int noteId, int userId)
        {
            var note = await _noteRepository.GetByIdAsync(noteId);
            if (note == null)
                throw new ArgumentException("Заметка не найдена.");

            if (note.CreatedById != userId)
                throw new ArgumentException("Удалить заметку может только её автор.");

            var oldData = JsonSerializer.Serialize(note);
            note.Status = NoteStatus.Deleted;

            note.CreatedAt = DateTime.SpecifyKind(note.CreatedAt, DateTimeKind.Utc);
            note.UpdatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);

            await _noteRepository.UpdateAsync(note);

            var history = new NoteHistory
            {
                NoteId = note.Id,
                Action = NoteAction.deletion,
                UserId = userId,
                OldData = oldData,
                NewData = JsonSerializer.Serialize(note),
                Timestamp = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc)
            };
            await _noteRepository.AddHistoryAsync(history);
        }

        public async Task<List<Note>> GetByUserAsync(int userId, bool isCreator)
        {
            return await _noteRepository.GetByUserAsync(userId, isCreator);
        }

        public async Task<List<NoteHistory>> GetHistoryAsync(int noteId, int userId)
        {
            var history = await _noteRepository.GetHistoryAsync(noteId, userId);
            if (history == null || !history.Any())
                throw new ArgumentException("История изменений для этой заметки недоступна или пользователь не имеет прав.");
            return history;
        }
    }
}
