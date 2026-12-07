# Tasks

## 1. Pruebas primero

- [x] 1.1 `[Unit]` Jest: `searchMunicipalities` con «pereira», «BOGOTA», «risaralda» y un texto sin resultados; todo código tiene 5 dígitos y es único
- [x] 1.2 Confirmar que la prueba falla

## 2. Datos

- [x] 2.1 Descargar la DIVIPOLA del DANE, verificar su fuente, fecha y número de municipios, y escribir `packages/domain/src/municipalities/` con la búsqueda y `roleLabel`; la prueba pasa. Fuente: datos.gov.co `gdxc-w37w` (DANE), publicada el 2025-01-24, 1.122 códigos (1.103 municipios, 18 áreas no municipalizadas y 1 isla)

## 3. Móvil

- [x] 3.1 Mover `ActionsSheet`, `FormScreen` y `ChoiceField` a `shared/ui`; las pantallas de jugadores siguen igual
- [x] 3.2 Pestaña Academia (18) con «Tu academia» y «Tu cuenta»; quitar «Cambiar de academia» y «Salir» de Inicio
- [x] 3.3 Datos legales (20)
- [x] 3.4 Miembros (21) y su hoja de acciones (21b)
- [x] 3.5 Invitar (22)
- [x] 3.6 `pnpm` lint, typecheck y Jest del móvil pasan

## 3b. Ajustes aprobados tras la prueba en el celular (2026-12-06)

- [x] 3b.1 Pestaña Academia: rol sin «Tu rol:» y listas blancas con líneas divisorias (`menu-card`)
- [x] 3b.2 Avisos «Datos legales guardados», «Se deshabilitó a <nombre>» y «Se reactivó a <nombre>»
- [x] 3b.3 Nota informativa con ícono en `shared/ui`, usada en Miembros e Invitar
- [x] 3b.4 Azul `#1D4ED8` para toda academia: la app no usa `primaryColor` y la página de invitación no agrega la clase de marca
- [x] 3b.5 Página de invitación: celular con bandera y «+57» fijo; envía `+57` + dígitos
- [x] 3b.6 6.5 de `conventions.md`: voz de tú, aviso de confirmación, nota informativa, listas blancas y un solo color hasta HU-08.01
- [x] 3b.8 El owner se llama «Administrador(a) principal» en la app, la página de invitación y 6.5; ningún texto dice «dueño»; la página usa las etiquetas de rol de la app
- [x] 3b.7 Lint, typecheck y Jest del móvil, y las pruebas de la página de invitación (arquitectura e integración) pasan

## 4. Revisión manual en el celular `[M]`

- [x] 4.1 Con Supabase local, la API en la LAN y Expo Go: criterios 1 a 6, 8 y 9 con owner, admin, staff y viewer, en claro y oscuro (al final del flujo). Detener Supabase, la API y Metro al terminar

## 5. Cierre

- [x] 5.1 Aplicar los impactos en `docs/`: 3.5 de `architecture.md` y 5.4 de `data-model.md` (`city_code`)
- [x] 5.2 Marcar la historia como Hecha en la tabla de EP-01
- [x] 5.3 `openspec validate --strict`
