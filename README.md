# Producto API - GraphQL y gRPC

Backend con servicios GraphQL y gRPC para gestión de productos desarrollado con .NET 8, implementando arquitectura limpia (Clean Architecture), CQRS (Command Query Responsibility Segregation) y patrón repositorio.

## 📋 Descripción

Este proyecto contiene **dos aplicaciones backend separadas** que implementan diferentes modelos de comunicación para realizar operaciones CRUD sobre productos:

1. **ProductoAPI.GraphQL.API**: API GraphQL para consultar información de forma declarativa
2. **ProductoAPI.gRPC.API**: API gRPC para intercambio de información punto a punto en tiempo real

Ambas aplicaciones comparten las mismas capas de dominio, aplicación e infraestructura, pero implementan diferentes protocolos de comunicación.

## 🏗️ Estructura del Proyecto

```
ProductoAPI/
├── src/
│   ├── ProductoAPI.Domain/              # Capa de dominio (entidades, interfaces)
│   ├── ProductoAPI.Application/        # Capa de aplicación (CQRS, validaciones)
│   ├── ProductoAPI.Infrastructure/      # Capa de infraestructura (repositorios, EF Core)
│   ├── ProductoAPI.GraphQL.API/        # API GraphQL (HotChocolate)
│   └── ProductoAPI.gRPC.API/           # API gRPC (Grpc.AspNetCore)
└── ProductoAPI.sln
```

## ✨ Características

### Características Comunes
- ✅ **Arquitectura Limpia**: Separación en capas (Domain, Application, Infrastructure, API)
- ✅ **CQRS**: Separación de comandos (escritura) y consultas (lectura) usando MediatR
- ✅ **Patrón Repositorio**: Abstracción del acceso a datos
- ✅ **Entity Framework Core**: ORM para SQL Server
- ✅ **Manejo de Errores**: Manejo global de excepciones
- ✅ **Validaciones**: FluentValidation para validación de comandos

### Características Específicas

#### GraphQL API
- ✅ **HotChocolate**: Framework GraphQL para .NET
- ✅ **Queries y Mutations**: Operaciones CRUD mediante GraphQL
- ✅ **Swagger/OpenAPI**: Documentación interactiva de la API

#### gRPC API
- ✅ **Grpc.AspNetCore**: Servicios gRPC para .NET
- ✅ **Protocol Buffers**: Definición de contratos mediante archivos .proto
- ✅ **HTTP/2**: Comunicación eficiente punto a punto

## 📦 Requisitos

- .NET 8 SDK
- SQL Server (LocalDB, SQL Server Express o Azure SQL Database)
- Visual Studio 2022 o Visual Studio Code
- Para probar gRPC: Postman (con soporte gRPC), BloomRPC o grpcurl

## 🚀 Configuración

### 1. Clonar el repositorio

```bash
git clone <url-del-repositorio>
cd ApiProductoU4/arq_aplicaciones_web_api_producto
```

### 2. Configurar la cadena de conexión

Editar los archivos `appsettings.json` en cada proyecto API y ajustar las cadenas de conexión:

```json
"ConnectionStrings": {
  "ReadConnection": "Server=tu-servidor;Database=ProductoDB;User Id=tu-usuario;Password=tu-password;TrustServerCertificate=True",
  "WriteConnection": "Server=tu-servidor;Database=ProductoDB;User Id=tu-usuario;Password=tu-password;TrustServerCertificate=True"
}
```

### 3. Restaurar paquetes NuGet

```bash
dotnet restore
```

### 4. Ejecutar las aplicaciones

#### Ejecutar API GraphQL

```bash
cd src/ProductoAPI.GraphQL.API
dotnet run
```

- **Swagger UI**: `https://localhost:5001/swagger` o `http://localhost:5000/swagger`
- **GraphQL Endpoint**: `https://localhost:5001/graphql` o `http://localhost:5000/graphql`
- **GraphQL Playground**: Disponible en el endpoint `/graphql`

#### Ejecutar API gRPC

