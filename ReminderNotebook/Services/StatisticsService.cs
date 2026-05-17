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
    if (total == 0)
        return new StatisticsResult(0, 0, 0, 0);

    var completed = notes.Count(IsCompleted);
    var pending    = total - completed;
    var percentage = (double)completed / total * 100;

    return new StatisticsResult(total, completed, pending, percentage);
}

// Нотатка вважається виконаною якщо:
// — вона архівована, АБО
// — вона активна і всі її нагадування вже спрацювали
private static bool IsCompleted(Note note) =>
    note.Status == NoteStatus.Archived ||
    (note.Status == NoteStatus.Active &&
     note.Reminders.Any() &&
     note.Reminders.All(r => r.IsTriggered));
