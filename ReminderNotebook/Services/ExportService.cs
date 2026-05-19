using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using ReminderNotebook.Models;
using ReminderNotebook.Services.Interfaces;

namespace ReminderNotebook.Services;

public class ExportService : IExportService
{
    private readonly INoteService _noteService;
    private readonly ICategoryService _categoryService;

    public ExportService(INoteService noteService, ICategoryService categoryService)
    {
        _noteService = noteService;
        _categoryService = categoryService;
    }

    public async Task<bool> ExportToJsonAsync(string filePath)
    {
        try
        {
            var exportData = CreateExportData();

            var options = CreateJsonOptions();

            string json = JsonSerializer.Serialize(exportData, options);
            await File.WriteAllTextAsync(filePath, json, Encoding.UTF8);

            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Export error: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> ExportToCsvAsync(string filePath)
    {
        try
        {
            var notes = _noteService.GetAllNotes().ToList();
            var csvContent = BuildCsvContent(notes);

            await File.WriteAllTextAsync(filePath, csvContent, Encoding.UTF8);
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"CSV Export error: {ex.Message}");
            return false;
        }
    }

    private object CreateExportData()
    {
        return new
        {
            ExportDate = DateTime.Now,
            AppVersion = "1.0.0",
            Categories = _categoryService.GetAllCategories().ToList(),
            Notes = _noteService.GetAllNotes().ToList()
        };
    }

    private static JsonSerializerOptions CreateJsonOptions()
    {
        return new JsonSerializerOptions
        {
            WriteIndented = true,
            ReferenceHandler = ReferenceHandler.IgnoreCycles,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
    }

    private string BuildCsvContent(List<Note> notes)
    {
        var csv = new StringBuilder();

        AppendCsvHeader(csv);

        foreach (var note in notes)
        {
            csv.AppendLine(CreateCsvRow(note));
        }

        return csv.ToString();
    }

    private static void AppendCsvHeader(StringBuilder csv)
    {
        csv.AppendLine(
            "Id;Title;Category;Status;CreatedAt;UpdatedAt;ContentPreview");
    }

    private string CreateCsvRow(Note note)
    {
        var categoryName = note.Category?.Name ?? "None";

        var title = EscapeCsvField(note.Title);
        var category = EscapeCsvField(categoryName);
        var content = EscapeCsvField(note.Content);

        return
            $"{note.Id};{title};{category};{note.Status};" +
            $"{note.CreatedAt:o};{note.UpdatedAt:o};{content}";
    }

    private static string EscapeCsvField(string field)
    {
        if (string.IsNullOrEmpty(field))
            return string.Empty;

        bool requiresEscaping =
            field.Contains(";") ||
            field.Contains("\"") ||
            field.Contains("\n") ||
            field.Contains("\r");

        if (!requiresEscaping)
            return field;

        return $"\"{field.Replace("\"", "\"\"")}\"";
    }
}