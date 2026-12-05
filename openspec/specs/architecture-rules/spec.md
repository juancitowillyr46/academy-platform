# architecture-rules Specification

## Purpose

Reglas de dependencia entre proyectos de la solución .NET (módulos, `*.Contracts`, `Shared.*`, `Providers.*` y hosts), verificadas con tests de arquitectura para que el monolito modular no se acople con el tiempo.

## Requirements

### Requirement: Dependency rules between projects
Ningún módulo SHALL referenciar el núcleo de otro módulo (solo su `*.Contracts`) ni `Providers.Supabase`; `Shared.Kernel` SHALL NOT referenciar a ningún otro proyecto de la solución; solo el host SHALL referenciar todos los proyectos. Un test de arquitectura SHALL fallar indicando la dependencia prohibida cuando un cambio viola una regla.

#### Scenario: [Arq] Un módulo referencia el núcleo de otro
- **WHEN** el proyecto de un módulo referencia el núcleo de otro módulo (no su `*.Contracts`)
- **THEN** el test de arquitectura falla y el mensaje nombra el proyecto origen y la dependencia prohibida

#### Scenario: [Arq] Un módulo referencia Providers.Supabase
- **WHEN** el proyecto de un módulo referencia `AcademyPlatform.Providers.Supabase`
- **THEN** el test de arquitectura falla y el mensaje nombra la dependencia prohibida

#### Scenario: [Arq] Shared.Kernel referencia a otro proyecto
- **WHEN** `AcademyPlatform.Shared.Kernel` referencia a otro proyecto de la solución
- **THEN** el test de arquitectura falla y el mensaje nombra la dependencia prohibida

#### Scenario: [Arq] Un proyecto que no es host referencia todo
- **WHEN** un proyecto que no es host referencia un proyecto fuera de las reglas permitidas
- **THEN** el test de arquitectura falla indicando la dependencia

#### Scenario: [Arq] El estado actual cumple las reglas
- **WHEN** corren los tests de arquitectura sobre la solución sin cambios
- **THEN** todos pasan

### Requirement: The Supabase secret key is used only by the accounts adapter
La clave secreta de Supabase SHALL leerse y enviarse solo en el adaptador de cuentas de `Providers.Supabase`. Ningún módulo SHALL referenciarla.

#### Scenario: [Arq] Clave secreta acotada
- **WHEN** se revisa el código de `src/`
- **THEN** la opción de la clave secreta solo aparece en el adaptador de cuentas y en sus opciones, y ningún proyecto de módulo la menciona
