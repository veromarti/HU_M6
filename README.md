# HU_M6

HU_M6 es una API web en .NET organizada por capas para gestionar productos, clientes, ventas, autenticacion, importaciones desde Excel y reportes PDF.

El proyecto fue estructurado para que sea facil de mantener y probar. La solucion separa claramente:

- `HU_M6.Domain`: entidades del negocio.
- `HU_M6.Application`: servicios, contratos, DTOs y reglas de negocio.
- `HU_M6.Infrastructure`: persistencia, JWT, hashing, seed de datos, importacion Excel y PDF.
- `HU_M6.Api`: controladores HTTP, configuracion y arranque de la aplicacion.
- `HU_M6.Tests`: pruebas unitarias de servicios clave.

## Caracteristicas principales

- Autenticacion con JWT.
- CRUD de productos.
- CRUD de clientes.
- Registro y consulta de ventas.
- Descuento automatico de inventario al crear una venta.
- Importacion de datos desde archivos Excel.
- Generacion de reporte PDF de ventas.
- Seed inicial con usuario admin, productos y clientes de ejemplo.

## Tecnologias usadas

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- JWT Bearer Authentication
- ClosedXML
- QuestPDF
- xUnit
- Docker y Docker Compose

## Requisitos previos

Para ejecutar el proyecto localmente necesitas:

- .NET 10 SDK
- Docker Desktop
- PostgreSQL si vas a correr la app sin Docker

## Inicio rapido con Docker

Esta es la forma recomendada para levantar todo el sistema.

### 1. Levantar la base de datos y la API

```bash
docker compose up -d --build
```

### 2. Verificar los contenedores

```bash
docker compose ps
```

### 3. Abrir la API

La API queda publicada en:

```text
http://localhost:8080
```

### 4. Detener el entorno

```bash
docker compose down
```

## Puertos usados

- API: `8080`
- PostgreSQL en el host: `5433`

Nota: dentro de Docker, la API se conecta a PostgreSQL por el nombre del servicio `db` usando el puerto interno `5432`.

## Credenciales por defecto

El proyecto crea un usuario inicial en el seed de base de datos:

- Usuario: `admin`
- Contrasena: `Admin123*`
- Rol: `Admin`

## Ejecucion local sin Docker

Si quieres correr la API sin contenedores, necesitas tener PostgreSQL disponible localmente.

### 1. Levantar PostgreSQL

Asegurate de tener una base llamada `hu_m6` corriendo en `localhost:5432`.

### 2. Revisar la cadena de conexion

La configuracion local por defecto esta en:

- `src/HU_M6.Api/appsettings.json`

La conexion espera algo como:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=hu_m6;Username=postgres;Password=postgres"
}
```

### 3. Ejecutar la API

```bash
dotnet run --project src/HU_M6.Api/HU_M6.Api.csproj
```

### 4. Ejecutar pruebas

```bash
dotnet test HU_M6.sln -m:1 -nr:false
```

## Estructura del proyecto

```text
HU_M6/
├── src/
│   ├── HU_M6.Api/
│   ├── HU_M6.Application/
│   ├── HU_M6.Domain/
│   └── HU_M6.Infrastructure/
├── tests/
│   └── HU_M6.Tests/
├── Dockerfile
├── docker-compose.yml
└── HU_M6.sln
```

## Arquitectura

### Domain

Contiene las entidades principales:

- `Product`
- `Client`
- `Sale`
- `SaleItem`
- `AppUser`
- `ImportLog`

### Application

Contiene:

- DTOs de entrada y salida
- contratos de servicios
- interfaces de repositorio y unidad de trabajo
- servicios que aplican validaciones y reglas de negocio

### Infrastructure

Contiene la implementacion tecnica:

- `AppDbContext` con EF Core
- repositorio generico
- JWT
- hash de contraseñas
- seed de datos
- importacion Excel
- generacion PDF

### Api

Contiene:

- controladores HTTP
- configuracion de autenticacion y autorizacion
- registro de dependencias
- arranque de la aplicacion

## Endpoints principales

### Autenticacion

- `POST /api/auth/login`

### Productos

- `GET /api/products`
- `GET /api/products/{id}`
- `POST /api/products`
- `PUT /api/products/{id}`
- `DELETE /api/products/{id}`

### Clientes

- `GET /api/clients`
- `GET /api/clients/{id}`
- `POST /api/clients`
- `PUT /api/clients/{id}`
- `DELETE /api/clients/{id}`

### Ventas

- `GET /api/sales`
- `GET /api/sales/{id}`
- `POST /api/sales`

### Importaciones

- `POST /api/imports/excel`

### Reportes

- `GET /api/reports/sales/pdf`

## Flujo general de negocio

1. El usuario inicia sesion y recibe un JWT.
2. Con el token puede acceder a los endpoints protegidos.
3. Puede crear, consultar, actualizar y eliminar productos y clientes.
4. Puede registrar ventas, y el sistema descuenta stock automaticamente.
5. Puede importar productos, clientes o ventas desde Excel.
6. Puede generar un PDF con el reporte de ventas.

## Pruebas

Las pruebas estan en `tests/HU_M6.Tests` y validan servicios importantes como:

- creacion de productos
- creacion de ventas y descuento de stock
- login y generacion de token

Para ejecutarlas:

```bash
dotnet test HU_M6.sln -m:1 -nr:false
```

## Notas tecnicas

- El proyecto usa `EnsureCreatedAsync` en el seed para inicializar la base de datos en entornos de prueba o desarrollo.
- El login genera un JWT con issuer, audience, key y expiracion configurables.
- La importacion Excel espera encabezados en la primera fila.
- El reporte PDF usa QuestPDF y se genera desde los datos de ventas almacenados.
- Docker Compose usa un healthcheck para esperar a que PostgreSQL este listo antes de iniciar la API.

## Para tener en cuenta

- Si cambias la clave JWT, debes actualizar tambien las variables de entorno o `appsettings`.
- Si vas a correr la base fuera de Docker, revisa que el puerto `5432` no este ocupado.
- Si vas a reconstruir la imagen Docker muchas veces, el `Dockerfile` ya esta optimizado para aprovechar cache de capas.

## Resumen corto del proyecto

HU_M6 es una API de ejemplo, pero esta construida con practicas reales de arquitectura:

- separacion de capas
- servicios con contratos
- persistencia con EF Core
- autenticacion JWT
- reporte PDF
- importacion Excel
- despliegue con Docker
- pruebas unitarias

