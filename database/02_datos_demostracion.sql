-- Datos ficticios para una instalación nueva de inventario_db.
-- Defina @hash_admin y @hash_empleado en esta misma sesión antes de ejecutar.
USE inventario_db;

SET @demo_zona_previa = @@SESSION.time_zone;
SET SESSION time_zone = '+00:00';

START TRANSACTION;

-- El formato Identity V3 que genera GenerarHashesDemo.cs tiene 61 bytes y marcador 0x01.
-- Si faltan hashes válidos o alguna tabla contiene filas, la carga completa se omite.
SET @cargar_demo = COALESCE(
    OCTET_LENGTH(FROM_BASE64(@hash_admin)) = 61
    AND LEFT(FROM_BASE64(@hash_admin), 1) = X'01'
    AND OCTET_LENGTH(FROM_BASE64(@hash_empleado)) = 61
    AND LEFT(FROM_BASE64(@hash_empleado), 1) = X'01', 0)
    AND NOT EXISTS (SELECT 1 FROM roles)
    AND NOT EXISTS (SELECT 1 FROM usuarios)
    AND NOT EXISTS (SELECT 1 FROM categorias)
    AND NOT EXISTS (SELECT 1 FROM productos)
    AND NOT EXISTS (SELECT 1 FROM historial_productos)
    AND NOT EXISTS (SELECT 1 FROM movimientos_inventario);

INSERT INTO roles (id, nombre)
SELECT 1, 'Administrador' WHERE @cargar_demo
UNION ALL
SELECT 2, 'Empleado' WHERE @cargar_demo;

INSERT INTO usuarios (id, rol_id, nombre_completo, email, password_hash, activo, creado_en)
SELECT 1, id, 'Administrador Demo', 'admin.demo@inventario.test', @hash_admin, 1, '2026-01-15 09:00:00'
FROM roles WHERE @cargar_demo AND nombre = 'Administrador'
UNION ALL
SELECT 2, id, 'Empleado Demo', 'empleado.demo@inventario.test', @hash_empleado, 1, '2026-01-15 09:00:00'
FROM roles WHERE @cargar_demo AND nombre = 'Empleado';

INSERT INTO categorias (id, nombre, descripcion, creado_en)
SELECT 1, 'Bebidas Demo', 'Productos ficticios de demostración', '2026-01-15 09:05:00' WHERE @cargar_demo
UNION ALL
SELECT 2, 'Librería Demo', 'Productos ficticios de demostración', '2026-01-15 09:05:00' WHERE @cargar_demo;

-- El stock del agua es 10 - 3 = 7. El cuaderno tiene una entrada de 5.
INSERT INTO productos (id, categoria_id, nombre, precio_compra, precio_venta, stock_actual, activo, creado_en)
SELECT 1, 1, 'Agua Demo', 3.20, 5.50, 7, 1, '2026-01-15 09:10:00' WHERE @cargar_demo
UNION ALL
SELECT 2, 2, 'Cuaderno Demo', 4.00, 7.00, 5, 1, '2026-01-15 09:10:00' WHERE @cargar_demo;

INSERT INTO movimientos_inventario
    (id, producto_id, usuario_id, tipo_movimiento, motivo, cantidad, observaciones, fecha_registro)
SELECT 1, 1, 2, 'ENTRADA', 'COMPRA_PROVEEDOR', 10, 'Recepción ficticia de agua', '2026-01-15 10:00:00' WHERE @cargar_demo
UNION ALL
SELECT 2, 1, 2, 'SALIDA', 'VENTA', 3, 'Venta ficticia de agua', '2026-01-15 11:00:00' WHERE @cargar_demo
UNION ALL
SELECT 3, 2, 2, 'ENTRADA', 'COMPRA_PROVEEDOR', 5, 'Recepción ficticia de cuadernos', '2026-01-15 10:15:00' WHERE @cargar_demo;

INSERT INTO historial_productos (id, producto_id, usuario_id, campo_modificado, fecha_modificacion)
SELECT 1, 1, 1, 'precio_venta', '2026-01-15 12:00:00' WHERE @cargar_demo;

COMMIT;

SET SESSION time_zone = @demo_zona_previa;
SELECT CASE WHEN @cargar_demo = 1 THEN 'Carga de demostración completada'
    ELSE 'Sin cambios: se necesitan ambos hashes Identity V3 y un esquema vacío'
    END AS resultado;
SET @hash_admin = NULL, @hash_empleado = NULL, @cargar_demo = NULL, @demo_zona_previa = NULL;
