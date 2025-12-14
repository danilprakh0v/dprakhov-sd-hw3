/*
 * Проект: AntiPlagiarismSystem
 * Файл: StoredFile.cs
 * Расположение: AntiPlagiarism.FileStoring/Models/
 * Назначение: Доменная модель файла (Entity).
 * ============================================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.12.2025
 */

using System.ComponentModel.DataAnnotations;

namespace AntiPlagiarism.FileStoring.Models;

/// <summary>
/// Сущность файла в БД.
/// </summary>
public class StoredFile
{
    [Key]
    public Guid Id { get; set; }
    
    [Required]
    public string FileName { get; set; } = null!;
    
    public string StoredPath { get; set; } = null!;
    
    public DateTime UploadedAt { get; set; }
    
    public long SizeBytes { get; set; }
}

