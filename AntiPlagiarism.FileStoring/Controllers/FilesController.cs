/*
 * Проект: AntiPlagiarismSystem
 * Файл: FilesController.cs
 * Расположение: AntiPlagiarism.FileStoring/Controllers/
 * Назначение: API контроллер для работы с файлами.
 * ============================================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.12.2025
 */

using AntiPlagiarism.FileStoring.Data;
using AntiPlagiarism.FileStoring.Interfaces;
using AntiPlagiarism.FileStoring.Models;
using AntiPlagiarism.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AntiPlagiarism.FileStoring.Controllers;

/// <summary>
/// Контроллер для управления файлами.
/// </summary>
/// <remarks>
/// Предоставляет REST API для загрузки, получения списка и скачивания текстовых документов.
/// </remarks>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class FilesController : ControllerBase
{
    private readonly FileContext _context;
    private readonly IFileStorageService _storageService;

    public FilesController(FileContext context, IFileStorageService storageService)
    {
        _context = context;
        _storageService = storageService;
    }

    /// <summary>
    /// Загрузка нового файла в систему
    /// </summary>
    /// <remarks>
    /// Нажмите **Try it out**, выберите файл и нажмите **Execute**.
    /// Скопируйте `id` из ответа для запуска анализа.
    /// </remarks>
    /// <param name="file">Текстовый файл (.txt, .md, .csv и др.)</param>
    /// <response code="200">Файл загружен, возвращены метаданные</response>
    /// <response code="400">Файл не передан или пустой</response>
    [HttpPost]
    [ProducesResponseType(typeof(FileMetadataDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Upload(IFormFile? file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Файл пустой или не был передан.");

        var storedPath = await _storageService.SaveFileAsync(file);

        var storedFile = new StoredFile
        {
            Id = Guid.NewGuid(),
            FileName = file.FileName,
            StoredPath = storedPath,
            UploadedAt = DateTime.UtcNow,
            SizeBytes = file.Length
        };

        _context.Files.Add(storedFile);
        await _context.SaveChangesAsync();

        return Ok(new FileMetadataDto(storedFile.Id, storedFile.FileName, storedFile.UploadedAt, storedFile.SizeBytes));
    }

    /// <summary>
    /// Получение списка всех загруженных файлов
    /// </summary>
    /// <remarks>
    /// Нажмите **Try it out** → **Execute** для получения списка.
    /// </remarks>
    /// <response code="200">Список файлов с их ID</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<FileMetadataDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<FileMetadataDto>>> GetAll()
    {
        var files = await _context.Files
            .Select(f => new FileMetadataDto(f.Id, f.FileName, f.UploadedAt, f.SizeBytes))
            .ToListAsync();
        return Ok(files);
    }

    /// <summary>
    /// Скачивание файла по идентификатору
    /// </summary>
    /// <remarks>
    /// Нажмите **Try it out**, введите ID и нажмите **Execute**.
    /// </remarks>
    /// <param name="id">GUID файла из списка</param>
    /// <response code="200">Содержимое файла</response>
    /// <response code="404">Файл не найден</response>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id)
    {
        var file = await _context.Files.FindAsync(id);
        if (file == null) 
            return NotFound($"Файл с ID {id} не найден.");

        try 
        {
            var stream = await _storageService.GetFileStreamAsync(file.StoredPath);
            return File(stream, "application/octet-stream", file.FileName);
        }
        catch (FileNotFoundException)
        {
            return NotFound("Файл физически отсутствует на диске.");
        }
    }
}


