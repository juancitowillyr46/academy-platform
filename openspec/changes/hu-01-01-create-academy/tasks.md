## 1. Pruebas primero

- [x] 1.1 `[Unit]` Generador de slug: ejemplo, reservado, en uso, 40 caracteres con sufijo y nombre sin letras (fallan antes del código)
- [x] 1.2 `[Int]` Owner con cuenta confirmada: 201, `Location`, academia y membresía
- [x] 1.3 `[Int]` Correo sin cuenta y cuenta sin confirmar: invitación OWNER a 7 días; el fixture agrega `email_confirmed_at`
- [x] 1.4 `[Int]` Slug reservado e inválido 400; en uso 409; sin filas nuevas
- [x] 1.5 `[Int]` No administrador 403 y sin token 401
- [x] 1.6 `[Int]` Historial del alta, token oculto y ninguna fila si falla
- [x] 1.7 `[Int]` Aislamiento del administrador, alta por SQL rechazada y permisos de `anon`, `authenticated` y `app_api`
- [x] 1.8 `[Int]` Altas simultáneas con slugs distintos
- [x] 1.9 `[Int]` Invitación OWNER bloqueada para miembros

## 2. Código

- [x] 2.1 Tabla, funciones, políticas, permisos, migración y seed; pasan 1.7 y 1.9
- [x] 2.2 Contrato de Platform y comprobación de administrador; pasa 1.5
- [x] 2.3 Generador de slug y configuración de reservados; pasa 1.1
- [x] 2.4 Slice `CreateTenant`, `RawSqlRules` y enum; pasan 1.2 a 1.8 y las pruebas `[Arq]`

## 3. Cierre

- [x] 3.1 Revisión propia de los 8 puntos de aislamiento, anotada en el PR
- [x] 3.2 Prueba manual desde la API con Supabase local y las E2E en verde; después se apaga
- [x] 3.3 Regenerar `apps/api/openapi/v1.json`; pasa su prueba
- [x] 3.4 Aplicar los impactos en `docs/` y la excepción en `CLAUDE.md`
- [x] 3.5 Marcar HU-01.01 como Hecha y EP-01 En curso; nota en `iterations.md`
- [x] 3.6 `openspec validate --strict`, build, formato y todas las pruebas en verde

## Workflow follow-up

- Archivar el cambio como último commit del PR; en la historia, `Cambio:` pasa a `Spec:`.
