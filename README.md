# Sistema de Emisión de Seguros de Auto — Seguros LAFISE

API REST desarrollada con **ASP.NET Core 8** + **Entity Framework Core** + **SQL Server** para la emisión y consulta de pólizas de seguro de automóviles.

---

## ⚙️ Requisitos Previos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (local, Docker)
- EF Core CLI: `dotnet tool install --global dotnet-ef`

---

## 🚀 Configuración y Ejecución

### 1. Clonar el repositorio

```bash
git clone <url-repositorio>
cd Sistema-de-emision-seguros-de-autos
```

### 2. Preparar la base de datos (SQL Server)

Si no tienes una instancia de SQL Server instalada, deberas levantar un contenedor con **Docker**:

```bash
docker run -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD='LafisePass123!' -p 1433:1433 --name sqlserver-lafise -d mcr.microsoft.com/azure-sql-edge
```

*(Las credenciales de este comando coinciden por defecto con las que ya están configuradas en `appsettings.json`)*.

*(Por defecto de la prueba, las credenciales son sa y LafisePass123!) quemadas en el codigo pero deberian ir en unas variables de entorno*

### 3. Configurar e Inicializar la base de datos (Elegir UNA opción)

Puedes inicializar el esquema de la base de datos usando las migraciones de Entity Framework o mediante el script SQL directo.

#### Opción A — Ejecutar con Migraciones EF Core (Recomendado)
Asegúrate de que `appsettings.json` tenga tu cadena de conexión correcta. Si usaste el comando de Docker anterior, no necesitas cambiar nada:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=SegurosLafiseDB;User Id=sa;Password=LafisePass123!;TrustServerCertificate=True;"
  }
}
```
La aplicación aplicará las migraciones e insertará los datos de prueba automáticamente al iniciar.
```bash
# Ejecutar la aplicación (auto-migra y aplica seed)
dotnet run
```

#### Opción B — Script SQL Manual
Si prefieres no usar EF Core Migrations, ejecuta el script proporcionado directamente en tu servidor SQL (vía SQL Server Management Studio, Azure Data Studio, etc.):
1. Abre el archivo `Database/script_inicial.sql`.
2. Ejecútalo en tu instancia de SQL Server (este script crea las tablas e inserta los catálogos y datos de prueba).
3. Asegúrate de que `appsettings.json` apunte a esa base de datos.
4. Ejecuta `dotnet run`.

### 4. Probar la API (Swagger)

Una vez iniciada la aplicación, abre en tu navegador la interfaz de Swagger para ver y probar los endpoints:

```
https://localhost:7XXX/
```
*(El puerto exacto se mostrará en la consola al ejecutar `dotnet run`)*

Se incluyo la colleccion Posman en la raiz del proyecto
