Quién: **Codex**. Commits y push solo con permiso del Product Owner.

## 1. Sakai compilando (antes de todo lo demás)

- [x] 1.1 Sakai `96d7149` con su submódulo, copiado en `apps/web` sin su historial (sin versionar)
- [x] 1.2 `npm ci`, `npm run build` y `npm start` sin errores, con Angular 21 y PrimeNG 21

## 2. `apps/web`

- [ ] 2.1 Recortar `apps/web` a lo que sirve (diseño, paso 2) antes del primer commit y agregarla a `pnpm-workspace.yaml`
- [ ] 2.2 Instalar con pnpm y comprobar que la web compila y que el móvil no cambia (diseño, `lightningcss`)
- [ ] 2.3 Vitest y ESLint desde cero (`angular-eslint` 21) con límites de importación
- [ ] 2.4 Preset, fuente, proxy `/api`
- [ ] 2.5 Shell y menú lateral según W6 · A

## 3. CI y comprobaciones

- [ ] 3.1 `.github/workflows/web.yml`
- [ ] 3.2 `[V]` Clon limpio: instalar, lint, compilar y probar; no se versionan `sakai-assets` ni las demos
- [ ] 3.3 `[M]` Menú abierto, cerrado y nombre al pasar el cursor; una llamada bajo `/api` llega a la API

## 4. Cierre

- [ ] 4.1 `docs/`: 6.4 (plantilla, menú, sin `sakai-assets`), 6.3 (pruebas de la web activas y, si el Product Owner lo aprueba, el tope de EP-11: hoy dice 7 y los criterios `[Unit]` de sus historias son 14), `test-inventory.md` si hay alguna prueba
- [ ] 4.2 `apps/web/CLAUDE.md` (estructura, comandos, reglas, commit base de Sakai y cómo compararlo)
- [ ] 4.2.1 `apps/web/README.md` en español, en lugar del de Sakai: de qué plantilla y commit parte (`96d7149`, MIT), los comandos para ver qué cambió después (diseño, «Relación con Sakai») y que no se sube a Angular ni PrimeNG 22 (ADR 0037), `CLAUDE.md` y `README.md`
- [ ] 4.3 Marcar la historia como Hecha en la tabla de EP-11
- [ ] 4.4 `openspec validate hu-11-01-web-project --strict`; archivar como último commit del PR
