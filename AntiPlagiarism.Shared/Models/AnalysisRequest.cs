/*
 * Проект: AntiPlagiarismSystem
 * Файл: AnalysisRequest.cs
 * Расположение: AntiPlagiarism.Shared/Models/
 * Назначение: DTO запроса на анализ файла.
 * ============================================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.12.2025
 */

namespace AntiPlagiarism.Shared.Models;

/// <summary>
/// Запрос на проверку файла.
/// Содержит ID проверяемого файла.
/// </summary>
public record AnalysisRequest(Guid FileId);
