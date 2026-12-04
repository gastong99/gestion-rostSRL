# ERP V2 — Sistema de gestión interna | Rostagno SRL

Aplicación web de gestión desarrollada para centralizar procesos administrativos, catálogos, inventario y compras de una empresa industrial. El sistema utiliza ASP.NET Core MVC, Razor Views, Entity Framework Core y SQL Server, con autenticación basada en ASP.NET Core Identity.

> **Estado del proyecto:** desarrollo activo. La solución cuenta con módulos funcionales y pruebas automatizadas para parte de la lógica de negocio. Antes de ofrecerla como producto comercial o desplegarla en producción deben completarse y verificarse las pruebas de integración, concurrencia, seguridad, instalación, respaldo y recuperación descritas en la guía de despliegue.

## Funcionalidades y módulos

### Administración

- Autenticación de usuarios mediante ASP.NET Core Identity.
- Gestión de usuarios y asignación de roles.
- Roles de aplicación: `Administrador` y `Operador`.
- Paneles de inicio diferenciados según permisos.

### Catálogos

- Categorías y clasificación de artículos.
- Artículos, atributos y datos comerciales (costo, precio y stock mínimo).
- Unidades de medida.

### Inventario

- Administración de depósitos.
- Existencias por combinación de artículo y depósito.
- Consulta del stock disponible y reservado.
- Registro y consulta de movimientos de inventario.
- Transferencias de stock entre depósitos.

### Compras

- Gestión de proveedores.
- Órdenes de compra y sus líneas de detalle.
- Confirmación y cancelación de órdenes.
- Recepción de cantidades de artículos en depósitos.
- Consulta de recepciones.

### Clientes

- Gestión de clientes personas y empresas.
- Datos de identificación, contacto y domicilio.
- Activación y desactivación de registros.

Los módulos aplican autorización por roles desde los controladores. Las operaciones de consulta y edición no tienen necesariamente los mismos permisos; los permisos concretos están definidos en cada acción.

## Tecnologías

| Área | Tecnología |
|---|---|
| Framework web | ASP.NET Core MVC sobre .NET 10 |
| Lenguaje | C# |
| Vistas | Razor Views |
| ORM | Entity Framework Core 10.0.12 |
| Base de datos | Microsoft SQL Server; LocalDB para desarrollo local en Windows |
| Autenticación y roles | ASP.NET Core Identity |
| Interfaz | Bootstrap, JavaScript y Bootstrap Icons |
| Validación cliente | jQuery Validation y jQuery Validation Unobtrusive |
| Librerías de interfaz adicionales | intl-tel-input e IMask |
| Pruebas | xUnit v3, Microsoft.NET.Test.Sdk y EF Core SQLite |

Las librerías frontend utilizadas por las vistas están incluidas en `TransformadoresApp/wwwroot/lib`. Esa carpeta forma parte de la aplicación y debe mantenerse en el repositorio y en cualquier distribución.

## Requisitos para desarrollo

- SDK de .NET 10.
- SQL Server LocalDB en Windows para utilizar la configuración de desarrollo incluida, o una instancia SQL Server configurada mediante la cadena de conexión.
- Visual Studio con soporte para .NET 10 o cualquier editor compatible con .NET CLI.
- Git para clonar y versionar el proyecto.

## Estructura de la solución

```text
ERP-V2/
├── TransformadoresApp/
│   ├── Areas/Identity/       # Páginas de autenticación de Identity
│   ├── Controllers/          # Controladores MVC y acciones autorizadas
│   ├── Data/                  # ApplicationDbContext y seeders
│   ├── Migrations/            # Migraciones de Entity Framework Core
│   ├── Models/                # Entidades agrupadas por dominio
│   │   ├── Catalogs/
│   │   ├── Customers/
│   │   ├── Inventory/
│   │   └── Purchasing/
│   ├── Services/              # Lógica de Inventario y Compras
│   │   ├── Interfaces/
│   │   ├── Inventory/
│   │   └── Purchasing/
│   ├── ViewModels/             # Modelos para vistas administrativas
│   ├── Views/                  # Vistas, modales y formularios Razor
│   ├── wwwroot/                # CSS, JavaScript, imágenes y librerías
│   └── TransformadoresApp.csproj
├── TransformadoresApp.Tests/   # Pruebas automatizadas
├── TransformadoresApp.sln
├── global.json
└── README.md
```

La solución separa los controladores MVC, las entidades de dominio, el acceso a datos y los servicios de Inventario y Compras. Los servicios se registran mediante inyección de dependencias en `Program.cs`.

## Configuración local

Todos los comandos siguientes se ejecutan desde la carpeta raíz, donde se encuentra `TransformadoresApp.sln`.

### 1. Restaurar dependencias

```powershell
dotnet restore TransformadoresApp.sln
```

### 2. Configurar la conexión a SQL Server

