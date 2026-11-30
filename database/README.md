# Base de datos reproducible

[01_estructura.sql](01_estructura.sql) reproduce el esquema de `inventario_db` capturado con `SHOW CREATE` en MySQL 8.0.46. Incluye las seis tablas, sus tipos, índices, restricciones, relaciones y valores predeterminados. Los contadores de las claves autoincrementales empiezan de nuevo en la instalación nueva.

- El índice único de `roles.nombre` y `categorias.nombre` se llama `nombre` en el servidor. EF usa nombres de modelo distintos para esos dos índices.
- `historial_productos` conserva `valor_anterior` y `valor_nuevo` como columnas opcionales. EF registra los campos auditados que usa la aplicación y deja esas dos columnas en `NULL`.
- InnoDB conserva el comportamiento restrictivo de las claves foráneas. El esquema usa `utf8mb4` y `utf8mb4_0900_ai_ci`. El DDL se comprobó por metadatos. Su ejecución en una instalación nueva sigue pendiente.

## Instalación y cuentas ficticias

Use una instalación MySQL 8.0 nueva, incluida la futura instancia de Azure. El primer script crea `inventario_db` y está pensado para que se detenga la ejecución ante el primer error. En Workbench active la opción de detenerse ante errores. Si `inventario_db` ya existe, deténgase y revise el destino antes de continuar.

1. Ejecute [01_estructura.sql](01_estructura.sql) desde un usuario autorizado a crear la base y las tablas.
2. Desde la raíz del repositorio, ejecute el auxiliar local con el SDK .NET 10.

   ```powershell
   dotnet run --file database/GenerarHashesDemo.cs
   ```

3. Introduzca en la terminal una contraseña de demostración para cada cuenta. El auxiliar usa ASP.NET Core `PasswordHasher` y muestra solamente dos sentencias `SET` con hashes Identity V3 compatibles con `AuthService`. Guarde las contraseñas en su gestor local. Mantenga los hashes generados fuera del repositorio.
4. Pegue ambos `SET` en su cliente SQL y ejecute [02_datos_demostracion.sql](02_datos_demostracion.sql) **en la misma conexión**. Si faltan los hashes o alguna de las seis tablas contiene datos, se omite la carga. El script limpia las variables de hash al terminar. Use una sesión dedicada y deténgase ante el primer error. Si un error deja abierta la transacción, ejecute `ROLLBACK` antes de cerrar la sesión.

| Rol | Correo ficticio |
|---|---|
| Administrador | `admin.demo@inventario.test` |
| Empleado | `empleado.demo@inventario.test` |

La demostración parte de dos categorías, dos productos y tres movimientos con fecha **2026-01-15 UTC**. `Agua Demo` tiene 7 unidades después de una entrada de 10 y una venta de 3. `Cuaderno Demo` tiene 5 unidades por su entrada inicial. Hay una fila ficticia de auditoría de precio. Los IDs iniciales son deterministas y los usa la colección Postman.

El script de datos está destinado a la instalación nueva, y el usuario que ejecuta la API se configura externamente. Los archivos SQL carecen de cuentas de servidor, permisos, contraseñas y hashes concretos. [Uso con Postman](../postman/README.md)
