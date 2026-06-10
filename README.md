# Cotizador de Proyectos

Sistema web para cotizar y estimar proyectos de software usando una version simplificada del modelo COCOMO. Permite cargar los datos principales de un proyecto, calcular esfuerzo, duracion, equipo sugerido y costo estimado, y guardar cada cotizacion en SQL Server.

## Caracteristicas

- Alta de cotizaciones de proyectos.
- Calculo de esfuerzo en persona-mes.
- Estimacion de duracion del proyecto.
- Sugerencia de tamano de equipo.
- Calculo de costo base, reserva de riesgo y costo total.
- Historial de cotizaciones guardadas.
- Detalle completo de cada estimacion.
- Creacion automatica de la base de datos y tabla si no existen.

## Tecnologias

- .NET 10
- ASP.NET Core MVC
- SQL Server / SQL Server LocalDB
- Microsoft.Data.SqlClient
- Bootstrap
- Razor Views

## Requisitos

- .NET SDK 10 o superior.
- SQL Server LocalDB o una instancia de SQL Server disponible.
- Visual Studio, Visual Studio Code o cualquier editor compatible con .NET.

## Configuracion

La cadena de conexion se encuentra en `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=CotizadorProyectosDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

Por defecto usa SQL Server LocalDB y la base `CotizadorProyectosDb`.

Si queres usar otra instancia de SQL Server, cambia `DefaultConnection`. Ejemplo:

```json
"DefaultConnection": "Server=localhost;Database=CotizadorProyectosDb;Trusted_Connection=True;TrustServerCertificate=True"
```

## Base de datos

La aplicacion crea automaticamente la base de datos y la tabla `ProjectEstimates` al iniciar.

Tambien se incluye un script manual en:

```text
Database/schema.sql
```

## Como ejecutar

Desde la carpeta del proyecto:

```bash
dotnet restore
dotnet build
dotnet run
```

Luego abrir en el navegador:

```text
http://localhost:5298
```

## Modelo de estimacion

El sistema usa coeficientes COCOMO basicos segun el modo seleccionado:

| Modo | Uso sugerido |
| --- | --- |
| Organico | Proyectos simples o conocidos |
| SemiAcoplado | Proyectos de complejidad media |
| Empotrado | Proyectos complejos, con restricciones fuertes |

El calculo considera:

- Lineas de codigo estimadas.
- Modo COCOMO.
- Multiplicador de complejidad.
- Tarifa por hora.
- Horas mensuales por persona.
- Porcentaje de reserva de riesgo.

## Estructura del proyecto

```text
CotizadorProyectos/
+-- Controllers/
|   +-- EstimacionesController.cs
+-- Data/
|   +-- IProjectEstimateRepository.cs
|   +-- SqlProjectEstimateRepository.cs
+-- Database/
|   +-- schema.sql
+-- Models/
|   +-- CocomoMode.cs
|   +-- ProjectEstimate.cs
|   +-- ProjectEstimateForm.cs
+-- Services/
|   +-- CocomoCalculator.cs
|   +-- ICocomoCalculator.cs
+-- Views/
|   +-- Estimaciones/
+-- wwwroot/
+-- Program.cs
+-- appsettings.json
```

## Notas para subir a Git

Antes de publicar el repositorio, conviene excluir archivos generados localmente:

```gitignore
bin/
obj/
*.log
.vs/
.dotnet/
.nuget/
```

## Autor

Proyecto desarrollado como sistema de cotizacion y estimacion de proyectos con ASP.NET Core y SQL Server.
