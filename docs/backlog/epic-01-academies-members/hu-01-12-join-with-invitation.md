# HU-01.12 Unirse a una academia con una invitación
MVP · M · Depende de: HU-01.04

Épica: [EP-01](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-01-12-join-with-invitation

**Descripción:** como invitado sin cuenta, quiero crear mi cuenta desde la invitación, eligiendo mi contraseña, para entrar a la academia sin pasos extra.

**Criterios de aceptación**
1. `[Int]` Dado un token válido, cuando se pide la vista previa sin sesión, entonces responde 200 con el nombre y el color de la academia, el rol, el correo de la invitación y si ese correo ya tiene cuenta. No cambia nada.
2. `[Int]` Dado un token vencido, revocado, ya usado o desconocido, entonces la vista previa y unirse responden 410 `INVITATION_EXPIRED` y no se crea ninguna cuenta. Dada una academia suspendida, responden 403 `TENANT_SUSPENDED`.
3. `[Int]` Dado un token válido y un correo sin cuenta, cuando se une con nombre, celular opcional y contraseña, entonces se crea la cuenta con el correo de la invitación, ya confirmado, y responde 200. La invitación sigue sin usar hasta aceptarla.
4. `[Int]` Dado un correo que ya tiene cuenta, cuando se une, entonces responde 409 `ACCOUNT_EXISTS` y no cambia nada.
5. `[Int]` Dada una contraseña de menos de 8 caracteres, un nombre vacío o un celular sin formato internacional, entonces responde 400 `VALIDATION_ERROR` con el campo, y no se crea la cuenta.
6. `[Int]` Dada una cuenta creada al unirse, cuando acepta la invitación (HU-01.04), entonces se crea su perfil con el nombre y el celular que escribió, en la misma transacción. Si ya tenía perfil, no cambia.
7. `[E2E]` Dado el registro público de Supabase Auth, cuando alguien intenta crear una cuenta con la clave pública, entonces lo rechaza: las cuentas nacen solo de una invitación.
8. `[Arq]` La clave secreta de Supabase solo la usa el adaptador de cuentas de `Providers.Supabase`; ningún módulo la referencia y nunca llega a una app.
9. `[E2E]` Dado Supabase local, cuando se une con una invitación, entonces se puede entrar con ese correo y esa contraseña, y unirse otra vez con el mismo correo responde 409 `ACCOUNT_EXISTS`.
10. `[Int]` Dada una invitación de la academia A, entonces la vista previa no muestra nada de otra academia y unirse no cambia nada en B. `anon` y `authenticated` no pueden ejecutar `preview_invitation`, y su resultado no incluye el token ni el hash.

**Contrato**
- `GET /api/v1/invitations/{token}` (sin sesión) → 200
  - Respuesta: `{ academyName, primaryColor, role, email, hasAccount }`
  - Errores: 403 `TENANT_SUSPENDED` · 410 `INVITATION_EXPIRED`
- `POST /api/v1/invitations/{token}/join` (sin sesión) → 200
  - Solicitud: `{ fullName, phone?, password }`
  - Respuesta: `{ email }`
  - Errores: 400 `VALIDATION_ERROR` · 403 `TENANT_SUSPENDED` · 409 `ACCOUNT_EXISTS` · 410 `INVITATION_EXPIRED`

**Notas técnicas:** unirse solo crea la cuenta. Después el móvil entra con el correo y la contraseña y acepta con `POST /api/v1/invitations/{token}/accept` (HU-01.04), sin que el usuario vea dos pasos. Así la base sigue actuando solo para el usuario de la sesión. La cuenta se crea con la API de administración de Supabase Auth (`POST /auth/v1/admin/users`, correo confirmado, nombre y celular en `user_metadata`), detrás de un puerto en `Shared.Contracts`. La vista previa y unirse leen la invitación con una función de la base (`preview_invitation`), porque no hay sesión ni academia en la ruta. `accept_invitation` crea el perfil con los datos de la cuenta si no existe. El registro público se cierra en `supabase/config.toml` (`enable_signup = false`); la mínima de contraseña pasa a 8.
**Impacto en arquitectura:** ADR 0033 (clave secreta de Supabase solo en el adaptador de cuentas); puerto de cuentas y su adaptador; función `preview_invitation`; cambio en `accept_invitation`; punto 8 de la autorrevisión de aislamiento.
**Impacto en documentación:** [4.3](../../security.md) (unirse con una invitación, registro cerrado), [3.2](../../architecture.md) (adaptador de cuentas), [5.4](../../data-model.md) (`profiles` se crea al aceptar), catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `ACCOUNT_EXISTS`; [pendientes](../../open-questions.md) (creación de `profiles` resuelta; registro cerrado y clave secreta en la nube); `.claude/agents/tenant-isolation-reviewer.md` (punto 8).
