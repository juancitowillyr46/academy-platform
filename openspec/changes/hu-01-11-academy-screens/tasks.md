# Tasks

## 1. Pruebas primero

- [ ] 1.1 `[Unit]` Jest: `searchMunicipalities` con «pereira», «BOGOTA», «risaralda» y un texto sin resultados; todo código tiene 5 dígitos y es único
- [ ] 1.2 Confirmar que la prueba falla

## 2. Datos

- [ ] 2.1 Descargar la DIVIPOLA del DANE, verificar su fuente, fecha y número de municipios, y escribir `packages/domain/src/municipalities/` con la búsqueda y `roleLabel`; la prueba pasa

## 3. Móvil

- [ ] 3.1 Mover `ActionsSheet`, `FormScreen` y `ChoiceField` a `shared/ui`; las pantallas de jugadores siguen igual
- [ ] 3.2 Pestaña Academia (18) con «Tu academia» y «Tu cuenta»; quitar «Cambiar de academia» y «Salir» de Inicio
- [ ] 3.3 Datos legales (20)
- [ ] 3.4 Miembros (21) y su hoja de acciones (21b)
- [ ] 3.5 Invitar (22)
- [ ] 3.6 `pnpm` lint, typecheck y Jest del móvil pasan

## 4. Revisión manual en el celular `[M]`

- [ ] 4.1 Con Supabase local, la API en la LAN y Expo Go: criterios 1 a 6 con owner, admin, staff y viewer, en claro y oscuro (al final del flujo). Detener Supabase, la API y Metro al terminar

## 5. Cierre

- [ ] 5.1 Aplicar los impactos en `docs/`: 3.5 de `architecture.md` y 5.4 de `data-model.md` (`city_code`)
- [ ] 5.2 Marcar la historia como Hecha en la tabla de EP-01
- [ ] 5.3 `openspec validate --strict`
