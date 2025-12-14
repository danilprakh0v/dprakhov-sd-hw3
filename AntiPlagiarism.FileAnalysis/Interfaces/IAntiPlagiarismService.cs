/*
 * Проект: AntiPlagiarismSystem
 * Файл: IAntiPlagiarismService.cs
 * Расположение: AntiPlagiarism.FileAnalysis/Interfaces/
 * Назначение: Интерфейс алгоритма проверки плагиата.
 * ============================================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.12.2025
 */

using AntiPlagiarism.Shared.Models;

namespace AntiPlagiarism.FileAnalysis.Interfaces;

/// <summary>
/// Определяет контракт для сервиса проверки на плагиат.
/// </summary>
public interface IAntiPlagiarismService
{
    /// <summary>
    /// Выполняет анализ файла и возвращает результат проверки.
    /// </summary>
    Task<AnalysisResult> AnalyzeAsync(Guid fileId);
}
