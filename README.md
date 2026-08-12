# StellarMinds

**StellarMinds** es una aplicación web para la gestión de un observatorio astronómico. Centraliza usuarios, equipamiento, préstamos, observaciones y auditorías, con acceso diferenciado por roles y asistencia de Google Gemini para evaluar configuraciones de observación.

El proyecto fue desarrollado con una arquitectura por capas, un frontend ASP.NET Core MVC y una Web API protegida con JWT.

## Funcionalidades

### Administrador
- Alta de usuarios y asignación de roles.
- Gestión de telescopios, monturas, cámaras y oculares.
- Consulta de socios asociados al uso de telescopios.
- Auditoría de préstamos.
- Ranking de objetos celestes observados.

### Coordinador
- Registro de préstamos de equipamiento.
- Gestión de devoluciones.
- Consulta de socios por telescopio.
- Ranking de objetos celestes observados.

### Socio
- Registro de observaciones astronómicas.
- Evaluación asistida por Gemini de la configuración utilizada.
- Consulta del historial de préstamos por mes y año.
- Ranking de objetos celestes observados.

## Tecnologías

- **.NET 10**
- **ASP.NET Core MVC**
- **ASP.NET Core Web API**
- **Entity Framework Core**
- **SQL Server / LocalDB**
- **JWT Bearer Authentication**
- **Google Gemini API**
- **Bootstrap**
- **Razor Views**
- **Swagger / OpenAPI**

## Arquitectura

El repositorio separa presentación, API, casos de uso, lógica de aplicación, dominio y acceso a datos.

```text
StellarMinds
├── Obligatorio_DWIA/           # Frontend ASP.NET Core MVC
├── Backend/
│   ├── API/                    # Web API, JWT y servicio Gemini
│   ├── CasosDeUso/             # DTOs e interfaces de casos de uso
│   ├── LogicaAplicacion/       # Implementación de casos de uso y mappers
│   ├── LogicaNegocio/          # Entidades, value objects y contratos de repositorio
│   ├── LogicaAccesoDatos/      # Entity Framework Core, repositorios y migraciones
│   └── ExcepcionesPropias/     # Excepciones de dominio/aplicación
├── database/                   # Precarga de datos para demo
├── docs/                       # Documentación y diagramas
├── scripts/                    # Utilidades para ejecución local
└── .github/workflows/          # Integración continua
```

Flujo principal:

```text
Navegador
   │
   ▼
ASP.NET Core MVC
   │ HTTP + JWT
   ▼
ASP.NET Core Web API
   │
   ▼
Casos de uso / Dominio
   │
   ▼
Entity Framework Core
   │
   ▼
SQL Server
```

## Requisitos

Para ejecutarlo localmente se recomienda:

- Windows 10/11.
- .NET 10 SDK.
- Visual Studio 2022 o una versión compatible con .NET 10, o Visual Studio Code.
- SQL Server LocalDB o SQL Server.
- SQL Server Management Studio, opcional pero recomendado para ejecutar la precarga.
- Una API key de Google Gemini únicamente si se desea utilizar la evaluación asistida de observaciones.

## Configuración local

### 1. Clonar el repositorio

Cloná el repositorio y abrí una terminal en la carpeta raíz `StellarMinds`.

### 2. Restaurar dependencias

```bash
dotnet restore StellarMinds.slnx
```

### 3. Configurar secretos locales

