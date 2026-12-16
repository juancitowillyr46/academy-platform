## Contrato

Sin rutas nuevas.

## Parte 1: el contrato (Claude)

Verificado en `v1.json` (2026-12-15): 19 esquemas vacíos (`BillingPeriod`, `BusinessType`, `ChargeStatus`, `ConceptCategory`, `ConsentChannel`, `ConsentPurpose`, `DocumentType`, `DominantFoot`, `EnrollmentStatus`, `Gender`, `InvitationRole`, `MemberRole`, `MemberStatus`, `PlayerStatus`, `Position`, `Relationship`, `TaxIdType`, `TaxRegime`, `TenantStatus`) y 15 operaciones sin `tenantId`.

- **Enumerados:** un transformador de esquema declara `type: string` y `enum` con los códigos de `UpperSnake`, los mismos que escribe `UpperSnakeEnumJsonConverterFactory`. Los enumerados salen vacíos porque ese convertidor es propio.
- **Parámetros:** en `OpenApiOperationTransformer`, cada `{nombre}` de la plantilla que no esté declarado se agrega (`in: path`, `string`, `uuid`). Un solo sitio; no se tocan los endpoints.
- **Móvil:** `apps/mobile/src/shared/api/client.ts` quita `tenantId` de los parámetros; con el contrato completo sigue igual. Se corrige solo lo que no compile (por ejemplo, `string` donde ahora se pide el enumerado).

## Parte 2: `ApiClient` (Codex)

`apps/web/src/shared/http/api-client.ts`: servicio inyectable sobre `HttpClient`. Solo importa **tipos** (`import type { paths } from "@academy-platform/api-client"`); no usa `openapi-fetch` ni `ng-openapi-gen`.

```ts
api.get('/api/v1/platform/tenants', { query: { page: 1, search: '' } });
api.post('/api/v1/platform/tenants/{id}/suspend', { params: { id }, body: { reason } });
```

- Un método por verbo del contrato; cada uno solo admite las rutas que tienen ese verbo.
- Los nombres de `params` se sacan de la propia ruta (tipo de plantilla `{nombre}`), no de una lista aparte.
- Devuelve `Observable` con el tipo de la respuesta 200 o 201; `void` si es 204.
- `params` y `body` son obligatorios cuando la ruta o la operación los piden.
- Parámetro de ruta ausente o vacío: `Observable` con error, sin petición. Los valores pasan por `encodeURIComponent`.
- Filtros `undefined`, `null` o `''` no se envían.
- Sin cabeceras, reintentos ni caché: el token y los errores son de HU-11.04.

El criterio 2 se comprueba con líneas `// @ts-expect-error` en la prueba: si algo inválido empezara a compilar, la compilación de pruebas falla.

**No verificado:** que Angular compile `packages/api-client` y `packages/domain` desde el workspace (publican TypeScript). Si falla, se agregan sus `src` al `include` de `tsconfig.app.json` y `tsconfig.spec.json`.
