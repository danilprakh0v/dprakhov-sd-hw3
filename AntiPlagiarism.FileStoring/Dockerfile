FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["AntiPlagiarism.FileStoring/AntiPlagiarism.FileStoring.csproj", "AntiPlagiarism.FileStoring/"]
COPY ["AntiPlagiarism.Shared/AntiPlagiarism.Shared.csproj", "AntiPlagiarism.Shared/"]
RUN dotnet restore "AntiPlagiarism.FileStoring/AntiPlagiarism.FileStoring.csproj"
COPY . .
WORKDIR "/src/AntiPlagiarism.FileStoring"
RUN dotnet build "AntiPlagiarism.FileStoring.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AntiPlagiarism.FileStoring.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "AntiPlagiarism.FileStoring.dll"]