El repositorio **no contiene claves JWT ni API keys**. Para configurarlas en Windows se incluye un script que genera automáticamente una clave JWT segura y permite cargar opcionalmente la API key de Gemini:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\CONFIGURAR_SECRETOS_LOCAL.ps1
```

También pueden configurarse manualmente:

```bash
dotnet user-secrets set "Jwt:Key" "UNA_CLAVE_SEGURA" --project Backend/API/API.csproj
dotnet user-secrets set "Gemini:ApiKey" "TU_API_KEY" --project Backend/API/API.csproj
```

La API puede ejecutarse sin Gemini si no se utiliza la evaluación de observaciones, pero **`Jwt:Key` es obligatoria** para iniciar el backend.

### 4. Crear la base de datos

La configuración de desarrollo utiliza por defecto:

```text
Server=(localdb)\MSSQLLocalDB
Database=ObligatorioDWIA
```

Las migraciones de Entity Framework Core están incluidas en `Backend/LogicaAccesoDatos/Migrations`.

Si `dotnet ef` está disponible:

```bash
dotnet ef database update --project Backend/LogicaAccesoDatos/LogicaAccesoDatos.csproj --startup-project Backend/API/API.csproj
```

Si el comando no está instalado:

```bash
dotnet tool install --global dotnet-ef
```

### 5. Cargar datos de demostración

Una vez creada la estructura de la base, ejecutar:

```text
database/PrecargaDemo.sql
```

sobre la base `ObligatorioDWIA`.

> **Atención:** la precarga elimina los datos funcionales existentes antes de insertar el dataset de demostración. Debe utilizarse únicamente en un entorno local/de prueba.

La precarga contiene usuarios, equipos, préstamos, observaciones, objetos celestes y auditorías para poder recorrer las funcionalidades sin cargar información manualmente.

## Usuarios de demo

| Rol | Usuario | Contraseña |
|---|---|---|
| Administrador | `admin` | `Stellar1!` |
| Coordinador | `coord` | `Stellar1!` |
| Socio | `joaquin` | `Stellar1!` |

Estas credenciales pertenecen exclusivamente al dataset local de demostración.

## Ejecución

### Opción rápida en Windows

Luego de configurar secretos y base de datos:

```text
scripts/INICIAR_LOCAL.bat
```

El script levanta los dos proyectos necesarios.

### Ejecución manual

Terminal 1 — API:

```bash
cd Backend/API
dotnet run --launch-profile http
```

Terminal 2 — MVC:

```bash
cd Obligatorio_DWIA
dotnet run --launch-profile http
```

Servicios locales:

| Servicio | URL |
|---|---|
| Aplicación MVC | `http://localhost:5214` |
| API | `http://localhost:5170` |
| Swagger | `http://localhost:5170/swagger` |

## Gemini

La integración con Gemini se utiliza en el alta de observaciones para evaluar la compatibilidad de una configuración astronómica.

La API key nunca debe agregarse a `appsettings.json` ni commitearse al repositorio. En desarrollo se recomienda almacenarla con **ASP.NET Core User Secrets** mediante `Gemini:ApiKey`.

Sin una API key válida, el resto del sistema continúa siendo utilizable; únicamente la funcionalidad que consulta Gemini no podrá completar la evaluación.

## Seguridad

- Los endpoints protegidos utilizan **JWT Bearer Authentication**.
- Los permisos de la API se controlan por rol: `ADMINISTRADOR`, `COORDINADOR` y `SOCIO`.
- La clave de firma JWT se obtiene desde configuración segura y no está incluida en el código fuente.
- La API key de Gemini tampoco se versiona.
- CORS se limita a los orígenes locales configurados para el frontend MVC.

## Datos de demostración

`database/PrecargaDemo.sql` carga un escenario completo para presentación, incluyendo:

- 11 usuarios.
- 24 equipos.
- 14 préstamos.
- 18 objetos celestes.
- 28 observaciones.
- Registros de auditoría.

## Documentación adicional

Dentro de `docs/` se conservan los principales diagramas técnicos del proyecto:

- Diagrama de casos de uso.
- Diagrama UML.
- Diagrama de capas del flujo de observaciones.

## Integración continua

El repositorio incluye un workflow de **GitHub Actions** que restaura dependencias y compila la solución en cada `push` o `pull request` hacia `main` o `master`.

## Nota

StellarMinds fue desarrollado como proyecto académico y posteriormente acondicionado para su presentación como proyecto de portfolio. La precarga y las credenciales incluidas son exclusivamente de demostración.
