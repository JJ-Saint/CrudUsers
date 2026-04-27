# CrudUsuarios — ASP.NET MVC + EF Core + LINQ

## 📁 Estructura del proyecto

```
CrudUsuarios/
├── Models/
│   └── User.cs               ← entidad / tabla
├── Data/
│   └── AppDbContext.cs        ← contexto de base de datos (EF Core)
├── Controllers/
│   └── UsersController.cs     ← lógica CRUD con LINQ
├── Views/
│   └── Users/
│       ├── Index.cshtml       ← tabla principal
│       ├── Details.cshtml     ← ver detalles
│       ├── Create.cshtml      ← formulario crear
│       ├── Edit.cshtml        ← formulario editar
│       └── Delete.cshtml      ← confirmación eliminar
├── Program.cs                 ← punto de entrada + DI
└── appsettings.json           ← string de conexión
```

## ⚙️ Paquetes NuGet necesarios

```bash
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.SqlServer     # si usas SQL Server
dotnet add package Microsoft.EntityFrameworkCore.Tools
# ó
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL        # si usas PostgreSQL
dotnet add package Pomelo.EntityFrameworkCore.MySql             # si usas MySQL
```

## 🗄️ Conectar con tu DB de DBeaver

1. Abre `appsettings.json`
2. Cambia el string de conexión según tu motor (SQL Server / PostgreSQL / MySQL)
3. Asegúrate de que `Program.cs` use el método correcto: `UseSqlServer`, `UseNpgsql` o `UseMySql`

## 🚀 Crear la tabla con migraciones

```bash
dotnet ef migrations add InitUsers
dotnet ef database update
```

Esto crea la tabla `Users` en tu base de datos automáticamente.

## 🔍 LINQ usados en el controlador

| Operación | LINQ                                              |
|-----------|---------------------------------------------------|
| Index     | `.OrderBy(u => u.Id).ToListAsync()`               |
| Details   | `.FirstOrDefaultAsync(u => u.Id == id)`           |
| Edit      | `.FirstOrDefaultAsync(u => u.Id == id)`           |
| Delete    | `.FindAsync(id)`                                  |