```bash
cd src/ProductoAPI.gRPC.API
dotnet run
```

- **Swagger UI**: `https://localhost:5001/swagger` o `http://localhost:5000/swagger`
- **gRPC Endpoint**: `https://localhost:5001` (puerto configurado en `launchSettings.json`)

## 📡 Endpoints y Operaciones

### GraphQL API

#### Queries

**Obtener todos los productos:**
```graphql
query {
  getProductos {
    id
    nombre
    descripcion
    precio
  }
}
```

**Obtener producto por ID:**
```graphql
query {
  getProductoById(id: 1) {
    id
    nombre
    descripcion
    precio
  }
}
```

#### Mutations

**Crear producto:**
```graphql
mutation {
  createProducto(
    nombre: "Laptop"
    descripcion: "Laptop de alta gama"
    precio: 1299.99
  ) {
    id
    nombre
    descripcion
    precio
  }
}
```

**Actualizar producto:**
```graphql
mutation {
  updateProducto(
    id: 1
    nombre: "Laptop Actualizada"
    descripcion: "Laptop de alta gama actualizada"
    precio: 1399.99
  ) {
    id
    nombre
    descripcion
    precio
  }
}
```

**Eliminar producto:**
```graphql
mutation {
  deleteProducto(id: 1)
}
```

### gRPC API

#### Servicios Disponibles

- `GetAllProductos`: Obtiene todos los productos
- `GetProductoById`: Obtiene un producto por su ID
- `CreateProducto`: Crea un nuevo producto
- `UpdateProducto`: Actualiza un producto existente
- `DeleteProducto`: Elimina un producto

#### Definición del Contrato (.proto)

```protobuf
service ProductoService {
  rpc GetAllProductos (GetAllProductosRequest) returns (GetAllProductosResponse);
  rpc GetProductoById (GetProductoByIdRequest) returns (ProductoResponse);
  rpc CreateProducto (CreateProductoRequest) returns (ProductoResponse);
  rpc UpdateProducto (UpdateProductoRequest) returns (ProductoResponse);
  rpc DeleteProducto (DeleteProductoRequest) returns (DeleteProductoResponse);
}
```

## 🧪 Pruebas

### Pruebas con GraphQL

#### Usando GraphQL Playground (navegador)

1. Acceder a `http://localhost:5000/graphql` o `https://localhost:5001/graphql`
2. Ejecutar las queries y mutations mostradas arriba

#### Usando Postman

1. Crear una nueva solicitud POST
2. URL: `http://localhost:5000/graphql`
3. Headers: `Content-Type: application/json`
4. Body (raw JSON):
```json
{
  "query": "query { getProductos { id nombre descripcion precio } }"
}
```

#### Usando Insomnia

1. Crear una nueva solicitud GraphQL
2. URL: `http://localhost:5000/graphql`
3. Escribir la query directamente en el editor GraphQL

### Pruebas con gRPC

#### Usando Postman (con soporte gRPC)

1. Crear una nueva solicitud gRPC
2. Importar el archivo `.proto` desde `src/ProductoAPI.gRPC.API/Protos/producto.proto`
3. Seleccionar el método deseado (ej: `GetAllProductos`)
4. Enviar la solicitud

#### Usando BloomRPC

1. Abrir BloomRPC
2. Importar el archivo `.proto` desde `src/ProductoAPI.gRPC.API/Protos/producto.proto`
3. Conectar al servidor: `localhost:5000` (o el puerto configurado)
4. Seleccionar el método y enviar solicitudes

#### Usando grpcurl (CLI)

```bash
# Obtener todos los productos
grpcurl -plaintext localhost:5000 producto.ProductoService/GetAllProductos

# Obtener producto por ID
grpcurl -plaintext -d '{"id": 1}' localhost:5000 producto.ProductoService/GetProductoById

# Crear producto
grpcurl -plaintext -d '{"nombre": "Laptop", "descripcion": "Laptop de alta gama", "precio": 1299.99}' localhost:5000 producto.ProductoService/CreateProducto
```

