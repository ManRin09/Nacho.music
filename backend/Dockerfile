# ── Stage 1: Build ────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiar archivos de proyecto para restaurar dependencias
COPY Nacho.Music.Entities/Nacho.Music.Entities.csproj Nacho.Music.Entities/
COPY Nacho.Music.DAL/Nacho.Music.DAL.csproj             Nacho.Music.DAL/
COPY Nacho.Music.BLL/Nacho.Music.BLL.csproj             Nacho.Music.BLL/
COPY Nacho.Music.API/Nacho.Music.API.csproj             Nacho.Music.API/
COPY Nacho.Music.sln .

RUN dotnet restore

# Copiar todo el código fuente y publicar
COPY . .
RUN dotnet publish Nacho.Music.API/Nacho.Music.API.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# ── Stage 2: Runtime ─────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 5000
ENV ASPNETCORE_URLS=http://+:5000

ENTRYPOINT ["dotnet", "Nacho.Music.API.dll"]
