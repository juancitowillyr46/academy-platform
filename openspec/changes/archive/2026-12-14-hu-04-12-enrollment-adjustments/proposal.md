# HU-04.12 Ajustes de la inscripción tras probarla en el celular

Historia: [hu-04-12-enrollment-adjustments.md](../../../docs/backlog/epic-04-concepts-enrollments/hu-04-12-enrollment-adjustments.md)

## Why

Al probar la inscripción en el celular, la sección «Inscripción» de la ficha crece con cada concepto y no se entiende, y un documento ya guardado puede pasar desapercibido: si es de un adulto que no es acudiente, se piden nombres que luego se descartan.

## What Changes

- La inscripción devuelve los nombres de sus conceptos.
- En la ficha, «Inscripción» pasa a ser una tarjeta de tamaño fijo; el detalle de lo que se cobra va en una pantalla aparte, con «Quitar cobros».
- Consulta nueva de personas adultas por documento, usada en «Inscribir» y «Agregar acudiente».
- El error de acudiente menor sale en el campo del documento.
- Al vincular, el celular enviado completa a quien no lo tiene.
- La nota de los formularios cambia a «Completa los datos marcados con *.».

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities

- `enrollments`: la consulta devuelve los nombres de los conceptos.
- `players`: consulta por documento, campo del error de menor y celular al vincular.
- `mobile-players`: tarjeta y detalle de la inscripción, las dos pantallas de acudiente y la nota de los formularios.

## Impact

Módulos Billing y People, app móvil y cliente generado. Sin tablas ni migraciones. Documentación: 6.5 de `docs/conventions.md`. Datos personales: amplía a quién alcanza la búsqueda por documento.
