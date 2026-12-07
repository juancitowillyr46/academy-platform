Historia: [docs/backlog/epic-01-academies-members/hu-01-11-academy-screens.md](../../../docs/backlog/epic-01-academies-members/hu-01-11-academy-screens.md)

# Proposal: HU-01.11 Pantallas de la academia: datos legales, miembros e invitar

## Why

El owner o admin necesita gestionar los datos legales y el equipo de su academia desde el celular, sin depender de la plataforma (ADR 0031). La API ya existe (HU-01.03, HU-01.05, HU-01.07); faltan las pantallas.

## What Changes

- **Móvil**:
  - Pestaña «Academia» (boceto 18): iniciales, nombre, «Tu rol: <rol>», bloque «Tu academia» para OWNER y ADMIN, y bloque «Tu cuenta» con «Cambiar de academia» y «Salir», que salen de Inicio.
  - Datos legales (boceto 20): formulario de `GET · PUT /legal-profile`, con el municipio elegido de una lista.
  - Miembros (boceto 21) con su hoja de acciones (21b): deshabilitar con confirmación o reactivar.
  - Invitar (boceto 22): correo y rol elegido en tarjetas.
  - Roles sin género en toda la app: «Dueño(a)», «Administrador(a)», «Staff», «Solo consulta».
- **`packages/domain`**: la lista DIVIPOLA de municipios con su búsqueda.
- Sin rutas de API, tablas ni migración.

## Capabilities

### New Capabilities
- `mobile-academy`: las pantallas del móvil de la pestaña Academia, sus datos legales, sus miembros y las invitaciones.

### Modified Capabilities
—

## Impact

- Móvil: la pestaña `academy` en `app/(app)/(tabs)`; las rutas `app/(app)/academy/` y `src/features/academy/`. La hoja de acciones y el formulario pasan de `features/players` a `shared/ui`, porque ahora los usan dos funciones.
- `packages/domain`: `municipalities` (datos y búsqueda) y las etiquetas de rol.
- Pruebas: una unitaria (Jest) para la lista; la revisión manual en el celular para las pantallas (6.3).
- Documentación: [3.5](../../../docs/architecture.md#35-reparto-de-funcionalidades-móvil-y-web) y [5.4](../../../docs/data-model.md#54-diccionario-de-datos) (`city_code`).