La configuración incluida en `TransformadoresApp/appsettings.json` utiliza SQL Server LocalDB:

```text
Server=(localdb)\MSSQLLocalDB;Database=TransformadoresDb;Trusted_Connection=True;
```

Para utilizar otra instancia, configurá la variable de entorno `ConnectionStrings__DefaultConnection`. Por ejemplo, en PowerShell:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=SERVIDOR;Database=TransformadoresDb;Trusted_Connection=True;TrustServerCertificate=True;"
```

No guardes credenciales ni cadenas de conexión sensibles en el repositorio. Para ambientes compartidos o producción, utilizá el mecanismo de secretos del entorno de hosting.

### 3. Configurar el administrador inicial

La aplicación crea los roles `Administrador` y `Operador` durante la inicialización. La creación del administrador inicial requiere configurar **ambas** variables de entorno antes del primer arranque:

```powershell
$env:BootstrapAdmin__Email = "admin@tu-dominio.local"
$env:BootstrapAdmin__Password = "Usa-Una-Frase-Larga-2026!"
```

El ejemplo es ilustrativo: reemplazalo por una contraseña única que no esté incluida en el repositorio. La política configurada en Identity requiere:

- 12 caracteres como mínimo.
- Al menos una mayúscula y una minúscula.
- Al menos un número.
- Al menos un carácter no alfanumérico.

Si las variables no están configuradas, se crean los roles, pero se omite la creación automática del administrador. El seeder no cambia la contraseña de una cuenta existente. Una vez creado el administrador inicial, quitá las variables del entorno o de la sesión:

```powershell
Remove-Item Env:BootstrapAdmin__Email -ErrorAction SilentlyContinue
Remove-Item Env:BootstrapAdmin__Password -ErrorAction SilentlyContinue
```

Los usuarios posteriores se gestionan desde el módulo de Administración, según los permisos de la aplicación.

### 4. Ejecutar la aplicación

El perfil HTTPS de `TransformadoresApp/Properties/launchSettings.json` configura el entorno `Development`. Para iniciarlo desde la consola:

```powershell
dotnet run --project TransformadoresApp --launch-profile https
```

También podés abrir `TransformadoresApp.sln` en Visual Studio y ejecutar el perfil HTTPS. La aplicación configura cultura `es-AR` como predeterminada y admite `es-AR` y `es-ES`.

### Inicialización de base de datos

- En entorno `Development`, `Program.cs` aplica automáticamente las migraciones pendientes al iniciar.
- El seeder de datos de referencia carga las unidades de medida iniciales (kilogramo, metro y unidad) cuando no existen.
- En ambientes distintos de `Development`, la aplicación no ejecuta `Database.Migrate()` al arrancar. Las migraciones deben aplicarse como parte del proceso de despliegue antes de iniciar la aplicación.

La guía [`TransformadoresApp/docs/CONFIGURACION-Y-DESPLIEGUE.md`](TransformadoresApp/docs/CONFIGURACION-Y-DESPLIEGUE.md) contiene pasos de preparación de base de datos, publicación y checklist de despliegue.

## Compilar y ejecutar las pruebas

Desde la raíz de la solución:

```powershell
dotnet build TransformadoresApp.sln
```

```powershell
dotnet test TransformadoresApp.sln
```

Para validar la configuración de publicación:

```powershell
dotnet build TransformadoresApp.sln -c Release
dotnet test TransformadoresApp.sln -c Release
```

El proyecto `TransformadoresApp.Tests` utiliza SQLite en memoria para aislar la base de datos de prueba. La suite incluye pruebas de validación de modelos y pruebas de servicios de inventario y compras, como movimientos, ajustes, transferencias, órdenes de compra, líneas y recepciones.

Las pruebas actuales no sustituyen pruebas de integración HTTP, pruebas en navegador ni pruebas de concurrencia sobre SQL Server. Esos escenarios deben ejecutarse antes de considerar el sistema listo para producción.

## Consideraciones de seguridad y operación

- La aplicación utiliza los roles `Administrador` y `Operador` para autorizar acciones.
- Los controladores MVC registran validación antifalsificación automática para solicitudes que modifican datos.
- Identity exige contraseñas de al menos 12 caracteres con mayúsculas, minúsculas, números y caracteres no alfanuméricos.
- Identity bloquea temporalmente el acceso después de cinco intentos fallidos, durante 15 minutos.
- La cookie de autenticación está configurada como HttpOnly, Secure y SameSite Lax, con expiración de ocho horas y renovación deslizante.
- LocalDB está previsto para desarrollo local en Windows, no para un despliegue comercial.
- En producción deben configurarse HTTPS, secretos, permisos mínimos de base de datos, logs, copias de seguridad y un procedimiento de restauración.
- Las operaciones concurrentes de stock y recepción requieren pruebas específicas antes de aceptar una carga multiusuario real.

## Autor

Desarrollado por Gastón Galotto.
