# Design: HU-02.17

## Context

Ya existen: la búsqueda de acudiente por documento, `consentRequest`, las opciones de listas, `FormScreen` y el aviso de la ficha.

## Goals / Non-Goals

**Goals:** criterios 1 a 10.
**Non-Goals:** paquete y cobros (HU-04.03), foto, autorización de imagen.

## Decisions

**Contrato:** `POST /api/v1/tenants/{tenantId}/players` (HU-02.23) y `POST /api/v1/tenants/{tenantId}/consents` `{ subjectPersonId, grantedByPersonId, purpose: "GENERAL", policyVersion, channel }`.

- **Un solo formulario en una ruta**, con el paso como estado: volver conserva lo escrito sin un almacén aparte.
- **Qué se llama** lo decide una función pura (petición de registro y autorización o ninguna): quién autoriza es el jugador si es adulto, si no el acudiente. Es lo que se prueba con `[Unit]`.
- **Botón deshabilitado:** sale de la validez del mismo esquema del formulario (al cambiar) y el mensaje de campo al salir de él; se usa el estado "Deshabilitado" de 6.5. `FormScreen` recibe esa condición como opción, sin cambiar las demás pantallas.
- **Errores:** el prefijo del campo (`player.`, `guardian.`) decide el paso.
- `joinedAt` se envía solo si se cambia el valor mostrado.
- **Autorización fallida:** se abre la ficha con el aviso; no se reintenta sola.
