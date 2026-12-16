## Purpose

La base del panel web del operador: proyecto Angular que compila y se comprueba en CI, menú lateral propio y llamadas a la API en el mismo origen.

## ADDED Requirements

### Requirement: The web app builds from the Sakai template
`apps/web` SHALL partir de Sakai conservando su aviso de licencia MIT, con Angular 21, PrimeNG 21 y TypeScript 5.9 y sin las páginas de demostración; SHALL compilar y pasar lint y pruebas.

#### Scenario: [V] Compila, pasa lint y pruebas
- **WHEN** en un clon limpio se instala con pnpm y se ejecutan lint, compilación y pruebas de `apps/web`
- **THEN** los tres terminan sin errores, no queda ninguna página de demostración y el aviso de Sakai está en `apps/web`

### Requirement: The panel has its own side menu
El panel SHALL tener el menú lateral del boceto W6 (claro): cerrado muestra los iconos, con su nombre al pasar el cursor; el botón de menú lo abre con los textos.

#### Scenario: [M] Abrir y cerrar el menú
- **WHEN** el menú está cerrado, se pasa el cursor sobre un icono y después se toca el botón de menú
- **THEN** se ve el nombre de la opción y el menú se abre con los textos

### Requirement: The web calls the API on the same origin
En local, la web SHALL llamar a la API bajo `/api` en su mismo origen, con el proxy del servidor de desarrollo; la API SHALL NOT abrir CORS.

#### Scenario: [M] Llamada por el proxy
- **WHEN** con la API y el servidor de desarrollo encendidos el navegador pide una ruta bajo `/api`
- **THEN** la respuesta llega de la API desde el origen de la web, sin cabeceras CORS
