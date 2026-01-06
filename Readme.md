###### Ecommerce Basic .NET 10

#### Comandos

´´´bash
dotnet new globaljson
´´´

# Ecommerce Basic .NET 10

Proyecto de ecommerce básico con arquitectura N-Layer usando .NET 10, Entity Framework Core y SQL Server.

## 📁 Estructura del Proyecto

```
EcommerceBasic/
├── global.json
├── .gitignore
├── EcommerceBasic.sln
└── src/
    ├── EcommerceBasic.DOMAIN/      # Entidades y modelos de dominio
    ├── EcommerceBasic.DAL/         # Acceso a datos (Entity Framework)
    ├── EcommerceBasic.BLL/         # Lógica de negocio
    └── EcommerceBasic.Web/         # Aplicación MVC
```

## 🏗️ Arquitectura N-Layer

**Referencias entre capas:**

- `DAL` → `DOMAIN`
- `BLL` → `DAL` + `DOMAIN`
- `Web` → `BLL` + `DOMAIN`

## 🚀 Comandos de Configuración Inicial

### 1. Crear global.json (Fijar versión del SDK)

```bash
dotnet new globaljson --sdk-version 10.0.101
```

### 2. Crear solución

```bash
dotnet new sln -n EcommerceBasic
```

### 3. Crear proyectos

**Capa DOMAIN (Entidades)**

```bash
dotnet new classlib -o src/EcommerceBasic.DOMAIN --framework net10.0
```

**Capa DAL (Acceso a Datos)**

```bash
dotnet new classlib -o src/EcommerceBasic.DAL --framework net10.0
```

**Capa BLL (Lógica de Negocio)**

```bash
dotnet new classlib -o src/EcommerceBasic.BLL --framework net10.0
```

**Capa Web (MVC)**

```bash
dotnet new mvc -o src/EcommerceBasic.Web --framework net10.0
```

### 4. Agregar proyectos a la solución

```bash
dotnet sln add src/EcommerceBasic.DOMAIN/EcommerceBasic.DOMAIN.csproj
dotnet sln add src/EcommerceBasic.DAL/EcommerceBasic.DAL.csproj
dotnet sln add src/EcommerceBasic.BLL/EcommerceBasic.BLL.csproj
dotnet sln add src/EcommerceBasic.Web/EcommerceBasic.Web.csproj
```

### 5. Configurar referencias entre capas

**DAL → DOMAIN**

```bash
dotnet add src/EcommerceBasic.DAL/EcommerceBasic.DAL.csproj reference src/EcommerceBasic.DOMAIN/EcommerceBasic.DOMAIN.csproj
```

**BLL → DAL + DOMAIN**

```bash
dotnet add src/EcommerceBasic.BLL/EcommerceBasic.BLL.csproj reference src/EcommerceBasic.DAL/EcommerceBasic.DAL.csproj
dotnet add src/EcommerceBasic.BLL/EcommerceBasic.BLL.csproj reference src/EcommerceBasic.DOMAIN/EcommerceBasic.DOMAIN.csproj
```

**Web → BLL + DOMAIN**

```bash
dotnet add src/EcommerceBasic.Web/EcommerceBasic.Web.csproj reference src/EcommerceBasic.BLL/EcommerceBasic.BLL.csproj
dotnet add src/EcommerceBasic.Web/EcommerceBasic.Web.csproj reference src/EcommerceBasic.DOMAIN/EcommerceBasic.DOMAIN.csproj
dotnet add src/SISTEMA_VENTAS.Web/SISTEMA_VENTAS.Web.csproj reference src/SISTEMA_VENTAS.DAL/SISTEMA_VENTAS.DAL.csproj
```

### 6. Crear .gitignore

```bash
dotnet new gitignore
```

## 📦 Paquetes NuGet

### CAPA WEB

```bash
dotnet add package Mapster
dotnet add package Mapster.DependencyInjection
```

### CAPA BLL (Business Logic Layer)

```bash
# Inyección de dependencias
dotnet add package CloudinaryDotNet
```

### Capa DAL (Data Access Layer)

