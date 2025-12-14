/*
 * Проект: AntiPlagiarismSystem
 * Файл: Program.cs
 * Расположение: AntiPlagiarism.FileAnalysis/
 * Назначение: Точка входа в сервис анализа файлов.
 * ============================================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.12.2025
 */

using AntiPlagiarism.FileAnalysis.Interfaces;
using AntiPlagiarism.FileAnalysis.Services;
using Microsoft.OpenApi.Models;

namespace AntiPlagiarism.FileAnalysis;

public static class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Сервис анализа на плагиат",
                Version = "v1",
                Description = @"
Микросервис для проверки текстовых документов на наличие заимствований.

**Как использовать:**
1. Раскройте запрос **POST /api/Analysis**
2. Нажмите кнопку **Try it out**
3. Укажите ID файла в поле `fileId`
4. Нажмите **Execute** и получите результат

**Интерпретация результата:**
- **0.0 — 0.3** — оригинальный текст
- **0.3 — 0.5** — частичное сходство
- **0.5 — 1.0** — подозрение на плагиат
",
                Contact = new OpenApiContact
                {
                    Name = "Прахов Данил",
                    Url = new Uri("https://t.me/kirayoshikag")
                }
            });
            
            var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            c.IncludeXmlComments(xmlPath);
        });
        
        builder.Services.AddHttpClient();
        builder.Services.AddScoped<IAntiPlagiarismService, AntiPlagiarismService>();

        var app = builder.Build();

        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Сервис анализа на плагиат v1");
            c.DocumentTitle = "FileAnalysisService — API";
        });
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}


