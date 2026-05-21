using System;
using System.Linq;
using ReminderNotebook.Models;
using ReminderNotebook.Services.Interfaces;

namespace ReminderNotebook.Services;

public class StatisticsService : IStatisticsService
{
    private readonly INoteService _noteService;

    public StatisticsService(INoteService noteService)
    {
        _noteService = noteService;
    }

    public StatisticsResult GetStatistics()
    {
        var notes = _noteService.GetAllNotes().ToList();
        var total = notes.Count;

       
        var completed = notes.Count(IsNoteCompleted);
        var pending = total - completed;
        
       
        var percentage = total > 0 ? (double)completed / total * 100 : 0;

        return new StatisticsResult(total, completed, pending, percentage);
    }

   
    private bool IsNoteCompleted(Note note)
    {
        if (note.Status == NoteStatus.Archived)
            return true;

        if (note.Status == NoteStatus.Active)
        {
          
            return note.Reminders.Any() && note.Reminders.All(r => r.IsTriggered);
        }

        return false;
    }
}

// Нотатка вважається виконаною якщо:
// — вона архівована, АБО
// — вона активна і всі її нагадування вже спрацювали
private static bool IsCompleted(Note note) =>
    note.Status == NoteStatus.Archived ||
    (note.Status == NoteStatus.Active &&
     note.Reminders.Any() &&
     note.Reminders.All(r => r.IsTriggered));
