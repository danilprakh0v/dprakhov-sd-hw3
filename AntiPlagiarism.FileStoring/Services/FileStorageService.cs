/*
 * Проект: AntiPlagiarismSystem
 * Файл: FileStorageService.cs
 * Расположение: AntiPlagiarism.FileStoring/Services/
 * Назначение: Реализация сохранения файлов на диск.
 * ============================================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.12.2025
 */

using AntiPlagiarism.FileStoring.Interfaces;

namespace AntiPlagiarism.FileStoring.Services;

/// <summary>
/// Сервис для работы с локальной файловой системой.
/// </summary>
public class FileStorageService : IFileStorageService
{
    private readonly string _storagePath;

    public FileStorageService(IConfiguration configuration)
    {
        _storagePath = configuration["StoragePath"] ?? "uploads";
        if (!Directory.Exists(_storagePath))
        {
            Directory.CreateDirectory(_storagePath);
        }
    }

    /// <inheritdoc />
    public async Task<string> SaveFileAsync(IFormFile file)
    {
        var fileName = $"{Guid.NewGuid()}_{file.FileName}";
        var fullPath = Path.Combine(_storagePath, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return fullPath;
    }

    /// <inheritdoc />
    public Task<Stream> GetFileStreamAsync(string path)
    {
        return !File.Exists(path) ? throw new FileNotFoundException("Файл не найден на диске", path) : Task.FromResult<Stream>(new FileStream(path, FileMode.Open, FileAccess.Read));
    }
}

