## 1. Documentación
- [x] 1.1 Historia literal, fila pendiente y contrato de EP-02; propuesta, diseño y un requisito/escenario por criterio

## 2. Pruebas primero
- [x] 2.1 Integración: coincidencia de jugadores, roles, exclusión, normalización y borrados (criterio 1)
- [x] 2.2 Integración: otros tipos y número libre (criterio 2)
- [x] 2.3 Integración: respuesta mínima, VIEWER, validación y aislamiento A/B (criterio 3)
- [x] 2.4 Adaptar integración de inscripción repetida al nuevo mensaje (criterio 4); inventario manual en el mismo commit

## 3. Implementación
- [x] 3.1 Slice CheckPlayerDocument y mensaje exclusivo de inscripción; pruebas anteriores pasan
- [x] 3.2 Hook de 400 ms en inscripción y edición, exclusión del jugador y bloqueo solo de coincidencia exacta
- [x] 3.3 Componente único de tarjeta ámbar para documento y celular, incluidos errores al guardar y número oculto
- [x] 3.4 Regenerar OpenAPI y api-client; aplicar impacto en catálogo 6.2

## 4. Verificación
- [x] 4.1 dotnet build y test completos; Jest, tipos y lint móvil
- [x] 4.2 Autorrevisión de ocho puntos de aislamiento; openspec validate --strict

## Cierre posterior a aprobación
- Prueba en celular por el PO y revisión del usuario pendientes.
- Marcar Hecha, archivar, push y PR solo cuando se autorice; fuera de esta entrega.
