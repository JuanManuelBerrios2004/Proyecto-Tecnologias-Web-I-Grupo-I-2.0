# ControlInventario

API ASP.NET Core .NET 10 con EF Core y MySQL.

## Configuración requerida

Defina la conexión antes de iniciar:

```powershell
$env:ConnectionStrings__ConnectionMySql = "Server=127.0.0.1;Port=3306;Database=<base>;User=<usuario>;Password=<contraseña>"
$env:Jwt__Key = "<clave-sintetica-de-al-menos-32-bytes>"
$env:Jwt__Issuer = "ControlInventario.Api"
$env:Jwt__Audience = "ControlInventario.Client"
$env:Jwt__ExpirationMinutes = "60"
```

No utilice la cuenta `root` ni publique contraseñas o claves.

## Instalación y datos de demostración

Ejecute [01_estructura.sql](database/01_estructura.sql) en una instalación MySQL 8.0 nueva. Defina las contraseñas de las cuentas ficticias y genere sus hashes con [el auxiliar local](database/README.md#instalación-y-cuentas-ficticias) y aplique [02_datos_demostracion.sql](database/02_datos_demostracion.sql) en la sesión donde definió los hashes. Configure la API con la conexión externa de esa instalación.

## Documentación de la API

[API pública](https://controlinventario-api-gdc5c3bpazfagvfy.chilecentral-01.azurewebsites.net) · [Swagger UI](https://controlinventario-api-gdc5c3bpazfagvfy.chilecentral-01.azurewebsites.net/swagger/index.html) · [OpenAPI JSON](https://controlinventario-api-gdc5c3bpazfagvfy.chilecentral-01.azurewebsites.net/openapi/v1.json)

En Development, la especificación está en `/openapi/v1.json` y la interfaz Swagger UI en `/swagger/index.html`.
En Production, ambas rutas se habilitan solo al establecer `OpenApi__Enabled=true` en la configuración externa del entorno.

Para probar un endpoint protegido, inicie sesión mediante `POST /api/Auth/login` y pegue el JWT en **Authorize**
sin el prefijo `Bearer`. Swagger UI agrega el encabezado de autorización. La API aplica los mismos roles y controles de sesión.

## Postman

Importe la [colección](postman/ControlInventario.postman_collection.json) y los entornos de [Desarrollo](postman/Desarrollo.postman_environment.json) y [Producción](postman/Produccion.postman_environment.json). Seleccione el entorno e introduzca los valores locales de las contraseñas de demostración. En Desarrollo use el perfil `https` en `https://localhost:7247`. El entorno Producción ya apunta a la [API publicada](https://controlinventario-api-gdc5c3bpazfagvfy.chilecentral-01.azurewebsites.net).

Empiece con el login de Administrador y cree el producto temporal. Inicie sesión como Empleado para registrar entrada, salida y consultar stock. Vuelva a Administrador para historial y baja lógica, y finalice con logout. [Secuencia completa por CU](postman/README.md#secuencia-de-demostración) · [Swagger local](https://localhost:7247/swagger/index.html)

## Movimientos e historial

- Administrador y Empleado pueden registrar entradas, salidas y movimientos genéricos con `Authorization: Bearer <token>`. Las rutas de escritura existentes y sus respuestas de éxito siguen disponibles. El campo `usuarioId` de entrada se admite por compatibilidad y el responsable registrado se obtiene del JWT.
- Una entrada usa `COMPRA_PROVEEDOR`. Una salida admite `VENTA` o `MERMA_DETERIORO`. Las observaciones admiten hasta 255 caracteres, incluidos los espacios.
- El detalle `GET /api/MovimientoInventario/{id}` y el listado `GET /api/MovimientoInventario/historial` requieren el rol Administrador. Las confirmaciones de registro incluyen `stockResultante`. Las lecturas históricas omiten ese campo y devuelven producto y responsable.
- El historial admite `fechaDesde`, `fechaHasta` (fechas `AAAA-MM-DD` en UTC) y `tipoMovimiento` (`ENTRADA` o `SALIDA`). Ambos días límite se incluyen completos. La consulta ordena por fecha y luego por ID descendente. Sin coincidencias, responde 200 con `data.datos` vacío y `data.mensaje` igual a «No existen movimientos registrados para el periodo seleccionado».
- La escritura usa UTC y la prueba de integración del servidor MySQL debe confirmar que su sesión conserva esas fechas en UTC.

## Sesiones

- El contrato de `POST /api/Auth/login` se conserva. Use ese token para las rutas protegidas y envíelo también en `POST /api/Auth/logout`. Después del cierre descarte el token; descarte la sesión local y vuelva al login si la API responde 401.
- `Jwt__InactivityMinutes` define minutos de inactividad. El valor predeterminado de **15 minutos** es una decisión técnica y se puede configurar con un entero positivo. Cada solicitud con un JWT y una cuenta válidos registra actividad. El plazo no amplía la expiración absoluta configurada por `Jwt__ExpirationMinutes`.
- El servidor admite un minuto de tolerancia de reloj al validar el JWT. El cierre elimina la sesión y el token permanece inválido durante todo el intervalo de validación, incluida la tolerancia.
- El registro de sesiones vive en memoria de la instancia. Los tokens previos a este cambio y los de una instancia reiniciada requieren iniciar sesión de nuevo. No se garantiza continuidad entre instancias. La confirmación de cierre y la limpieza en el navegador corresponden al cliente.
