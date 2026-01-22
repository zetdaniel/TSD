# Arquitectura TSD - Notas Técnicas

## Diagrama de Componentes

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                              TSD.API (REST)                                  │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                             │
│  ┌─────────────────────────────┐     ┌─────────────────────────────┐       │
│  │   DirectorioRestService     │     │     VentasRestService       │       │
│  │   (Controller)              │     │     (Controller)            │       │
│  │   Route: /api/directorio    │     │     Route: /api/ventas      │       │
│  │                             │     │                             │       │
│  │   Métodos:                  │     │   Métodos:                  │       │
│  │   - FindPersonasByIdentif.  │     │   - FindFacturasByPersona   │       │
│  │   - FindPersona             │     │   - StoreFactura            │       │
│  │   - DeletePersonasByIdent.  │     │   - FindFactura             │       │
│  │   - StorePersona            │     │   - FindAllFacturas         │       │
│  │   - UpdatePersona           │     │   - UpdateFactura           │       │
│  │   - DeletePersona           │     │   - DeleteFactura           │       │
│  └──────────────┬──────────────┘     └──────────┬──────┬───────────┘       │
│                 │ 1:1                           │ 0,1  │ 0,1                │
│  ┌──────────────▼──────────────┐     ┌──────────▼──────▼───────────┐       │
│  │      DirectorioService      │     │   VentasService  │ Factura  │       │
│  │      (IDirectorioService)   │     │   (IVentasServ.) │ Repos.   │       │
│  │                             │     │                             │       │
│  │   Servicio de negocio para  │     │   Servicio de negocio para  │       │
│  │   gestionar información de  │     │   gestionar información de  │       │
│  │   personas (almacenar,      │     │   facturación (almacenar,   │       │
│  │   buscar, borrar).          │     │   buscar).                  │       │
│  │                             │     │                             │       │
│  │   El borrado de una persona │     │                             │       │
│  │   elimina todos sus datos   │     │                             │       │
│  │   incluyendo facturación.   │     │                             │       │
│  └──────────────┬──────────────┘     └──────────────┬──────────────┘       │
│                 │                                   │                       │
│  ┌──────────────▼──────────────┐     ┌──────────────▼──────────────┐       │
│  │     PersonaRepository       │     │     FacturaRepository       │       │
│  │     (IPersonaRepository)    │     │     (IFacturaRepository)    │       │
│  │                             │     │                             │       │
│  │   Repository Pattern para   │     │   Repository Pattern para   │       │
│  │   interacción con datasource│     │   interacción con datasource│       │
│  │   de personas.              │     │   de facturas.              │       │
│  └──────────────┬──────────────┘     └──────────────┬──────────────┘       │
│                 │                                   │                       │
│  ┌──────────────▼──────────────┐     ┌──────────────▼──────────────┐       │
│  │          Persona            │     │          Factura            │       │
│  │     (Entidad de dominio)    │     │     (Entidad de dominio)    │       │
│  │                             │     │                             │       │
│  │   Atributos:                │     │   Atributos:                │       │
│  │   - Id (auto)               │     │   - Id (auto)               │       │
│  │   - Nombre [Required]       │     │   - Fecha [Required]        │       │
│  │   - ApellidoPaterno [Req.]  │     │   - Monto [Required]        │       │
│  │   - ApellidoMaterno (opc.)  │     │   - PersonaId (FK)          │       │
│  │   - Identificacion [Req.]   │     │   - Persona (navegación)    │       │
│  │   - Facturas (navegación)   │     │                             │       │
│  └─────────────────────────────┘     └─────────────────────────────┘       │
│                                                                             │
└─────────────────────────────────────────────────────────────────────────────┘
```

## Componentes

### 1. DirectorioRestService (Controller)
- **Descripción**: Componente que expone el servicio REST para personas.
- **Ruta base**: `/api/directorio`
- **Relación**: 1:1 con `DirectorioService`

### 2. VentasRestService (Controller)
- **Descripción**: Componente que expone el servicio REST para facturación.
- **Ruta base**: `/api/ventas`
- **Relación**: 0,1 con `VentasService` y `FacturaRepository`

### 3. Directorio (DirectorioService)
- **Descripción**: Servicio de negocio con el objetivo de gestionar la información de personas (almacenar, buscar, borrar).
- **Nota**: El borrado de una persona elimina todos los datos de una persona incluso su facturación.

### 4. Ventas (VentasService)
- **Descripción**: Servicio de negocio con el objetivo de gestionar la información de facturación (almacenar, buscar).

### 5. Persona (Entidad)
- **Descripción**: Clase del modelo de dominio que representa a una persona.
- **Atributos obligatorios**: Nombre, ApellidoPaterno, Identificacion
- **Atributos opcionales**: ApellidoMaterno

### 6. Factura (Entidad)
- **Descripción**: Clase del modelo de dominio que representa las facturas de una persona.

### 7. PersonaRepository
- **Descripción**: Componente encargado (Repository Design Pattern) de la interacción del datasource para obtener, reconstruir los datos de las personas.

### 8. FacturaRepository
- **Descripción**: Componente encargado (Repository Design Pattern) de la interacción del datasource para obtener, reconstruir los datos de las facturas.

## Endpoints API

### DirectorioRestService (`/api/directorio`)

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/directorio` | FindAllPersonas - Obtiene todas las personas |
| GET | `/api/directorio/{id}` | FindPersona - Busca persona por ID |
| GET | `/api/directorio/identificacion/{identificacion}` | FindPersonasByIdentificacion - Busca por identificación |
| POST | `/api/directorio` | StorePersona - Almacena nueva persona |
| PUT | `/api/directorio/{id}` | UpdatePersona - Actualiza persona |
| DELETE | `/api/directorio/{id}` | DeletePersona - Elimina persona (cascada) |
| DELETE | `/api/directorio/identificacion/{identificacion}` | DeletePersonasByIdentificacion |

### VentasRestService (`/api/ventas`)

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/ventas` | FindAllFacturas - Obtiene todas las facturas |
| GET | `/api/ventas/{id}` | FindFactura - Busca factura por ID |
| GET | `/api/ventas/persona/{personaId}` | FindFacturasByPersona - Facturas de una persona |
| POST | `/api/ventas` | StoreFactura - Almacena nueva factura |
| PUT | `/api/ventas/{id}` | UpdateFactura - Actualiza factura |
| DELETE | `/api/ventas/{id}` | DeleteFactura - Elimina factura |

## Relaciones

```
DirectorioRestService ──(1:1)──► DirectorioService
                                      │
                                      ├──► PersonaRepository ──► Persona
                                      │
                                      └──► FacturaRepository (para borrado cascada)

VentasRestService ──(0,1)──► VentasService
      │                           │
      │                           └──► FacturaRepository ──► Factura
      │
      └────────(0,1)──► FacturaRepository
```

## Validaciones

### Persona
- `Nombre`: Obligatorio, 2-100 caracteres
- `ApellidoPaterno`: Obligatorio, 2-100 caracteres
- `ApellidoMaterno`: Opcional, máximo 100 caracteres
- `Identificacion`: Obligatorio, máximo 50 caracteres, único

### Factura
- `Monto`: Obligatorio, debe ser mayor a 0
- `PersonaId`: Obligatorio, debe existir la persona
