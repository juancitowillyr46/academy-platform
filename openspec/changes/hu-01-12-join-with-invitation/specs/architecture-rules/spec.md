## ADDED Requirements

### Requirement: The Supabase secret key is used only by the accounts adapter
La clave secreta de Supabase SHALL leerse y enviarse solo en el adaptador de cuentas de `Providers.Supabase`. Ningún módulo SHALL referenciarla.

#### Scenario: [Arq] Clave secreta acotada
- **WHEN** se revisa el código de `src/`
- **THEN** la opción de la clave secreta solo aparece en el adaptador de cuentas y en sus opciones, y ningún proyecto de módulo la menciona
