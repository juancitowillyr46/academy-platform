Quién: **Claude**.

## 1. Pruebas primero

- [ ] 1.1 `[Unit]` Validador del motivo
- [ ] 1.2 `[Int]` Suspender: efecto en miembros, invitaciones y la otra academia; reactivar
- [ ] 1.3 `[Int]` 404 y 409 sin cambios; 403, 401 y base (funciones y `update` directos)
- [ ] 1.4 `[Int]` Historial y sin acceso del administrador
- [ ] 1.5 Filas en `test-inventory.md`; las pruebas fallan antes del código

## 2. Base y API

- [ ] 2.1 Funciones, grants y migración
- [ ] 2.2 Slices `SuspendTenant` y `ReactivateTenant`
- [ ] 2.3 Mensajes en `packages/domain`

## 3. Cierre

- [ ] 3.1 Regenerar `v1.json` y `packages/api-client`; móvil: typecheck y Jest
- [ ] 3.2 `docs/`: 4.3, 5.2 y 5.4, 6.2; `CLAUDE.md`
- [ ] 3.3 Autorrevisión de aislamiento; pedir la revisión del Product Owner
- [ ] 3.4 Marcar la historia como Hecha en EP-01
- [ ] 3.5 `openspec validate --strict`; archivar
