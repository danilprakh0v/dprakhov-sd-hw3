/*
 * Проект: AntiPlagiarismSystem
 * Файл: Program.cs
 * Расположение: AntiPlagiarism.FileStoring/
 * Назначение: Точка входа в сервис хранения файлов.
 * ============================================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.12.2025
 */

using AntiPlagiarism.FileStoring.Data;
using AntiPlagiarism.FileStoring.Interfaces;
using AntiPlagiarism.FileStoring.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

namespace AntiPlagiarism.FileStoring;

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
                Title = "Сервис хранения файлов",
                Version = "v1",
                Description = @"
Микросервис для загрузки, хранения и выдачи текстовых документов.

**Как использовать:**
1. Раскройте нужный запрос
2. Нажмите кнопку **Try it out**
3. Заполните параметры и нажмите **Execute**

**Поддерживаемые форматы:** .txt, .md, .csv, .json, .xml и другие текстовые файлы.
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
        
        builder.Services.AddScoped<IFileStorageService, FileStorageService>();
        
        builder.Services.AddDbContext<FileContext>(options =>
             options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=files.db"));

        var app = builder.Build();

        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Сервис хранения файлов v1");
            c.DocumentTitle = "FileStoringService — API";
        });
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}


