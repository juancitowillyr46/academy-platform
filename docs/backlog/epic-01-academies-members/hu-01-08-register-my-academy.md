# HU-01.08 Registrar mi academia
Post-MVP · M · Depende de: EP-09, HU-03.05 — *por refinar*

Épica: [EP-01](README.md) · Estado: ver la tabla de la épica

**Descripción:** como administrador de un club, quiero registrar mi academia desde el móvil con mis datos como owner, para empezar a usar la plataforma sin depender del operador.

**Flujo (Supabase Auth + API, en dos pasos)**
1. **Cuenta:** el móvil llama a Supabase Auth (`signUp` con correo, contraseña y `full_name`) y Supabase envía el correo de confirmación. La API no maneja contraseñas ni usa la `service_role`.
2. **Sesión:** con el correo confirmado, el usuario inicia sesión; `GET /me/tenants` (HU-01.02) devuelve la lista vacía y la app ofrece "Registrar mi academia".
3. **Academia:** el móvil llama a `POST /api/v1/tenants`. En una transacción, la API crea el tenant y la membresía OWNER con `create_tenant` (la misma de HU-01.01), actualiza `profiles`, crea la suscripción `TRIALING` y registra las aceptaciones.
4. **Primer lugar (opcional):** el móvil llama a `POST /api/v1/tenants/{tenantId}/venues` (HU-03.05). Si se omite o falla, la academia ya existe y el lugar se agrega después.

**Criterios de aceptación (iniciales)**
1. `[Int]` Dado un usuario con correo confirmado que no ha creado academias por autorregistro, cuando registra su academia, entonces se crean el tenant (con el slug generado a partir del nombre, como en HU-01.01), la membresía OWNER, la suscripción `TRIALING` (con `trial_ends_at` según `trial_days` del plan de autorregistro) y las aceptaciones de términos y contrato de transmisión → 201.
2. `[Int]` Dada una petición sin la versión vigente de los términos o del contrato de transmisión, entonces responde 400 `VALIDATION_ERROR`.
3. `[Int]` Dado un usuario que ya creó una academia por autorregistro, entonces responde 409 `TENANT_LIMIT_REACHED` (más academias las crea el operador con HU-01.01).
4. `[Int]` Dado el registro, entonces el owner es siempre el usuario del token; la petición no puede indicar otro.
5. `[M]` En el móvil, el asistente sigue cuenta → confirmar correo → academia → "¿Dónde entrenan?"; el último paso se puede omitir y, si se completa, crea el lugar con HU-03.05.

**Contrato (borrador)**
- `POST /api/v1/tenants` → 201 + `Location` (requiere sesión; sin `tenantId` en la ruta, como `/me/tenants`)
- Petición: `{ name, businessType, ownerFullName, ownerPhone, termsAcceptedVersion, dpaAcceptedVersion }`
- Respuesta: `{ tenantId, name, slug, role, trialEndsAt }`
- Errores: 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 409 `TENANT_LIMIT_REACHED`

**Notas técnicas:**
- La "sede principal" es el primer lugar de entrenamiento (`venues`, ADR 0021); no se crean sucursales. El lugar no va en este endpoint para no acoplar el módulo Tenancy con Groups: lo crea el endpoint de HU-03.05.
- Módulos: el slice vive en Tenancy (`Features/RegisterTenant`). La suscripción de prueba y las aceptaciones son del módulo Platform: Tenancy las pide por `Platform.Contracts`, dentro de la misma transacción.
- Slug: lo genera la API con el generador de HU-01.01; el usuario no lo ve ni lo elige. Cambiarlo cuando el subdominio sea visible queda para EP-08.
- Aceptaciones: tabla nueva `agreement_acceptances` (zona Plataforma). Esta HU la crea y migra `dpa_accepted_version` y `dpa_accepted_at` desde `tenant_legal_profiles`.
- Prueba gratis: plan marcado con `is_signup_default` y duración `trial_days` (EP-09). El vencimiento lo maneja HU-09.06.
- Contra el abuso: correo confirmado y una academia por autorregistro por usuario. CAPTCHA, en pendientes.
- En producción, Supabase Auth necesita un SMTP propio para los correos de confirmación.

**Impacto en arquitectura:** tabla nueva `agreement_acceptances`; `create_tenant` compartida con HU-01.01.
**Impacto en documentación:** [5.4](../../data-model.md#54-diccionario-de-datos) (`agreement_acceptances`; quitar `dpa_*` de `tenant_legal_profiles`), [5.6](../../data-model.md#56-valores-de-listas-cerradas), [4.4](../../security.md#44-protección-de-datos-colombia) (dónde queda la aceptación del contrato de transmisión), catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `TENANT_LIMIT_REACHED`.
