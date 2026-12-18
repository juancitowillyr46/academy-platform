## Context
Consulta existente por documento devuelve adultos y datos personales: no sirve para jugadores menores. Ver historia y proposal. Diseño aprobado; sin decisiones pendientes.

## Decisions
- Slice `People/Features/CheckPlayerDocument`: GET `/api/v1/tenants/{tenantId}/players/document-in-use?documentType=TI&documentNumber=1098765432&exceptPlayerId={uuid?}`, 200 `{ "inUse": bool, "otherType": "RC" | null }`, OWNER/ADMIN/STAFF; VIEWER 403 `INSUFFICIENT_ROLE`, inválidos 400 `VALIDATION_ERROR`, otra academia 404 `RESOURCE_NOT_FOUND`.
- Mismas restricciones de entrada que `FindPersonByDocument`, en `CheckPlayerDocumentValidator` y filtro FluentValidation según 6.1; normalización `PersonQueries.NormalizeDocument`. Una consulta proyecta solo tipos, con filtros de Person y Player, sin edad ni datos personales. Coincidencia exacta prevalece; si hay varios otros tipos basta uno.
- POST `/api/v1/tenants/{tenantId}/players`: conservar 409 `DOCUMENT_ALREADY_EXISTS` y cambiar detalle a «Existe un jugador con ese documento.». PATCH `/people/{personId}` conserva «Ya hay otra persona con ese documento.».
- Hook de documento con 400 ms, clave por academia, tipo, número y exceptPlayerId; descartar resultados antiguos. Comparación exacta bloquea continuar o guardar. Un único componente para avisos de documento y celular; fallos de guardar también se presentan allí si son de celular, sin ocultar otras validaciones.

## Risks / Trade-offs
- Carrera entre consulta y guardado → conservar controles transaccionales al guardar.
- Datos de menores → respuesta mínima, roles y prueba A/B; no utilizar la búsqueda de adultos.
- Resultados obsoletos al escribir → verificar clave actual antes de mostrar o bloquear.

## Migration Plan
Sin migraciones ni cambios de permisos existentes; regenerar OpenAPI y api-client. Deshacer el slice y el consumo móvil si se revierte.
