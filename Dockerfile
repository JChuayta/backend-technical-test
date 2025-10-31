# Usa imagen oficial de .NET 8 SDK para build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /app

# Copiar archivos de proyecto
COPY Payments.Domain/ ./Payments.Domain/
COPY Payments.Application/ ./Payments.Application/
COPY Payments.Infrastructure/ ./Payments.Infrastructure/
COPY Payments.API/ ./Payments.API/
COPY Payments.sln ./

# Restaurar dependencias y compilar
RUN dotnet restore Payments.sln
RUN dotnet build Payments.sln --configuration Release --no-restore

# Publicar la API
RUN dotnet publish Payments.API/Payments.API.csproj --configuration Release --no-build --output /app/publish

# Etapa de runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

WORKDIR /app

# Copiar artifacts publicados
COPY --from=build /app/publish .

# Exponer puerto
EXPOSE 5000
EXPOSE 5001

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
  CMD curl -f http://localhost:5000/health || exit 1

# Comando por defecto
ENTRYPOINT ["dotnet", "Payments.API.dll"]
