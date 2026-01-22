# TSD - Sistema de Gestión de Personas y Facturación

## Descripción

Sistema desarrollado como ejercicio técnico para **GE Technologies MX**. Implementa una API REST con patrón Repository en .NET 8 para gestionar personas y sus facturas, junto con un cliente WPF moderno y reactivo.

## Arquitectura

```
┌─────────────────────────────────────────────────────────────────┐
│                        TSD.WPF (Cliente)                        │
│  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐  │
│  │   Views (XAML)  │──│   ViewModels    │──│    Services     │  │
│  │  Material Design│  │   ReactiveUI    │  │   HttpClient    │  │
│  └─────────────────┘  └─────────────────┘  └─────────────────┘  │
└─────────────────────────────────────────────────────────────────┘
                              │ HTTP/REST
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                      TSD.API (Docker Container)                 │
│  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐  │
│  │ REST Controllers│──│ Business Services│──│  Repositories   │  │
│  │ DirectorioRest  │  │ Directorio/Ventas│  │ Persona/Factura │  │
│  └─────────────────┘  └─────────────────┘  └─────────────────┘  │
└─────────────────────────────────────────────────────────────────┘
                              │ EF Core
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                   PostgreSQL (Docker Container)                 │
└─────────────────────────────────────────────────────────────────┘
```

## Tecnologías Utilizadas

### Backend (TSD.API)
- **.NET 8** - Framework principal
- **Entity Framework Core 8** - ORM
- **PostgreSQL** - Base de datos en container
- **Serilog** - Logging estructurado
- **Docker** - Containerización

### Frontend (TSD.WPF)
- **WPF .NET 8** - Framework de UI
- **ReactiveUI** - Framework MVVM reactivo
- **Material Design In XAML Toolkit** - Estilos Material Design 3
- **ReactiveUI.Validation** - Validación reactiva

### Patrones de Diseño
- **Repository Pattern** - Abstracción del acceso a datos
- **MVVM** - Model-View-ViewModel
- **Dependency Injection** - Inversión de control
- **Reactive Programming** - Programación reactiva con Rx

## Estructura del Proyecto

```
TSD/
├── src/
│   ├── TSD.Core/           # Modelos de dominio, interfaces, repositorios
│   │   ├── Entities/       # Persona, Factura
│   │   ├── Interfaces/     # IPersonaRepository, IFacturaRepository
│   │   ├── Repositories/   # Implementaciones EF Core
│   │   └── Services/       # Directorio, Ventas
│   │
│   ├── TSD.API/            # API REST
│   │   ├── Controllers/    # DirectorioRestService, FacturaRestService
│   │   ├── DTOs/           # Data Transfer Objects
│   │   └── Dockerfile      # Configuración Docker
│   │
│   └── TSD.WPF/            # Cliente WPF
│       ├── Views/          # MainWindow, PersonaView
│       ├── ViewModels/     # MainViewModel, PersonaViewModel
│       └── Services/       # ApiService
│
├── docker-compose.yml      # Orquestación de containers
└── README.md
```

## Requisitos Previos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) o [VS Code](https://code.visualstudio.com/)

## Cómo Ejecutar

### 1. Iniciar la API y Base de Datos (Docker)

```bash
# Desde la raíz del proyecto
docker-compose up -d
```

Esto iniciará:
- **PostgreSQL** en el puerto `5432`
- **TSD.API** en el puerto `5000` (HTTP) y `5001` (HTTPS)

### 2. Verificar la API

```bash
# Abrir Swagger UI
http://localhost:5000/swagger
```

### 3. Ejecutar el Cliente WPF

```bash
cd src/TSD.WPF
dotnet run
```

## Endpoints de la API

### Personas (DirectorioRestService)

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/personas` | Obtener todas las personas |
| GET | `/api/personas/{id}` | Obtener persona por ID |
| GET | `/api/personas/identificacion/{identificacion}` | Buscar por identificación |
| POST | `/api/personas` | Crear nueva persona |
| PUT | `/api/personas/{id}` | Actualizar persona |
| DELETE | `/api/personas/{id}` | Eliminar persona (cascada) |

### Facturas (FacturaRestService)

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/facturas` | Obtener todas las facturas |
| GET | `/api/facturas/{id}` | Obtener factura por ID |
| GET | `/api/facturas/persona/{personaId}` | Facturas por persona |
| POST | `/api/facturas` | Crear nueva factura |

## Modelo de Dominio

### Persona
| Campo | Tipo | Obligatorio |
|-------|------|-------------|
| Id | int | Sí (auto) |
| Nombre | string | Sí |
| ApellidoPaterno | string | Sí |
| ApellidoMaterno | string | No |
| Identificacion | string | Sí (único) |

### Factura
| Campo | Tipo | Obligatorio |
|-------|------|-------------|
| Id | int | Sí (auto) |
| Fecha | DateTime | Sí |
| Monto | decimal | Sí |
| PersonaId | int | Sí (FK) |

## Validaciones

El cliente WPF implementa validación reactiva en tiempo real:
- **Nombre**: Obligatorio, mínimo 2 caracteres
- **ApellidoPaterno**: Obligatorio, mínimo 2 caracteres
- **Identificación**: Obligatorio, formato alfanumérico

## Autor

Desarrollado como ejercicio técnico para **GE Technologies MX**.

## Licencia

MIT License
