FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["AntiPlagiarism.Gateway/AntiPlagiarism.Gateway.csproj", "AntiPlagiarism.Gateway/"]
COPY ["AntiPlagiarism.Shared/AntiPlagiarism.Shared.csproj", "AntiPlagiarism.Shared/"]
RUN dotnet restore "AntiPlagiarism.Gateway/AntiPlagiarism.Gateway.csproj"
COPY . .
WORKDIR "/src/AntiPlagiarism.Gateway"
RUN dotnet build "AntiPlagiarism.Gateway.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AntiPlagiarism.Gateway.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AntiPlagiarism.Gateway.dll"]
