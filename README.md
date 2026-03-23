# BookRadar - Modulo de Busqueda de Libros

Aplicacion web desarrollada con **ASP.NET Core MVC (.NET 8)** que permite buscar libros por nombre de autor utilizando la API publica de [Open Library](https://openlibrary.org/), almacenar los resultados en **SQL Server** y consultar un historial completo de busquedas previas.

---

## Tabla de Contenidos

1. [Requisitos Previos](#requisitos-previos)
2. [Pasos para Ejecutar el Proyecto](#pasos-para-ejecutar-el-proyecto)
3. [Estructura del Proyecto](#estructura-del-proyecto)
4. [Decisiones de Diseno](#decisiones-de-diseno)
5. [Funcionalidades Extra Implementadas](#funcionalidades-extra-implementadas)
6. [Mejoras Pendientes](#mejoras-pendientes)

---

## Requisitos Previos

- **.NET 8 SDK** (version 8.0.x) - [Descargar aqui](https://dotnet.microsoft.com/download/dotnet/8.0)
- **SQL Server** (instancia local, Express o LocalDB)
- **SQL Server Management Studio (SSMS)** o herramienta equivalente para ejecutar scripts SQL
- **Git** para clonar el repositorio

Para verificar la instalacion del SDK:

```bash
dotnet --version
```

---

## Pasos para Ejecutar el Proyecto

### 1. Clonar el repositorio

```bash
git clone <URL_DEL_REPOSITORIO>
cd "FullStack Home Assessment"
```

### 2. Configurar la base de datos

#### Opcion A: Usando los scripts SQL (recomendado)

Abrir SQL Server Management Studio (SSMS) y ejecutar los scripts en el siguiente orden:

1. **Crear la base de datos y tabla:**
   Abrir y ejecutar el archivo `Scripts/CreateDatabase.sql`

2. **Crear los Stored Procedures:**
   Abrir y ejecutar el archivo `Scripts/StoredProcedures.sql`

#### Opcion B: Usando Entity Framework Core Migrations

```bash
cd BookRadar
dotnet ef database update
```

> **Nota:** La Opcion B crea la tabla pero NO los Stored Procedures. Si utiliza esta opcion, debera ejecutar igualmente el script `Scripts/StoredProcedures.sql` en SSMS para que la funcionalidad de verificacion de busquedas recientes funcione correctamente.

### 3. Configurar la cadena de conexion

Editar el archivo `BookRadar/appsettings.json` y ajustar la cadena de conexion segun su entorno:

```json
{
  "ConnectionStrings": {
    "BookRadarDB": "Server=.;Database=BookRadarDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

**Ejemplos segun su tipo de instancia:**

| Tipo de instancia       | Cadena de conexion (Server=)        |
|------------------------|-------------------------------------|
| Instancia predeterminada | `Server=.`                         |
| SQL Server Express      | `Server=.\SQLEXPRESS`              |
| LocalDB                 | `Server=(localdb)\MSSQLLocalDB`    |
| Instancia con nombre    | `Server=.\MI_INSTANCIA`            |

### 4. Ejecutar la aplicacion

```bash
cd BookRadar
dotnet run
```

La aplicacion estara disponible en:
- **HTTPS:** `https://localhost:5001` (o el puerto que indique la consola)
- **HTTP:** `http://localhost:5000`

### 5. Usar la aplicacion

1. En la pagina principal, ingrese el nombre de un autor (ej: "Gabriel Garcia Marquez")
2. Haga clic en **Buscar**
3. Los resultados se mostraran en una tabla con titulo, ano de publicacion y editorial
4. Los resultados se guardan automaticamente en el historial
5. Navegue a **Historial** en la barra de navegacion para ver todas las busquedas previas

---

## Estructura del Proyecto

```
FullStack Home Assessment/
├── BookRadar.sln                        # Solucion de Visual Studio
├── global.json                          # Fija la version del SDK .NET 8
├── README.md                            # Este archivo
├── Scripts/
│   ├── CreateDatabase.sql               # Script de creacion de BD, tabla, constraints e indices
│   └── StoredProcedures.sql             # Stored Procedures (4 SPs + tipo de tabla)
└── BookRadar/
    ├── BookRadar.csproj                 # Proyecto MVC (.NET 8)
    ├── Program.cs                       # Punto de entrada, configuracion de DI y middleware
    ├── appsettings.json                 # Configuracion y cadena de conexion
    ├── Controllers/
    │   └── BooksController.cs           # Controlador principal (Index, Search, Historial)
    ├── Models/
    │   ├── HistorialBusqueda.cs         # Entidad EF Core (tabla HistorialBusquedas)
    │   └── OpenLibraryResponse.cs       # DTOs para deserializar la respuesta de la API
    ├── ViewModels/
    │   ├── SearchViewModel.cs           # ViewModel compuesto (busqueda + resultados + historial)
    │   └── BookResultViewModel.cs       # ViewModel para cada fila de resultado
    ├── Services/
    │   ├── IOpenLibraryService.cs       # Interfaz del servicio de API
    │   ├── OpenLibraryService.cs        # Implementacion: consumo de Open Library API
    │   ├── ISearchHistoryService.cs     # Interfaz del servicio de historial
    │   └── SearchHistoryService.cs      # Implementacion: EF Core + Stored Procedures
    ├── Data/
    │   └── BookRadarDbContext.cs         # DbContext con Fluent API
    ├── Views/
    │   ├── _ViewImports.cshtml
    │   ├── _ViewStart.cshtml
    │   ├── Shared/
    │   │   ├── _Layout.cshtml           # Layout principal con Bootstrap 5
    │   │   ├── _ValidationScriptsPartial.cshtml
    │   │   └── Error.cshtml
    │   └── Books/
    │       ├── Index.cshtml             # Formulario de busqueda + tablas de resultados e historial
    │       └── Historial.cshtml         # Vista dedicada de historial completo
    └── wwwroot/
        ├── css/site.css                 # Estilos personalizados
        └── js/site.js                   # Validaciones JS y estados de carga
```

---

## Decisiones de Diseno

### Arquitectura

- **Patron MVC** con separacion clara de responsabilidades: Controladores, Modelos/ViewModels, Vistas y Servicios.
- **Capa de servicios** (`IOpenLibraryService`, `ISearchHistoryService`) inyectada via DI para facilitar testabilidad y desacoplamiento.
- **`IHttpClientFactory`** para manejo eficiente de conexiones HTTP hacia la API externa.

### Base de Datos

- **Entity Framework Core** como ORM para el mapeo objeto-relacional con Fluent API.
- **Stored Procedures** para las operaciones criticas de datos (insercion, consulta de historial, verificacion de duplicados), mejorando rendimiento y centralizando logica de negocio en la BD.
- **Tipo de tabla definido por el usuario** (`TipoLibroBusqueda`) para inserciones por lote eficientes.
- **Constraints CHECK** para validar integridad de datos (ano de publicacion > 0).
- **Indices no agrupados** en `Autor` y `FechaConsulta` para optimizar las consultas mas frecuentes.

### Frontend y UX

- **Bootstrap 5.3** como framework CSS para garantizar una interfaz moderna, profesional y responsiva.
- **Bootstrap Icons** para iconografia consistente.
- **Paleta de colores profesional:** Azul primario (`#0d6efd`) para transmitir confianza y profesionalismo, verde (`#198754`) para indicar resultados exitosos, y gris oscuro (`#212529`) para el historial.
- **Cards (tarjetas)** para separar visualmente cada seccion (busqueda, resultados, historial), facilitando la lectura y reduciendo la carga cognitiva.
- **Tablas con hover y striping** para mejorar la legibilidad de datos tabulares.
- **Estados vacios** con iconos y mensajes claros cuando no hay datos.
- **Feedback al usuario:** Mensajes de informacion (azul) para busquedas duplicadas, mensajes de error (rojo) para fallos de API, spinner de carga durante la busqueda.
- **Diseno responsivo** que se adapta correctamente a dispositivos moviles.

### Validaciones

- **Backend:** Data Annotations en `SearchViewModel` (`[Required]`, `[MinLength]`, `[MaxLength]`).
- **Frontend:** Validacion JavaScript nativa antes del envio del formulario + jQuery Unobtrusive Validation de ASP.NET Core.
- **Doble validacion** (cliente + servidor) para garantizar integridad y buena experiencia de usuario.

---

## Funcionalidades Extra Implementadas

| Extra                                     | Implementacion                                                     |
|-------------------------------------------|---------------------------------------------------------------------|
| Evitar busqueda duplicada en < 1 minuto   | SP `sp_VerificarBusquedaReciente` + validacion en controlador       |
| Entity Framework Core                     | DbContext con Fluent API, migraciones, mapeo de entidades           |
| Stored Procedures                         | 4 SPs: insercion individual, lote, consulta historial, verificacion |
| Bootstrap 5                               | Layout responsivo, cards, tablas estilizadas, iconos                |
| Validaciones JavaScript                   | Validacion de formulario, spinner de carga, filtro en historial     |

---

## Mejoras Pendientes

1. **Paginacion:** Implementar paginacion tanto en la tabla de resultados de la API como en el historial para manejar grandes volumenes de datos.
2. **Cache:** Agregar cache en memoria (IMemoryCache) o distribuido (Redis) para respuestas frecuentes de la API.
3. **Pruebas unitarias e integracion:** Crear proyecto de pruebas con xUnit para servicios, controlador y acceso a datos.
4. **Docker:** Containerizar la aplicacion y SQL Server para facilitar despliegue y replicacion del entorno.
5. **Autenticacion y autorizacion:** Implementar Identity para que cada usuario tenga su propio historial de busquedas.
6. **Logging estructurado:** Integrar Serilog para registros mas detallados y facilitar diagnostico en produccion.
7. **Rate limiting:** Controlar la frecuencia de peticiones a la API externa para evitar bloqueos.
8. **Busqueda avanzada:** Permitir filtrar por titulo, ano de publicacion, editorial o combinaciones.
9. **Exportacion de datos:** Agregar funcionalidad para exportar historial a CSV o Excel.
10. **Internacionalizacion (i18n):** Soporte para multiples idiomas en la interfaz de usuario.

---

## Tecnologias Utilizadas

| Tecnologia               | Version    | Proposito                        |
|--------------------------|-----------|----------------------------------|
| .NET SDK                 | 8.0.x     | Framework de desarrollo          |
| ASP.NET Core MVC         | 8.0       | Framework web (patron MVC)       |
| Entity Framework Core    | 8.0.25    | ORM para acceso a datos          |
| SQL Server               | Local     | Base de datos relacional         |
| Bootstrap                | 5.3.3     | Framework CSS responsivo         |
| Bootstrap Icons          | 1.11.3    | Iconografia                      |
| Open Library API         | -         | API publica de busqueda de libros|
