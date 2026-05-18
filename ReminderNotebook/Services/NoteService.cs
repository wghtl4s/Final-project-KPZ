using System;
using System.Collections.Generic;
using System.Linq;
using ReminderNotebook.Factories;
using ReminderNotebook.Models;
using ReminderNotebook.Repositories.Interfaces;
using ReminderNotebook.Services.Interfaces;

namespace ReminderNotebook.Services;

public class NoteService : INoteService
{
    private readonly INoteRepository _noteRepository;
    private readonly IReminderRepository _reminderRepository;

    public NoteService(INoteRepository noteRepository, IReminderRepository reminderRepository)
    {
        _noteRepository = noteRepository;
        _reminderRepository = reminderRepository;
    }
    private IEnumerable<Note> ProcessAndLoadReminders(IEnumerable<Note> notes)
    {
        var notesList = notes.ToList();

        LoadRemindersForNotes(notesList);

        return notesList;
    }

    public IEnumerable<Note> GetAllNotes() =>
        ProcessAndLoadReminders(_noteRepository.GetAll());

    public IEnumerable<Note> GetNotesByCategory(int categoryId) =>
        ProcessAndLoadReminders(_noteRepository.GetByCategory(categoryId));

    public IEnumerable<Note> SearchNotes(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return GetAllNotes();

        return ProcessAndLoadReminders(_noteRepository.Search(query));
    }

    public Note? GetNoteById(int id)
    {
        var note = _noteRepository.GetById(id);
        if (note is null) return null;

        note.Reminders = _reminderRepository.GetByNoteId(id).ToList();
        return note;
    }

    public Note CreateNote(string title, string content, int? categoryId = null)
    {
        var note = NoteFactory.Create(title, content, categoryId);
        note.Id = _noteRepository.Add(note);
        return note;
    }

    public void UpdateNote(Note note)
    {
        note.UpdatedAt = DateTime.Now;
        _noteRepository.Update(note);
    }

    public void ArchiveNote(int id) =>
        _noteRepository.ChangeStatus(id, NoteStatus.Archived);

    public void DeleteNote(int id) =>
        _noteRepository.ChangeStatus(id, NoteStatus.Deleted);

    private void LoadRemindersForNotes(IEnumerable<Note> notes)
    {
        foreach (var note in notes)
            note.Reminders = _reminderRepository.GetByNoteId(note.Id).ToList();
    }
}
