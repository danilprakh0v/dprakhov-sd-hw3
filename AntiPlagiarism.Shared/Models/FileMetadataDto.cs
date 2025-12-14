/*
 * Проект: AntiPlagiarismSystem
 * Файл: FileMetadataDto.cs
 * Расположение: AntiPlagiarism.Shared/Models/
 * Назначение: DTO с метаданными файла.
 * ============================================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.12.2025
 */

namespace AntiPlagiarism.Shared.Models;

/// <summary>
/// Метаданные загруженного файла.
/// </summary>
public record FileMetadataDto(Guid Id, string FileName, DateTime UploadedAt, long SizeBytes);

