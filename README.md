# Producto API

API RESTful para gestión de productos desarrollada con .NET 8, implementando arquitectura limpia (Clean Architecture), CQRS (Command Query Responsibility Segregation) y patrón repositorio.

## Características

- ✅ **Arquitectura Limpia**: Separación en capas (Domain, Application, Infrastructure, API)
- ✅ **CQRS**: Separación de comandos (escritura) y consultas (lectura) usando MediatR
- ✅ **Patrón Repositorio**: Abstracción del acceso a datos
- ✅ **Entity Framework Core**: ORM para SQL Server
- ✅ **Swagger/OpenAPI**: Documentación interactiva de la API
- ✅ **Validaciones**: FluentValidation para validación de comandos
- ✅ **Manejo de Errores**: Manejo global de excepciones

## Estructura del Proyecto

```
ProductoAPI/
├── src/
│   ├── ProductoAPI.Domain/          # Capa de dominio (entidades, interfaces)
│   ├── ProductoAPI.Application/     # Capa de aplicación (CQRS, validaciones)
│   ├── ProductoAPI.Infrastructure/  # Capa de infraestructura (repositorios, EF Core)
│   └── ProductoAPI.API/             # Capa de presentación (controllers, Swagger)
└── ProductoAPI.sln
```

## Requisitos

- .NET 8 SDK
- SQL Server (LocalDB o SQL Server Express)
- Visual Studio 2022 o Visual Studio Code

## Configuración

1. **Clonar el repositorio**
   ```bash
   git clone <url-del-repositorio>
   cd Arquitectura_de_Aplicaciones_Web
   ```

2. **Configurar la cadena de conexión**

   Editar `src/ProductoAPI.API/appsettings.json` y ajustar la cadena de conexión según tu entorno:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ProductoDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   }
   ```

   Para SQL Server en la nube (Azure, etc.), usar:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=tu-servidor.database.windows.net;Database=ProductoDB;User Id=tu-usuario;Password=tu-password;TrustServerCertificate=True"
   }
   ```

3. **Restaurar paquetes NuGet**
   ```bash
   dotnet restore
   ```

4. **Ejecutar la aplicación**
   ```bash
   cd src/ProductoAPI.API
   dotnet run
   ```

5. **Acceder a Swagger**
   - Abrir navegador en: `https://localhost:5001` o `http://localhost:5000`
   - Swagger UI estará disponible en la raíz

## Endpoints de la API

### GET /api/productos
Obtiene todos los productos.

**Respuesta:** `200 OK`
```json
[
  {
    "id": 1,
    "nombre": "Producto 1",
    "descripcion": "Descripción del producto",
    "precio": 99.99
  }
]
```

### GET /api/productos/{id}
Obtiene un producto por su ID.

**Respuesta:** `200 OK` o `404 Not Found`

### POST /api/productos
Crea un nuevo producto.

**Request Body:**
```json
{
  "nombre": "Nuevo Producto",
  "descripcion": "Descripción del nuevo producto",
  "precio": 149.99
}
```

**Respuesta:** `201 Created`

### PUT /api/productos/{id}
Actualiza un producto existente.

**Request Body:**
```json
{
  "id": 1,
  "nombre": "Producto Actualizado",
  "descripcion": "Nueva descripción",
  "precio": 199.99
}
```

**Respuesta:** `200 OK` o `404 Not Found`

### DELETE /api/productos/{id}
Elimina un producto.

**Respuesta:** `204 No Content` o `404 Not Found`

## Pruebas con Postman/Insomnia

1. Importar la colección desde Swagger:
   - Acceder a Swagger UI
   - Copiar la URL del endpoint OpenAPI JSON
   - Importar en Postman/Insomnia

2. Ejemplos de pruebas:

   **Crear Producto (POST)**
   ```
   POST http://localhost:5000/api/productos
   Content-Type: application/json
   
   {
     "nombre": "Laptop",
     "descripcion": "Laptop de alta gama",
     "precio": 1299.99
   }
   ```

   **Obtener Todos (GET)**
   ```
   GET http://localhost:5000/api/productos
   ```

   **Obtener por ID (GET)**
   ```
   GET http://localhost:5000/api/productos/1
   ```

   **Actualizar (PUT)**
   ```
   PUT http://localhost:5000/api/productos/1
   Content-Type: application/json
   
   {
     "id": 1,
     "nombre": "Laptop Actualizada",
     "descripcion": "Laptop de alta gama actualizada",
     "precio": 1399.99
   }
   ```

   **Eliminar (DELETE)**
   ```
   DELETE http://localhost:5000/api/productos/1
   ```

## Base de Datos

La base de datos se crea automáticamente al ejecutar la aplicación por primera vez usando `EnsureCreated()`. La tabla `Productos` se crea con la siguiente estructura:

- `Id` (int, PK, Identity)
- `Nombre` (nvarchar(200), NOT NULL)
- `Descripcion` (nvarchar(1000), NOT NULL)
- `Precio` (decimal(18,2), NOT NULL)

## Tecnologías Utilizadas

- **.NET 8**: Framework de desarrollo
- **Entity Framework Core 8.0**: ORM
- **SQL Server**: Base de datos relacional
- **MediatR 12.2.0**: Implementación de CQRS
- **FluentValidation 11.9.0**: Validación de comandos
- **Swashbuckle.AspNetCore 6.5.0**: Swagger/OpenAPI

## Arquitectura

### Domain Layer
Contiene las entidades del dominio y las interfaces de repositorios. No tiene dependencias externas.

### Application Layer
Contiene la lógica de negocio, comandos CQRS, queries y validaciones. Depende solo de Domain.

### Infrastructure Layer
Implementa las interfaces del dominio (repositorios) y configura Entity Framework Core. Depende de Domain.

### API Layer
Contiene los controladores, configuración de Swagger y el punto de entrada de la aplicación. Depende de Application e Infrastructure.

## Autor

Desarrollado como parte de la actividad sumativa de la Unidad 2 - Arquitectura de Aplicaciones Web.

## Licencia

Este proyecto es de uso académico.

