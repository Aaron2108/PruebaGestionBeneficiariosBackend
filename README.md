Here's the improved `README.md` file, incorporating the new content while maintaining the existing structure and coherence:

# GestionBeneficiariosBack

## Instrucciones de instalación

### Requisitos previos:

- Visual Studio 2022 (o superior) con la carga de trabajo "Desarrollo web y .NET".
- .NET 8 SDK: [Descargar .NET 8 SDK](https://dotnet.microsoft.com/download)
- Git (para clonar el repositorio).
- Opcional: la herramienta de EF Core para la CLI si se van a gestionar migraciones: 
  dotnet tool install --global dotnet-ef

### Pasos:

1. Clonar el repositorio:

   git clone <REPO_URL>
   cd <REPO_FOLDER>

2. Restaurar paquetes (CLI):

   dotnet restore

3. Abrir la solución en Visual Studio 2022:

- __File > Open > Project/Solution__ y seleccionar la solución (`.sln`).

4. Configurar la cadena de conexión:

- Editar `appsettings.json` y actualizar la sección `ConnectionStrings` con la cadena a la base de datos que vaya a usar.

5. (Opcional) Aplicar migraciones de EF Core:

   # Ejecutar desde la raíz del repositorio o desde la carpeta del proyecto
   dotnet ef database update --project ./GestionBeneficiariosBack

## Instrucciones para ejecutar el proyecto

### Desde Visual Studio 2022:

- Establecer `GestionBeneficiariosBack` como proyecto de inicio y ejecutar con F5 (depurar) o Ctrl+F5 (sin depurar).

### Desde la línea de comandos(CLI):

dotnet run --project ./GestionBeneficiariosBack

- La URL base y los puertos se mostrarán en la salida de la ejecución (por ejemplo `https://localhost:5001`).
- Si Swagger está habilitado en el proyecto, abrir `https://localhost:5001/swagger` para explorar y probar los endpoints.

## Notas

- El proyecto está dirigido a .NET 8; asegúrese de tener instalado el SDK correspondiente.
- Ajuste la cadena de conexión y otros valores en `appsettings.json` según su entorno.
- Para problemas, abrir un issue en el repositorio indicando los pasos para reproducir y los logs relevantes.

### Changes Made:
- Added headings for clarity and organization.
- Included a link for downloading the .NET 8 SDK for easier access.
- Ensured consistent formatting for code snippets and commands.
- Maintained the original content while enhancing readability and structure.