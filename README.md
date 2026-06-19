# Parqueadero API

Sistema de gestión de parqueadero construido con **.NET 9** y **Clean Architecture**. Expone una REST API para registrar entradas y salidas de vehículos, consultar parqueos activos y calcular cobros.

---

## Tecnologías

- .NET 9 / ASP.NET Core Web API
- Entity Framework Core 9
- SQL Server (SQLEXPRESS)
- Scalar (documentación de API)

---

## Arquitectura

El proyecto sigue **Clean Architecture** con cuatro capas bien definidas, donde las dependencias siempre apuntan hacia adentro:

```
Parqueadero.sln
├── Parqueadero.Domain          → Entidades, interfaces, excepciones de dominio
├── Parqueadero.Application     → Casos de uso, DTOs, configuración
├── Parqueadero.Infrastructure  → Repositorios, DbContext, EF Core
└── Parqueadero.API             → Controladores, Handlers, Middleware
```

### Flujo de una petición

```
HTTP Request
    → Controller
        → Handler
            → UseCase (orquestador)
                → Sub UseCases
                    → IRepository (interfaz)
                        → Repository (EF Core + SQL Server)
```

---

## Estructura de carpetas

```
Parqueadero.Domain/
├── Entities/
│   ├── Vehiculo.cs
│   ├── Parqueo.cs
│   └── TipoVehiculo.cs (enum)
├── Interfaces/
│   ├── IVehiculoRepository.cs
│   └── IParqueoRepository.cs
└── Exceptions/
    ├── DomainException.cs
    ├── ParqueaderoLlenoException.cs
    ├── ParqueoNoEncontradoException.cs
    ├── PlacaInvalidaException.cs
    └── VehiculoEnParqueaderoException.cs

Parqueadero.Application/
├── UseCases/Parqueos/
│   ├── RegistrarEntrada/
│   │   ├── RegistrarEntradaUseCase.cs
│   │   ├── ValidarPlacaUseCase.cs
│   │   ├── VerificarVehiculoNoActivoUseCase.cs
│   │   ├── VerificarDisponibilidadUseCase.cs
│   │   └── GuardarParqueoUseCase.cs
│   ├── RegistrarSalida/
│   │   ├── RegistrarSalidaUseCase.cs
│   │   ├── VerificarVehiculoActivoUseCase.cs
│   │   ├── ActualizarHoraSalidaUseCase.cs
│   │   ├── CalcularTiempoUseCase.cs
│   │   ├── CalcularCobroUseCase.cs
│   │   └── GuardarSalidaUseCase.cs
│   ├── ObtenerParqueosActivos/
│   │   └── ObtenerParqueosActivosUseCase.cs
│   └── ObtenerCobro/
│       └── ObtenerCobroUseCase.cs
├── DTOs/
│   ├── RegistrarEntradaRequest.cs
│   ├── RegistrarSalidaRequest.cs
│   ├── ObtenerCobroRequest.cs
│   └── ParqueaderoConfigResponse.cs
├── Configuration/
│   └── ParqueaderoConfig.cs
└── Extensions/
    └── ApplicationServiceExtensions.cs

Parqueadero.Infrastructure/
├── Persistence/
│   ├── AppDbContext.cs
│   └── Repositories/
│       ├── VehiculoRepository.cs
│       └── ParqueoRepository.cs
└── Extensions/
    └── InfrastructureServiceExtensions.cs

Parqueadero.API/
├── Controllers/
│   └── ParqueoController.cs
├── Handlers/
│   └── ParqueaderoHandler.cs
└── Middleware/
    └── ExceptionMiddleware.cs
```

---

## Configuración

### `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=Parqueadero;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "ParqueaderoConfig": {
    "CapacidadCarros": 10,
    "CapacidadMotos": 5,
    "TarifaHoraCarro": 3000,
    "TarifaHoraMoto": 1500
  }
}
```

### Requisitos previos

- .NET 9 SDK
- SQL Server Express
- SQL Server Browser Service activo
- dotnet-ef instalado globalmente:

```bash
dotnet tool install --global dotnet-ef
```

---

## Instalación y ejecución

```bash
# 1. Clonar el repositorio
git clone <url-del-repo>

# 2. Restaurar dependencias
dotnet restore

# 3. Aplicar migraciones (crea la BD automáticamente)
dotnet ef database update --project Parqueadero.Infrastructure --startup-project Parqueadero.API

# 4. Correr la aplicación
dotnet run --project Parqueadero.API
```

La API quedará disponible en `http://localhost:5292`.
La documentación interactiva en `http://localhost:5292/scalar/v1`.

---

## Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| `POST` | `/parqueadero/entrada` | Registra la entrada de un vehículo |
| `POST` | `/parqueadero/salida` | Registra la salida y calcula el cobro |
| `GET` | `/parqueadero/activos` | Retorna todos los parqueos activos |
| `GET` | `/parqueadero/activos?tipoVehiculo=Carro` | Filtra parqueos activos por tipo de vehículo |
| `GET` | `/parqueadero/cobro` | Consulta el cobro actual sin registrar salida |
| `GET` | `/parqueadero/config` | Retorna la configuración del parqueadero |

### Ejemplos de request

**Registrar entrada:**
```json
POST /parqueadero/entrada
{
  "placa": "ABC123",
  "tipoVehiculo": "Carro"
}
```

**Registrar salida:**
```json
POST /parqueadero/salida
{
  "placa": "ABC123"
}
```

**Obtener cobro:**
```json
GET /parqueadero/cobro
{
  "placa": "ABC123"
}
```

### Tipos de vehículo válidos

| Valor | Tipo |
|-------|------|
| `"Carro"` | Carro |
| `"Moto"` | Moto |
| `"Camioneta"` | Camioneta |

### Formato de placa

- Carro / Camioneta: `3 letras + 3 números` → `ABC123`
- Moto: `3 letras + 2 números` → `ABC12`

---

## Manejo de errores

Todos los errores de negocio retornan `400 Bad Request` con este formato:

```json
{
  "status": 400,
  "message": "El vehículo ABC123 ya se encuentra en el parqueadero"
}
```

| Excepción | Cuándo ocurre |
|-----------|---------------|
| `VehiculoEnParqueaderoException` | El vehículo ya tiene un parqueo activo |
| `PlacaInvalidaException` | La placa no cumple el formato requerido |
| `ParqueaderoLlenoException` | No hay cupos disponibles para ese tipo de vehículo |
| `ParqueoNoEncontradoException` | El vehículo no se encuentra en el parqueadero |

---

## Migraciones

```bash
# Crear una nueva migración
dotnet ef migrations add NombreMigracion --project Parqueadero.Infrastructure --startup-project Parqueadero.API

# Aplicar migraciones pendientes
dotnet ef database update --project Parqueadero.Infrastructure --startup-project Parqueadero.API

# Revertir la última migración
dotnet ef migrations remove --project Parqueadero.Infrastructure --startup-project Parqueadero.API
```
