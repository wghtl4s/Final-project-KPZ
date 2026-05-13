using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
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
            var notes = _noteService.GetAllNotes().ToList();
            var categories = _categoryService.GetAllCategories().ToList();

            var exportData = new
            {
                ExportDate = DateTime.Now,
                AppVersion = "1.0.0",
                Categories = categories,
                Notes = notes
            };

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                ReferenceHandler = ReferenceHandler.IgnoreCycles,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            string json = JsonSerializer.Serialize(exportData, options);
            await File.WriteAllTextAsync(filePath, json, Encoding.UTF8);

            return true;
        }
        catch (Exception ex)
        {
            // У реальному проекті тут мав би бути логгер
            System.Diagnostics.Debug.WriteLine($"Export error: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> ExportToCsvAsync(string filePath)
    {
        try
        {
            var notes = _noteService.GetAllNotes().ToList();
            var csv = new StringBuilder();

            // Header
            csv.AppendLine("Id;Title;Category;Status;CreatedAt;UpdatedAt;ContentPreview");

            foreach (var note in notes)
            {
                var categoryName = note.Category?.Name ?? "None";
                var contentPreview = note.Content.Length > 50 
                    ? note.Content.Substring(0, 50).Replace("\n", " ").Replace(";", ",") 
                    : note.Content.Replace("\n", " ").Replace(";", ",");

                csv.AppendLine($"{note.Id};{note.Title};{categoryName};{note.Status};{note.CreatedAt:o};{note.UpdatedAt:o};{contentPreview}");
            }

            await File.WriteAllTextAsync(filePath, csv.ToString(), Encoding.UTF8);
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"CSV Export error: {ex.Message}");
            return false;
        }
    }
}
