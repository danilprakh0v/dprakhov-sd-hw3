/*
 * Проект: AntiPlagiarismSystem
 * Файл: IFileStorageService.cs
 * Расположение: AntiPlagiarism.FileStoring/Interfaces/
 * Назначение: Интерфейс для работы с файловой системой.
 * ============================================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.12.2025
 */

namespace AntiPlagiarism.FileStoring.Interfaces;

/// <summary>
/// Определяет контракт для сервиса хранения файлов.
/// </summary>
public interface IFileStorageService
{
    /// <summary>
    /// Сохраняет файл на диск.
    /// </summary>
    Task<string> SaveFileAsync(IFormFile file);
    
    /// <summary>
    /// Возвращает поток для чтения файла.
    /// </summary>
    Task<Stream> GetFileStreamAsync(string path);
}
