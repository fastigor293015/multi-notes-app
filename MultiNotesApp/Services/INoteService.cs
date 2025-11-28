using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MultiNotesApp.Models;

namespace MultiNotesApp.Services
{
    public interface INoteService
    {
        Task CreateAsync(string title, string content, int createdById, int assignedToId);
        Task UpdateAsync(int id, string title, string content, string status, int assignedToId, int userId);
        Task SoftDeleteAsync(int id, int userId);
        Task<List<Note>> GetByUserAsync(int userId, bool isCreator);
        Task<List<NoteHistory>> GetHistoryAsync(int noteId, int userId);
    }
}
