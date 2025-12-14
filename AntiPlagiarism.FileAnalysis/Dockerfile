FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["AntiPlagiarism.FileAnalysis/AntiPlagiarism.FileAnalysis.csproj", "AntiPlagiarism.FileAnalysis/"]
COPY ["AntiPlagiarism.Shared/AntiPlagiarism.Shared.csproj", "AntiPlagiarism.Shared/"]
RUN dotnet restore "AntiPlagiarism.FileAnalysis/AntiPlagiarism.FileAnalysis.csproj"
COPY . .
WORKDIR "/src/AntiPlagiarism.FileAnalysis"
RUN dotnet build "AntiPlagiarism.FileAnalysis.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AntiPlagiarism.FileAnalysis.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AntiPlagiarism.FileAnalysis.dll"]
