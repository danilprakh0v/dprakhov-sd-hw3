/*
 * Проект: AntiPlagiarismSystem
 * Файл: AnalysisController.cs
 * Расположение: AntiPlagiarism.FileAnalysis/Controllers/
 * Назначение: API контроллер для запуска анализа.
 * ============================================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.12.2025
 */

using AntiPlagiarism.FileAnalysis.Interfaces;
using AntiPlagiarism.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace AntiPlagiarism.FileAnalysis.Controllers;

/// <summary>
/// Контроллер для анализа файлов на плагиат.
/// </summary>
/// <remarks>
/// Предоставляет REST API для запуска проверки документов на наличие заимствований.
/// </remarks>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AnalysisController : ControllerBase
{
    private readonly IAntiPlagiarismService _service;

    public AnalysisController(IAntiPlagiarismService service)
    {
        _service = service;
    }

    /// <summary>
    /// Запуск проверки файла на плагиат
    /// </summary>
    /// <remarks>
    /// Нажмите **Try it out**, введите `fileId` и нажмите **Execute**.
    /// 
    /// **Результат:**
    /// - `plagiarismPercentage` — коэффициент сходства (0.0–1.0)
    /// - `suspiciousFiles` — список похожих файлов
    /// - `wordCloudUrl` — ссылка на облако слов
    /// </remarks>
    /// <param name="request">JSON с полем fileId</param>
    /// <response code="200">Результат анализа</response>
    /// <response code="400">Файл не найден или ошибка анализа</response>
    [HttpPost]
    [ProducesResponseType(typeof(AnalysisResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AnalysisResult>> Analyze([FromBody] AnalysisRequest request)
    {
        try
        {
            var result = await _service.AnalyzeAsync(request.FileId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Ошибка при анализе: {ex.Message}");
        }
    }
}


