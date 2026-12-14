# Unicidad del nombre de cuadrilla por unidad

## Diagnóstico y protección de la API

La migración Laravel `2026_10_29_000001_create_catalogos_tables.php` es la propietaria de `cuadrillas`.
Tiene FK e índice de unidad, pero no una restricción única por nombre. `CuadrillaConfiguracion.cs` y
`Fixa.Api.Tests/Datos/schema.sql` reflejan ese esquema. La migración EF inicial `EsquemaDeLaravel` no crea esas tablas.

En la API el nombre se recorta con `Trim()`, se compara por igualdad de PostgreSQL y no se normaliza a
minúsculas. Las cuadrillas no tienen columna de borrado lógico; solo se elimina una fila libre de técnicos
y programaciones. No se consultó ni modificó Supabase/producción.

`GestorCuadrillas` ahora ejecuta la validación y escritura dentro de una transacción Read Committed con
bloqueo de la fila de la unidad (`FOR UPDATE` parametrizado). Las altas, ediciones y bajas de la misma
unidad se serializan. La segunda operación con el mismo nombre detecta el conflicto y devuelve 409.
Esto protege las escrituras de FIXA API, no las escrituras externas que no participen en el bloqueo.

## Migración a coordinar con el propietario de FIXA Back

En una base descartable de desarrollo, revisar primero:

```sql
SELECT unidad_id, nombre, count(*) AS cantidad
FROM cuadrillas GROUP BY unidad_id, nombre HAVING count(*) > 1;

SELECT id, unidad_id, nombre FROM cuadrillas WHERE nombre <> btrim(nombre);
```

Si hay duplicados, el equipo debe resolverlos manualmente sin perder relaciones. Confirmar la colación,
la comparación exacta vigente y el uso de nombres recortados en todos los escritores. No borrar datos.

Propuesta de migración **solo en Laravel** (no ejecutada ni incorporada a ese repositorio):

```php
Schema::table('cuadrillas', function (Blueprint $table) {
    $table->unique(['unidad_id', 'nombre'], 'cuadrillas_unidad_id_nombre_unique');
});
```

Reversión de esa migración:

```php
Schema::table('cuadrillas', function (Blueprint $table) {
    $table->dropUnique('cuadrillas_unidad_id_nombre_unique');
});
```

Una vez aprobada y probada, reflejar el índice en `CuadrillaConfiguracion.cs`, actualizar el snapshot EF
sin repetir DDL de Laravel y regenerar el esquema de pruebas. Verificar altas concurrentes tanto por API
como por SQL, edición y reversión en PostGIS. El manejador de errores ya reconoce ese nombre de restricción.
La garantía global de BD queda pendiente hasta completar dicha coordinación.
