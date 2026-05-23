using System;

namespace NotesManagerApp
{
    public class Note
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public DateTime ReminderDate { get; set; }
        public string Priority { get; set; } = "Средний";
        public bool IsCompleted { get; set; }
        public string Content { get; set; } = "";
    }
}