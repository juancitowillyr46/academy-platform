## 1. Pruebas primero

- [ ] 1.1 `[Unit]` Generador de slug: ejemplo, reservado, en uso, 40 caracteres con sufijo y nombre sin letras (fallan antes del código)
- [ ] 1.2 `[Int]` Owner con cuenta confirmada: 201, `Location`, academia y membresía
- [ ] 1.3 `[Int]` Correo sin cuenta y cuenta sin confirmar: invitación OWNER a 7 días; el fixture agrega `email_confirmed_at`
- [ ] 1.4 `[Int]` Slug reservado e inválido 400; en uso 409; sin filas nuevas
- [ ] 1.5 `[Int]` No administrador 403 y sin token 401
- [ ] 1.6 `[Int]` Historial del alta, token oculto y ninguna fila si falla
- [ ] 1.7 `[Int]` Aislamiento del administrador, alta por SQL rechazada y permisos de `anon`, `authenticated` y `app_api`
- [ ] 1.8 `[Int]` Altas simultáneas con slugs distintos
- [ ] 1.9 `[Int]` Invitación OWNER bloqueada para miembros

## 2. Código

- [ ] 2.1 Tabla, funciones, políticas, permisos, migración y seed; pasan 1.7 y 1.9
- [ ] 2.2 Contrato de Platform y comprobación de administrador; pasa 1.5
- [ ] 2.3 Generador de slug y configuración de reservados; pasa 1.1
- [ ] 2.4 Slice `CreateTenant`, `RawSqlRules` y enum; pasan 1.2 a 1.8 y las pruebas `[Arq]`

## 3. Cierre

- [ ] 3.1 Revisión propia de los 8 puntos de aislamiento, anotada en el PR
- [ ] 3.2 Prueba manual desde la API con Supabase local y las E2E en verde; después se apaga
- [ ] 3.3 Regenerar `apps/api/openapi/v1.json`; pasa su prueba
- [ ] 3.4 Aplicar los impactos en `docs/` y la excepción en `CLAUDE.md`
- [ ] 3.5 Marcar HU-01.01 como Hecha y EP-01 En curso; nota en `iterations.md`
- [ ] 3.6 `openspec validate --strict`, build, formato y todas las pruebas en verde

## Workflow follow-up

- Archivar el cambio como último commit del PR; en la historia, `Cambio:` pasa a `Spec:`.
