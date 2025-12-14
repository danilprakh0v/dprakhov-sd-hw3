/*
 * Проект: AntiPlagiarismSystem
 * Файл: Program.cs
 * Расположение: AntiPlagiarism.Gateway/
 * Назначение: Точка входа в API Gateway.
 * ============================================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.12.2025
 */

using Ocelot.DependencyInjection;
using Ocelot.Middleware;

namespace AntiPlagiarism.Gateway;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);
        builder.Services.AddOcelot();

        var app = builder.Build();

        app.UseDefaultFiles();
        app.UseStaticFiles();
        
        await app.UseOcelot();
        await app.RunAsync();
    }
}


