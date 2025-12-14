/*
 * Проект: AntiPlagiarismSystem
 * Файл: AntiPlagiarismService.cs
 * Расположение: AntiPlagiarism.FileAnalysis/Services/
 * Назначение: Реализация логики проверки плагиата - (алгоритм Жаккара).
 * ============================================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.12.2025
 */

using Newtonsoft.Json;
using AntiPlagiarism.FileAnalysis.Interfaces;
using AntiPlagiarism.Shared.Models;
using System.Web;

namespace AntiPlagiarism.FileAnalysis.Services;

/// <summary>
/// Сервис проверки на плагиат с использованием коэффициента Жаккара.
/// </summary>
public class AntiPlagiarismService : IAntiPlagiarismService
{
    private readonly HttpClient _httpClient;
    private readonly string _fileStoringUrl;

    public AntiPlagiarismService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _fileStoringUrl = configuration["FileStoringServiceUrl"] ?? "http://localhost:5051"; 
    }

    /// <inheritdoc />
    public async Task<AnalysisResult> AnalyzeAsync(Guid fileId)
    {
        var targetFileContent = await GetFileContentAsync(fileId);
        if (string.IsNullOrEmpty(targetFileContent))
            throw new Exception("Целевой файл не найден или пуст.");

        var allFiles = await GetAllFilesAsync();
        
        double maxSimilarity = 0.0;
        var suspiciousModels = new List<string>();

        foreach (var fileMeta in allFiles)
        {
            if (fileMeta.Id == fileId) continue;

            var otherContent = await GetFileContentAsync(fileMeta.Id);
            if (string.IsNullOrEmpty(otherContent)) continue;

            var similarity = CalculateSimilarity(targetFileContent, otherContent);
            
            if (similarity > 0.5) 
            {
                suspiciousModels.Add(fileMeta.FileName);
            }
            if (similarity > maxSimilarity)
            {
                maxSimilarity = similarity;
            }
        }

        var wordCloudUrl = GenerateWordCloudUrl(targetFileContent);

        return new AnalysisResult(fileId, maxSimilarity, wordCloudUrl, suspiciousModels);
    }

    private async Task<string> GetFileContentAsync(Guid id)
    {
        var response = await _httpClient.GetAsync($"{_fileStoringUrl}/api/files/{id}");
        if (!response.IsSuccessStatusCode) return string.Empty;
        return await response.Content.ReadAsStringAsync();
    }

    private async Task<List<FileMetadataDto>> GetAllFilesAsync()
    {
        var response = await _httpClient.GetAsync($"{_fileStoringUrl}/api/files");
        if (!response.IsSuccessStatusCode) return new List<FileMetadataDto>();
        var json = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<List<FileMetadataDto>>(json) ?? new List<FileMetadataDto>();
    }

    /// <summary>
    /// Вычисляет коэффициент Жаккара: (пересечение множеств) / (объединение множеств).
    /// </summary>
    private double CalculateSimilarity(string text1, string text2)
    {
        var tokens1 = Tokenize(text1);
        var tokens2 = Tokenize(text2);

        var intersection = tokens1.Intersect(tokens2).Count();
        var union = tokens1.Union(tokens2).Count();

        if (union == 0) return 0;
        return (double)intersection / union;
    }

    private HashSet<string> Tokenize(string text)
    {
        return text.Split(new[] { ' ', '\r', '\n', '.', ',', '!', '?' }, StringSplitOptions.RemoveEmptyEntries)
                   .Select(w => w.ToLowerInvariant())
                   .ToHashSet();
    }

    private string GenerateWordCloudUrl(string text)
    {
        var truncatedText = text.Length > 1000 ? text.Substring(0, 1000) : text;
        var encodedText = HttpUtility.UrlEncode(truncatedText);
        return $"https://quickchart.io/wordcloud?text={encodedText}&format=png";
    }
}

