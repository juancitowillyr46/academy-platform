## 1. Tests primero

- [x] 1.1 Crear `tests/AcademyPlatform.Architecture.Tests` con el lector de `.csproj` y las pruebas de D4 (una por escenario de `architecture-rules`); deben fallar o no compilar hasta crear los proyectos
- [x] 1.2 [V] cubierto por dotnet build sin advertencias (local y CI)
- [x] 1.3 Test `[M]`: prueba que verifica la existencia de los proyectos y archivos de configuración de `solution-structure`, incluidos `.claude/agents/*`

## 2. Esqueleto de la solución

- [x] 2.1 `global.json`, `.editorconfig`, `.gitattributes`, `Directory.Build.props`, `Directory.Packages.props`
- [x] 2.2 `AcademyPlatform.slnx` y los proyectos de `Shared/`, `Providers/`, `Hosts/` (D1, D2)
- [x] 2.3 Los ocho módulos con `<M>.Contracts` y `<M>` con `<M>Module.cs` (`Add<M>`, `Map<M>Endpoints`) (D3)
- [x] 2.4 `Program.cs` de `Api` llamando a los ocho `Add<M>` y `Map<M>Endpoints`
- [x] 2.5 Proyectos de prueba `UnitTests`, `Integration.Tests`, `E2E.Tests` (vacíos que no rompen `dotnet test`)
- [x] 2.6 `apps/api/CLAUDE.md` y `README.md` de la raíz

## 3. CI

- [x] 3.1 `.github/workflows/api.yml` (D6)
- [x] 3.2 Comprobar localmente `dotnet build`, `dotnet format --verify-no-changes` y `dotnet test` en verde, y que una violación de estilo y una referencia prohibida hacen fallar

## 4. Cierre

- [x] 4.1 openapi/v1.json no aplica aún (el host no tiene OpenAPI; lo crea una historia posterior de EP-00)
- [x] 4.2 Aplicar el impacto en `docs/architecture.md` 3.4 (nombres finales de proyectos, `global.json` en la raíz)
- [x] 4.3 La tabla de la épica la actualiza el orquestador (no se toca aquí)
- [x] 4.4 `openspec validate --strict`
