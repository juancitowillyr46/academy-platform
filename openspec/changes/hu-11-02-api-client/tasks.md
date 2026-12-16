## 1. Contrato (Claude)

- [ ] 1.1 Transformadores de enumerados y parámetros
- [ ] 1.2 Regenerar `v1.json` y `packages/api-client`; comparar el diff: solo `enum`, `type` y parámetros
- [ ] 1.3 `[V]` Ningún enumerado vacío y todo `{param}` declarado; `OpenApiContractTests` pasa
- [ ] 1.4 `[V]` Móvil: typecheck, lint y Jest
- [ ] 1.5 Autorrevisión de aislamiento (8 puntos)

## 2. Web (Codex, después de 1)

- [ ] 2.1 `[Unit]` `api-client.spec.ts` con `HttpTestingController` (parámetro codificado, filtro vacío, parámetro faltante) y las líneas `@ts-expect-error`. Fila en `test-inventory.md`
- [ ] 2.2 `ApiClient`
- [ ] 2.3 `[V]` Lint, compilación y pruebas de la web

## 3. Cierre (Codex)

- [ ] 3.1 6.4 de `conventions.md` (llamadas a la API)
- [ ] 3.2 Marcar la historia como Hecha en EP-11
- [ ] 3.3 `openspec validate hu-11-02-api-client --strict`; archivar como último commit del PR
