Historia: [docs/backlog/epic-01-academies-members/hu-01-16-mobile-suspended-notice.md](../../../docs/backlog/epic-01-academies-members/hu-01-16-mobile-suspended-notice.md)

# Proposal: HU-01.16 Aviso de academia suspendida en el móvil

Quién: **Claude** (móvil). Rama: `hu-01-16-mobile-suspended-notice`. Depende de HU-01.15.

## Why

Un miembro de una academia suspendida debe entender por qué no puede usarla. Hoy la app devuelve a la selección de academia sin explicación, o muestra errores sueltos.

## What Changes

- Ante `403 TENANT_SUSPENDED` de la academia activa: se borran sus datos en memoria y se muestra el aviso (boceto 26b).
- Desde el aviso: «Cambiar de academia» (si tiene otra) y «Salir». Sin el motivo.

## Capabilities

### Modified Capabilities
- `mobile-tenant-context`: qué pasa cuando la academia activa está suspendida.

## Impact

- `apps/mobile`: cliente de la API, academia activa, ruta del aviso. Sin cambios en la API.
- Documentación: [6.5](../../../docs/conventions.md#65-convenciones-del-móvil-expo--react-native) (manejo de errores).
- **Delicada (datos en memoria de una academia sin acceso).**
