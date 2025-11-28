using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MultiNotesApp.Enums;

namespace MultiNotesApp.Models
{
    public class NoteHistory
    {
        [Key]
        public int Id { get; set; }
        public int NoteId { get; set; }
        public Note Note { get; set; }
        public NoteAction Action { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public string OldData { get; set; }
        public string NewData { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
