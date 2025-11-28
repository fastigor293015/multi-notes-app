using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MultiNotesApp.Enums;

namespace MultiNotesApp.Models
{
    public class Note
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public NoteStatus Status { get; set; }
        public int CreatedById { get; set; }
        public User CreatedBy { get; set; }
        public int AssignedToId { get; set; }
        public User AssignedTo { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public override string ToString()
        {
            return $"Id: {Id}, Title: {Title}, Content: {Content}, Status: {Status}, " +
                   $"CreatedById: {CreatedById}, AssignedToId: {AssignedToId}, " +
                   $"CreatedAt: {CreatedAt:yyyy-MM-dd HH:mm:ss}, UpdatedAt: {UpdatedAt:yyyy-MM-dd HH:mm:ss}";
        }
    }
}
