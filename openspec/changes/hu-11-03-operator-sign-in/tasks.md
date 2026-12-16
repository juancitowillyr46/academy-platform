Quién: **Codex**.

## 1. Pruebas primero

- [ ] 1.1 `[Unit]` Entrada correcta y credenciales que no coinciden
- [ ] 1.2 `[Unit]` Cuenta que no es operador: cierra sesión y avisa
- [ ] 1.3 `[Unit]` Guarda sin sesión → `/entrar`
- [ ] 1.4 Filas en `docs/test-inventory.md`; las pruebas fallan antes del código

## 2. Código

- [ ] 2.1 Cliente de Supabase, `Session`, guarda y configuración local
- [ ] 2.2 Pantalla W1 con sus mensajes, rutas y bloque inferior del menú
- [ ] 2.3 `[V]` Lint, compilación y pruebas

## 3. Revisión manual

- [ ] 3.1 `[M]` Con Supabase y API locales: operador, cuenta sin acceso, recargar, pestaña nueva y «Salir»; comparar con W1. Detener lo encendido

## 4. Cierre

- [ ] 4.1 4.3 de `security.md`
- [ ] 4.2 Pedir en el PR la revisión del Product Owner (autenticación)
- [ ] 4.3 Marcar la historia como Hecha en EP-11
- [ ] 4.4 `openspec validate hu-11-03-operator-sign-in --strict`; archivar como último commit del PR
