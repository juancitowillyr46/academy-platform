## 1. Comprobación previa

- [x] 1.1 Generar `schema.d.ts` y hacer una llamada con `openapi-fetch` en Jest, en Expo Go y en la web; si falla, plan B del diseño (avisar al Product Owner). Hecho: generación, llamada en Jest y bundle de iOS con el cliente; la llamada real en el celular queda para HU-10.03 (sin sesión no hay token)

## 2. Pruebas primero

- [x] 2.1 `[Unit]` Token y academia en la llamada (`fetch` simulado): falla antes del código

## 3. Código

- [x] 3.1 API: `ApiProblem` con `Errors` en todas las respuestas Problem Details y `JsonNumberHandling.Strict`; regenerar `apps/api/openapi/v1.json`; `dotnet test` en verde
- [x] 3.2 `packages/api-client`: script `generate`, `schema.d.ts` generado e `index.ts`
- [x] 3.3 `shared/api` (`client.ts`, `query-client.ts`) y proveedor en `app/_layout.tsx`; pasa 2.1
- [x] 3.4 `mobile.yml`: `paths` con `v1.json` y paso de cliente al día; comprobar que un cliente desactualizado lo deja en rojo

## 4. Cierre

- [x] 4.1 Revisión de los 8 puntos de `tenant-isolation-reviewer.md` (toca la API)
- [x] 4.2 `[M]` La app sigue abriendo en el iPhone (Expo Go): vista por el Product Owner; la web no se revisó
- [x] 4.3 Aplicar los impactos en `docs/` (6.2, 3.8); marcar HU-10.02 como Hecha; nota en `iterations.md`
- [x] 4.4 `openspec validate --strict`; typecheck, lint, tests del móvil y `dotnet test` en verde; CI en verde
