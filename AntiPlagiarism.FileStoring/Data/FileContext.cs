/*
 * Проект: AntiPlagiarismSystem
 * Файл: FileContext.cs
 * Расположение: AntiPlagiarism.FileStoring/Data/
 * Назначение: Контекст базы данных EF Core.
 * ============================================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.12.2025
 */

using AntiPlagiarism.FileStoring.Models;
using Microsoft.EntityFrameworkCore;

namespace AntiPlagiarism.FileStoring.Data;

/// <summary>
/// Контекст БД для хранения метаданных файлов.
/// </summary>
public sealed class FileContext : DbContext
{
    public DbSet<StoredFile> Files { get; set; }

    public FileContext(DbContextOptions<FileContext> options) : base(options)
    {
        Database.EnsureCreated();
    }
}

