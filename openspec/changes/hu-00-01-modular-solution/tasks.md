## 1. Tests primero

- [ ] 1.1 Crear `tests/AcademyPlatform.Architecture.Tests` con el lector de `.csproj` y las pruebas de D4 (una por escenario de `architecture-rules`); deben fallar o no compilar hasta crear los proyectos
- [ ] 1.2 Test `[V]`: script/paso que verifica `dotnet build` sin advertencias (se valida con la propia compilación en CI)
- [ ] 1.3 Test `[M]`: prueba que verifica la existencia de los proyectos y archivos de configuración de `solution-structure`, incluidos `.claude/agents/*`

## 2. Esqueleto de la solución

- [ ] 2.1 `global.json`, `.editorconfig`, `.gitattributes`, `Directory.Build.props`, `Directory.Packages.props`
- [ ] 2.2 `AcademyPlatform.slnx` y los proyectos de `Shared/`, `Providers/`, `Hosts/` (D1, D2)
- [ ] 2.3 Los ocho módulos con `<M>.Contracts` y `<M>` con `<M>Module.cs` (`Add<M>`, `Map<M>Endpoints`) (D3)
- [ ] 2.4 `Program.cs` de `Api` y `Worker` llamando a los ocho `Add<M>` y `Map<M>Endpoints`
- [ ] 2.5 Proyectos de prueba `UnitTests`, `Integration.Tests`, `E2E.Tests` (vacíos que no rompen `dotnet test`)
- [ ] 2.6 `apps/api/CLAUDE.md` y `README.md` de la raíz

## 3. CI

- [ ] 3.1 `.github/workflows/api.yml` (D6)
- [ ] 3.2 Comprobar localmente `dotnet build`, `dotnet format --verify-no-changes` y `dotnet test` en verde, y que una violación de estilo y una referencia prohibida hacen fallar

## 4. Cierre

- [ ] 4.1 Regenerar `apps/api/openapi/v1.json` (si aún no hay OpenAPI en el host, anotarlo en el informe: lo crea HU-00.02 o posterior)
- [ ] 4.2 Aplicar el impacto en `docs/architecture.md` 3.4 (nombres finales de proyectos, `global.json` en la raíz)
- [ ] 4.3 Marcar la historia como Hecha en la tabla de `docs/backlog/epic-00-api-foundations/README.md`
- [ ] 4.4 `openspec validate --strict`
