## Context

Comprobado en Supabase local: STAFF lee los datos legales y no los cambia; un ADMIN los cambia; el OWNER puede escribir la versión y la fecha del contrato; el OWNER no ve otra academia; el administrador de plataforma no puede escribir. El dígito de verificación del ejemplo de `data-model.md` es incorrecto. Sin comprobar: la API, dos primeros guardados a la vez y la validez legal.

## Goals / Non-Goals

**Goals:** que el owner guarde datos válidos y no pueda declarar un contrato que no firmó.

**Non-Goals:** registro del contrato por la API, lista de municipios, `If-Match`.

## Contrato

- `GET /api/v1/tenants/{tenantId}/legal-profile` (Bearer; OWNER, ADMIN) → 200. 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND` (otra academia o sin datos).
- `PUT` de la misma ruta (Bearer; OWNER), `{ legalName, taxIdType, taxId, taxIdDv, taxRegime, address, cityCode, phone, email }` → 200, al crear y al cambiar. Además 400 `VALIDATION_ERROR`.
- Respuesta de ambos: esos campos más `dpaAcceptedVersion` y `dpaAcceptedAt`.

## Decisions

- **Reglas de la petición (FluentValidation):** `legalName` y `address` obligatorios, hasta 200; `taxId` de 5 a 10 dígitos; `taxIdDv` de un dígito y correcto con NIT, vacío con CC; `cityCode` de 5 dígitos; `email` válido, hasta 254; `phone` opcional, `+` y 8 a 15 dígitos. Los textos no aceptan caracteres de control y se guardan sin espacios a los lados.
- **Dígito de verificación:** módulo 11 de la DIAN, función pura en `Domain/`, con prueba `[Unit]`.
- **Guardar:** EF lee la fila; si no existe la crea, si existe la cambia. El interceptor audita. Si nada cambia, no hay escritura. La transacción es `RepeatableRead`: si otro guardado se cruza (clave primaria o `40001`), se vuelve a leer y se guarda otra vez, hasta 5 intentos. Sin esto EF, que solo escribe los campos que cambian, podría mezclar los datos de dos guardados. Alternativa descartada: `insert ... on conflict`, porque se salta la auditoría.
- **Contrato firmado:** trigger `guard_tenant_legal_profile` (`before insert or update`): si el usuario de la base o de la sesión es `app_api` y las columnas `dpa_*` traen un valor (alta) o cambian (cambio), lanza `AP003`. El operador usa otro usuario. Alternativa descartada: permisos por columna, porque EF incluye todas las columnas al insertar.
- **Políticas:** `select` exige OWNER o ADMIN; `insert` y `update` exigen OWNER.

## Archivos

- `Modules/Tenancy/Features/GetLegalProfile/*`, `Features/SaveLegalProfile/*`, `Domain/`, `TenancyModule.cs`.
- `database/policies/tenant_legal_profiles.sql`, `database/functions/guard_tenant_legal_profile.sql`, `database/seed/seed_local.sql`.

## Migration Plan

Una migración `AddLegalProfileRules` con trigger y políticas; `Down` quita el trigger y devuelve las políticas anteriores.

## Risks / Trade-offs

- [El cambio del operador, hecho a mano, no queda en `audit_logs`] → se acepta en el piloto; pendiente en `open-questions.md`.
- [Dos guardados a la vez: vale el último] → ambos quedan en el historial.
- [Un municipio inexistente de 5 dígitos se acepta] → se decide con la facturación.
