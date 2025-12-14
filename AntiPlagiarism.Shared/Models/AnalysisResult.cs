/*
 * Проект: AntiPlagiarismSystem
 * Файл: AnalysisResult.cs
 * Расположение: AntiPlagiarism.Shared/Models/
 * Назначение: DTO результата анализа файла на плагиат.
 * ============================================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.12.2025
 */

namespace AntiPlagiarism.Shared.Models;

/// <summary>
/// Результат проверки файла на плагиат.
/// </summary>
/// <param name="FileId">ID проверенного файла</param>
/// <param name="PlagiarismPercentage">Коэффициент сходства (0.0 - 1.0)</param>
/// <param name="WordCloudUrl">Ссылка на сгенерированное облако слов</param>
/// <param name="SuspiciousFiles">Список файлов с высоким сходством</param>
public record AnalysisResult(
    Guid FileId,
    double PlagiarismPercentage,
    string WordCloudUrl,
    List<string> SuspiciousFiles
);