```bash
# Entity Framework Core
dotnet add src/EcommerceBasic.DAL/EcommerceBasic.DAL.csproj package Microsoft.EntityFrameworkCore

# SQL Server Provider
dotnet add src/EcommerceBasic.DAL/EcommerceBasic.DAL.csproj package Microsoft.EntityFrameworkCore.SqlServer

# Herramientas de diseño
dotnet add src/EcommerceBasic.DAL/EcommerceBasic.DAL.csproj package Microsoft.EntityFrameworkCore.Design

#Ejecutar al final
 dotnet ef dbcontext scaffold "Server=localhost;Database=db_system_sales_basic;User Id=sa;Password=Pass123word#;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer
```

### Capa Web (para migraciones)

```bash
# Herramientas de EF Core
dotnet add src/EcommerceBasic.Web/EcommerceBasic.Web.csproj package Microsoft.EntityFrameworkCore.Tools
```

## 🗃️ Entity Framework Core - Migraciones

### Crear migración inicial

```bash
dotnet ef migrations add InitialCreate --project src/EcommerceBasic.DAL --startup-project src/EcommerceBasic.Web
```

### Aplicar migración a la base de datos

```bash
dotnet ef database update --project src/EcommerceBasic.DAL --startup-project src/EcommerceBasic.Web
```

### Ver lista de migraciones

```bash
dotnet ef migrations list --project src/EcommerceBasic.DAL --startup-project src/EcommerceBasic.Web
```

### Eliminar última migración

```bash
dotnet ef migrations remove --project src/EcommerceBasic.DAL --startup-project src/EcommerceBasic.Web
```

## ⚙️ Comandos Útiles

### Restaurar dependencias

```bash
dotnet restore
```

### Compilar solución

```bash
dotnet build
```

### Ejecutar aplicación web

```bash
dotnet run --project src/EcommerceBasic.Web
```

### Ver proyectos en la solución

```bash
dotnet sln list
```

### Limpiar binarios

```bash
dotnet clean
```

## 🔧 Configuración de Connection String

En `appsettings.json` del proyecto Web:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=EcommerceBasic;User Id=sa;Password=TuPassword;TrustServerCertificate=True;"
  }
}
```

## 📝 Responsabilidades por Capa

### DOMAIN

- Entidades del dominio (Product, Category, Order, etc.)
- Interfaces de repositorios
- DTOs (Data Transfer Objects)

### DAL

- DbContext de Entity Framework
- Configuraciones de entidades (Fluent API)
- Implementación de repositorios
- Migraciones

### BLL

- Servicios de negocio
- Validaciones
- Lógica de aplicación
- Interfaces de servicios

### Web

- Controllers
- Views
- ViewModels
- Configuración de dependencias (Program.cs)

## 🛠️ Stack Tecnológico

- **.NET 10**
- **ASP.NET Core MVC**
- **Entity Framework Core**
- **SQL Server**

└── 📁src
└── 📁SISTEMA_VENTAS.DAL
└── 📁Interfaces
├── IGenericRepository.cs
├── IUnitOfWork.cs ✅
├── IUsuarioRepository.cs
├── IVentaRepository.cs
└── ...
└── 📁Implementation
├── GenericRepository.cs
├── UnitOfWork.cs ✅
├── UsuarioRepository.cs
├── VentaRepository.cs
└── ...
└── 📁Extensions
├── DependencyInjection.cs ✅
└── 📁DBContext
├── DbSystemSalesBasicContext.cs
└── 📁Extensions ✅ NUEVA CARPETA
├── DependencyInjection.cs ✅ CREAR AQUÍ
├── SISTEMA_VENTAS.DAL.csproj

    └── 📁SISTEMA_VENTAS.BLL
        └── 📁Services                        ✅ Tus servicios
            ├── ProductoService.cs
            ├── CategoriaService.cs
        └── 📁Interfaces                      ✅ Tus interfaces
            ├── IProductoService.cs
            ├── ICategoriaService.cs
        └── 📁Extensions                      ✅ NUEVA CARPETA
            ├── DependencyInjection.cs        ✅ CREAR AQUÍ
        ├── SISTEMA_VENTAS.BLL.csproj

    └── 📁SISTEMA_VENTAS.Web
        ├── Program.cs                        ✅ Queda limpio
        └── SISTEMA_VENTAS.Web.csproj
