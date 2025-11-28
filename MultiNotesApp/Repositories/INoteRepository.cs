using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MultiNotesApp.Models;

namespace MultiNotesApp.Repositories
{
    public interface INoteRepository
    {
        Task<Note> GetByIdAsync(int id);
        Task AddAsync(Note note);
        Task UpdateAsync(Note note);
        Task<List<Note>> GetByUserAsync(int userId, bool isCreator);
        Task<List<NoteHistory>> GetHistoryAsync(int noteId, int userId);
        Task AddHistoryAsync(NoteHistory history);
    }
}
