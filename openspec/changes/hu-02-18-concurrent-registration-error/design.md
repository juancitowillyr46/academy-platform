# Design: HU-02.18 Corregir el error 500 al registrar el mismo jugador a la vez

## Context

- Verificado: `RegisterPlayerHandler` reintenta hasta 5 veces solo si la causa es `23505` (`DbException.SqlState`). Las dos pruebas de concurrencia (`RegisterPlayerTests`) corren una sola vez.
- Verificado: los ids son Guid v7 generados en la API; `RlsSessionInterceptor` usa `set_config(..., false)` al abrir la conexión.
- Sin verificar (Docker estaba apagado en la evaluación): la causa del 500. Hipótesis: `40P01` porque EF inserta las dos personas en orden distinto en cada petición (ids v7 del mismo milisegundo sin orden fijo).

## Decisions

**Contrato:** sin cambios en `POST /api/v1/tenants/{tenantId}/players`.

1. Reproducir: las dos pruebas usan un ciclo de 20 repeticiones con datos nuevos en cada una; se corren en local hasta ver el fallo y se anota el `SqlState` del log del servidor.
2. Si es `40P01` (o `40001`), la condición del reintento acepta también ese código; el resto del manejador no cambia. Si es otra causa, se detiene y se consulta (regla de iteraciones).
3. Criterio 3: prueba con un fallo de la base forzado (como «Registration is all or nothing») que comprueba 500 sin datos internos.

**Resultado (2026-12-06):** no se reprodujo (20 repeticiones; 100 repeticiones tres veces; suite completa, 522 pruebas). Decisión del Product Owner: no cambiar el reintento; `TenantApiFactory` guarda las excepciones que registra la API y las pruebas de concurrencia las muestran (tipo, `SqlState`, mensaje) si reciben un estado inesperado.

## Risks / Trade-offs

- [El fallo no aparece en 20 repeticiones locales] → se sube a 50 solo para reproducir y se deja en 20 en la prueba; si aun así no aparece, se informa sin corregir a ciegas.
- [Las pruebas tardan más] → 20 pares de peticiones son segundos; se acepta.
