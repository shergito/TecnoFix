# TecnoFix

## Configuracion local

La cadena de conexion y la clave inicial del administrador se configuran con
User Secrets; no se guardan en `appsettings.json`.

1. Configura la conexion a PostgreSQL desde la carpeta del proyecto:

   ```powershell
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=TecnoFixDb;Username=postgres;Password=REEMPLAZAR"
   ```

2. Para crear el administrador inicial en entorno Development, configura un
   correo y una clave propia que cumpla los requisitos de Identity (8 caracteres
   como minimo, mayuscula, minuscula, numero y simbolo):

   ```powershell
   dotnet user-secrets set "AdminInicial:Correo" "admin@ejemplo.local"
   dotnet user-secrets set "AdminInicial:Contrasena" "REEMPLAZAR-con-una-clave-fuerte-2026!"
   ```

3. Crea la base de datos y aplica las migraciones antes de iniciar:

   ```powershell
   dotnet ef database update
   dotnet run
   ```

El administrador inicial solo se crea en Development, cuando sus dos secretos
estan configurados y aun no existe ningun usuario con el rol `Admin`. El proceso
no cambia el rol de cuentas existentes. En otros entornos, configura la cadena
de conexion mediante una variable de entorno como
`ConnectionStrings__DefaultConnection` y administra las cuentas mediante el
flujo de registro/autenticacion.
