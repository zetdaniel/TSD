# ============================================
# Dockerfile para TSD.API
# Multi-stage build para optimización
# .NET 6.0 + MediatR + CQRS
# ============================================

# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src

# Copiar archivos de proyecto para restaurar dependencias
COPY ["src/TSD.Core/TSD.Core.csproj", "TSD.Core/"]
COPY ["src/TSD.API/TSD.API.csproj", "TSD.API/"]

# Restaurar dependencias
RUN dotnet restore "TSD.API/TSD.API.csproj"

# Copiar código fuente
COPY src/TSD.Core/ TSD.Core/
COPY src/TSD.API/ TSD.API/

# Compilar y publicar
WORKDIR /src/TSD.API
RUN dotnet publish -c Release -o /app/publish --no-restore

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS runtime
WORKDIR /app

# Crear usuario no-root por seguridad
RUN groupadd -r tsdgroup && useradd -r -g tsdgroup tsduser

# Copiar publicación
COPY --from=build /app/publish .

# Cambiar propietario de archivos
RUN chown -R tsduser:tsdgroup /app

# Cambiar a usuario no-root
USER tsduser

# Exponer puerto
EXPOSE 8080

# Variables de entorno
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
ENV DOTNET_RUNNING_IN_CONTAINER=true

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=5s --retries=3 \
    CMD curl --fail http://localhost:8080/health || exit 1

# Punto de entrada
ENTRYPOINT ["dotnet", "TSD.API.dll"]
