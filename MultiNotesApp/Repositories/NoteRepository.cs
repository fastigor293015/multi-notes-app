using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MultiNotesApp.Data;
using MultiNotesApp.Enums;
using MultiNotesApp.Models;

namespace MultiNotesApp.Repositories
{
    public class NoteRepository : INoteRepository
    {
        private readonly AppDbContext _context;

        public NoteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Note> GetByIdAsync(int id)
        {
            return await _context.Notes
                .Include(n => n.CreatedBy)
                .Include(n => n.AssignedTo)
                .FirstOrDefaultAsync(n => n.Id == id);
        }

        public async Task AddAsync(Note note)
        {
            _context.Notes.Add(note);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Note note)
        {
            _context.Notes.Update(note);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Note>> GetByUserAsync(int userId, bool isCreator)
        {
            return await _context.Notes
                .Include(n => n.CreatedBy)
                .Include(n => n.AssignedTo)
                .Where(n => (isCreator ? n.CreatedById == userId : n.AssignedToId == userId) && n.Status != NoteStatus.Deleted)
                .ToListAsync();
        }

        public async Task<List<NoteHistory>> GetHistoryAsync(int noteId, int userId)
        {
            Console.WriteLine($"Получение истории для NoteId={noteId}, UserId={userId}");
            var historyQuery = _context.NoteHistory
                .Include(h => h.Note)
                .ThenInclude(n => n.CreatedBy)
                .Include(h => h.Note)
                .ThenInclude(n => n.AssignedTo)
                .Include(h => h.User)
                .Where(h => h.NoteId == noteId && (h.Note.CreatedById == userId || h.Note.AssignedToId == userId));

            var historyList = await historyQuery.ToListAsync();
            Console.WriteLine($"Найдено записей истории: {historyList.Count}");
            foreach (var history in historyList)
            {
                Console.WriteLine($"History Id={history.Id}, OldData={history.OldData}, NewData={history.NewData}");
            }
            return historyList;
        }

        public async Task AddHistoryAsync(NoteHistory history)
        {
            _context.NoteHistory.Add(history);
            await _context.SaveChangesAsync();
        }
    }
}