## 🗄️ Base de Datos

La base de datos se crea automáticamente al ejecutar cualquiera de las aplicaciones por primera vez usando `EnsureCreatedAsync()`. La tabla `Productos` se crea con la siguiente estructura:

- `Id` (int, PK, Identity)
- `Nombre` (nvarchar(200), NOT NULL)
- `Descripcion` (nvarchar(1000), NOT NULL)
- `Precio` (decimal(18,2), NOT NULL)

**Nota**: Ambas aplicaciones comparten la misma base de datos, por lo que los datos creados en una aplicación estarán disponibles en la otra.

## 🛠️ Tecnologías Utilizadas

### Comunes
- **.NET 8**: Framework de desarrollo
- **Entity Framework Core 8.0**: ORM
- **SQL Server**: Base de datos relacional
- **MediatR 12.2.0**: Implementación de CQRS
- **FluentValidation 11.9.0**: Validación de comandos
- **Swashbuckle.AspNetCore 6.5.0**: Swagger/OpenAPI

### GraphQL
- **HotChocolate.AspNetCore 13.9.0**: Framework GraphQL para .NET

### gRPC
- **Grpc.AspNetCore 2.59.0**: Servicios gRPC para ASP.NET Core
- **Protocol Buffers**: Definición de contratos

## 🏛️ Arquitectura

### Domain Layer
Contiene las entidades del dominio y las interfaces de repositorios. No tiene dependencias externas.

### Application Layer
Contiene la lógica de negocio, comandos CQRS, queries y validaciones. Depende solo de Domain.

### Infrastructure Layer
Implementa las interfaces del dominio (repositorios) y configura Entity Framework Core. Depende de Domain.

### API Layers
- **GraphQL.API**: Contiene las queries y mutations GraphQL, configuración de HotChocolate y el punto de entrada. Depende de Application e Infrastructure.
- **gRPC.API**: Contiene los servicios gRPC, archivos .proto y el punto de entrada. Depende de Application e Infrastructure.

## 📊 Comparación: GraphQL vs gRPC

| Característica | GraphQL | gRPC |
|----------------|---------|------|
| **Protocolo** | HTTP/1.1, HTTP/2 | HTTP/2 |
| **Formato de datos** | JSON | Protocol Buffers (binario) |
| **Consultas** | Declarativas, el cliente especifica qué campos necesita | Predefinidas en el contrato |
| **Rendimiento** | Bueno para consultas flexibles | Excelente para comunicación eficiente |
| **Herramientas** | GraphQL Playground, Postman, Insomnia | Postman (gRPC), BloomRPC, grpcurl |
| **Uso ideal** | APIs donde el cliente necesita flexibilidad en las consultas | Microservicios, comunicación punto a punto eficiente |

## 📝 Notas Importantes

1. **Puertos**: Asegúrate de que los puertos configurados en `launchSettings.json` no entren en conflicto entre ambas aplicaciones.
2. **Base de datos compartida**: Ambas aplicaciones comparten la misma base de datos, por lo que los cambios en una se reflejan en la otra.
3. **gRPC y HTTP/2**: gRPC requiere HTTP/2, que está configurado en `appsettings.json` con `"Protocols": "Http2"`.
4. **Herramientas de prueba**: Para probar gRPC necesitas herramientas especializadas como Postman (con soporte gRPC), BloomRPC o grpcurl.

## 📚 Recursos Adicionales

- [Documentación de HotChocolate](https://chillicream.com/docs/hotchocolate)
- [Documentación de gRPC para .NET](https://learn.microsoft.com/en-us/aspnet/core/grpc/)
- [GraphQL Specification](https://graphql.org/learn/)
- [Protocol Buffers](https://developers.google.com/protocol-buffers)

## 👤 Autor

Desarrollado como parte de la actividad sumativa de la Unidad 4 - Arquitectura de Aplicaciones Web.

## 📄 Licencia

Este proyecto es de uso académico.
