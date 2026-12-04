# HU-00.11 Indicar el campo de un valor fuera de lista
MVP · S · Depende de: HU-00.06

Épica: [EP-00](README.md) · Estado: ver la tabla de la épica

**Objetivo:** que la API diga qué campo falló cuando llega un valor que no está en una lista cerrada, para que la app pueda señalarlo.

**Por refinar:** criterios y contrato se completan al evaluarla.
- Hoy responde 400 `VALIDATION_ERROR` sin `errors`, porque falla al leer el JSON. Comprobado con `relationship` en HU-02.04.
- Por decidir: si incluye otros errores de formato, como un número donde va un texto.

**Impacto en arquitectura:** —
**Impacto en documentación:** por definir.
