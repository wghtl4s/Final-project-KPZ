namespace ReminderNotebook.Services.Interfaces;

public interface IExportService
{
    /// <summary>
    /// Експортує всі дані (нотатки, категорії та нагадування) у JSON файл.
    /// </summary>
    /// <param name="filePath">Шлях до файлу для збереження.</param>
    /// <returns>True, якщо експорт пройшов успішно.</returns>
    Task<bool> ExportToJsonAsync(string filePath);

    /// <summary>
    /// Експортує дані у форматі CSV (тільки основна інформація про нотатки).
    /// </summary>
    /// <param name="filePath">Шлях до файлу.</param>
    /// <returns>True, якщо експорт пройшов успішно.</returns>
    Task<bool> ExportToCsvAsync(string filePath);
}
