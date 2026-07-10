# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files for layer caching
COPY StudyApp.sln global.json ./
COPY src/StudyApp.Domain/StudyApp.Domain.csproj src/StudyApp.Domain/
COPY src/StudyApp.Application/StudyApp.Application.csproj src/StudyApp.Application/
COPY src/StudyApp.Infrastructure/StudyApp.Infrastructure.csproj src/StudyApp.Infrastructure/
COPY src/StudyApp.API/StudyApp.API.csproj src/StudyApp.API/
COPY tests/StudyApp.API.Tests/StudyApp.API.Tests.csproj tests/StudyApp.API.Tests/

# Restore dependencies
RUN dotnet restore

# Copy everything and publish
COPY . .
RUN dotnet publish src/StudyApp.API/StudyApp.API.csproj -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://0.0.0.0:5000
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 5000

ENTRYPOINT ["dotnet", "StudyApp.API.dll"]
