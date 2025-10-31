# Payments API - Technical Test

API REST para gestión de pagos desarrollada con .NET 8, Entity Framework Core y PostgreSQL.

## 🚀 Requisitos Previos

- Docker & Docker Compose
- .NET 8 SDK (para desarrollo local)
- PostgreSQL (si no usas Docker)

## 🐳 Ejecutar con Docker

### 1. Clonar el repositorio
```bash
git clone https://github.com/JChuayta/backend-technical-test.git
cd backend-technical-test
```

### 2. Levantar los servicios
```bash
docker-compose up -d
```

Esto levantará:
- **PostgreSQL** en el puerto `5432`
- **Payments API** en los puertos `5000` (HTTP) y `5001` (HTTPS)

### 3. Verificar que los servicios estén corriendo
```bash
docker-compose ps
```

## 🛠️ Desarrollo Local

### 1. Levantar solo PostgreSQL
```bash
docker-compose up postgres -d
```

### 2. Aplicar migraciones
```bash
dotnet ef database update --project Payments.Infrastructure --startup-project Payments.API
```

### 3. Ejecutar la API
```bash
dotnet run --project Payments.API
```

## 🧪 Testing

### Ejecutar todas las pruebas
```bash
dotnet test
```

### Ejecutar pruebas específicas
```bash
dotnet test Payments.Tests/
```

## 📡 API Endpoints

### Swagger/OpenAPI
- **Desarrollo**: `http://localhost:5000/swagger`
- **HTTPS**: `https://localhost:5001/swagger`

### Principales endpoints:
- `POST /api/payments` - Crear nuevo pago
- `GET /api/payments/customer/{customerId}` - Obtener pagos por cliente

## 🏗️ Arquitectura

```
├── Payments.API/          # Capa de presentación (Endpoints)
├── Payments.Application/  # Lógica de aplicación (Commands, Queries, Handlers)
├── Payments.Domain/       # Entidades de dominio, Value Objects, Events
├── Payments.Infrastructure/ # Persistencia, Repositorios, DbContext
└── Payments.Tests/        # Pruebas unitarias e integración
```

## 🔧 Configuración

### Variables de entorno
```bash
ASPNETCORE_ENVIRONMENT=Development
ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=PaymentsDB_Dev;Username=postgres;Password=postgres"
```

### Configuración de PostgreSQL
- **Host**: localhost
- **Puerto**: 5432
- **Base de datos**: PaymentsDB_Dev
- **Usuario**: postgres
- **Contraseña**: postgres

## 🛑 Detener servicios

```bash
# Detener contenedores
docker-compose down

# Detener y eliminar volúmenes
docker-compose down -v
```

## 📝 Notas

- La API usa **FastEndpoints** en lugar de Controllers tradicionales
- Implementa **Clean Architecture** con separación de capas
- Usa **FluentValidation** para validaciones
- **Entity Framework Core** con **Code First** para migraciones