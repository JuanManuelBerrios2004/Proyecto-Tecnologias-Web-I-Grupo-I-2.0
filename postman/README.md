# ControlInventario en Postman

Importe los tres archivos con **Import** en Postman.

- [Colección ControlInventario](ControlInventario.postman_collection.json)
- [Entorno Desarrollo](Desarrollo.postman_environment.json)
- [Entorno Producción](Produccion.postman_environment.json)

Desarrollo usa `https://localhost:7247`, la URL del perfil `https` de `launchSettings.json`. Inicie la API con ese perfil y un certificado de desarrollo de confianza.

```powershell
dotnet run --project ControlInventario.Api --launch-profile https
```

Producción ya incluye la [URL HTTPS del App Service](https://controlinventario-api-gdc5c3bpazfagvfy.chilecentral-01.azurewebsites.net) en `base_url`. Use los enlaces de la API y Swagger en el Anexo B.

Seleccione el entorno y complete **solo los valores locales** de `clave_admin` y `clave_empleado` con las contraseñas de las cuentas ficticias generadas en la [instalación de demostración](../database/README.md). Conserve los valores compartidos y las exportaciones vacíos. El login escribe `data.token` en `token` del entorno seleccionado. Al cambiar de rol, el login sustituye ese valor. El logout exitoso lo deja vacío. Los IDs sembrados y los IDs temporales se administran en las variables de la colección.

## Secuencia de demostración

Use una instalación de demostración de `inventario_db` para las peticiones de escritura. La colección combina roles y resultados esperados distintos. Ejecute las peticiones indicadas en este orden en lugar de enviar toda la colección con un solo token.

1. **CU-01, Administrador.** Inicie sesión como Administrador y compruebe `200`. El correo inexistente sirve como ejemplo `401` sin modificar el token actual.
2. **CU-02, catálogo.** Liste y consulte, cree y edite el producto temporal. El alta guarda `producto_temporal_id` e inicia stock en cero. Pruebe el precio inválido `400`. Reserve la baja para después de los movimientos.
3. **CU-06, categorías.** Lea y cree la categoría temporal, edítela y elimínela. La petición de duplicado usa el nombre sembrado y espera `409`. El producto temporal usa la categoría sembrada, por lo que no bloquea la eliminación de la categoría temporal.
4. **CU-01, Empleado.** Inicie sesión como Empleado. Puede repetir las lecturas de categorías. Las peticiones de catálogo e historial marcadas para este rol esperan `403`.
5. **CU-03 y CU-04, movimientos.** Con el producto temporal activo, registre 10 unidades de entrada. Consulte su stock y precio, registre una venta de 3 y una merma de 1 por la ruta genérica. Quedan 6 unidades. Los ejemplos de cantidad cero y stock insuficiente esperan `400` y `409`, respectivamente.
6. **CU-05, stock.** Consulte ambas rutas con el token de Empleado o Administrador. Pruebe el filtro inválido `400` y la petición sin token `401`.
7. **CU-07, Administrador.** Vuelva a iniciar sesión como Administrador. Consulte el detalle sembrado y el historial del 15 de enero de 2026 UTC. El rango invertido espera `400`. Para ver los movimientos que acaba de crear, cambie ambas fechas al día UTC de la demostración y ajuste o retire el filtro de tipo. Puede finalizar la baja del producto temporal de CU-02.
8. **CU-08, cierre.** Cierre la sesión activa para comprobar `200` y el vaciado de `token`. La segunda petición se envía sin token y espera `401`.

Cada petición incluye una descripción, el estado HTTP esperado y un script de verificación. Para el Anexo D ejecute y capture el camino feliz y un error controlado de cada CU, con el pie de figura correspondiente. Las peticiones exportadas son ejemplos que puede ejecutar en el entorno que corresponda. Use las escrituras únicamente con datos ficticios.

[Swagger en Producción](https://controlinventario-api-gdc5c3bpazfagvfy.chilecentral-01.azurewebsites.net/swagger/index.html) · [OpenAPI JSON en Producción](https://controlinventario-api-gdc5c3bpazfagvfy.chilecentral-01.azurewebsites.net/openapi/v1.json)

[Swagger local](https://localhost:7247/swagger/index.html) · [OpenAPI JSON local](https://localhost:7247/openapi/v1.json)
