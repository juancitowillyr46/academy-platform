# HU-11.01 Proyecto Angular 22 con PrimeNG 22 y Tailwind CSS v4
MVP · M · Depende de: —

Épica: [EP-11](README.md) · Estado: ver la tabla de la épica

**Descripción:** dejar `apps/web` listo para construir el panel del operador, partiendo de la plantilla Sakai.

**Criterios de aceptación**
1. `[V]` `apps/web` parte de Sakai ([primefaces/sakai-ng](https://github.com/primefaces/sakai-ng), licencia MIT, conservando su aviso), actualizado de Angular 21 y TypeScript 5.9 a Angular 22, PrimeNG 22 y TypeScript 6.0, sin las páginas de demostración; compila, pasa lint y pruebas, y `web.yml` lo comprueba en CI.
2. `[M]` El panel tiene el menú lateral propio de los bocetos (W6, claro): cerrado muestra los iconos con su nombre al pasar el cursor, y el botón de menú lo abre con los textos.
3. `[M]` En local, la web llama a la API en el mismo origen, bajo `/api`, con el proxy del servidor de desarrollo; la API no abre CORS.
4. `[V]` La llave de PrimeNG se lee de `PRIMEUI_LICENSE_KEY` al compilar; no está en el repositorio y, si falta, la compilación no falla.

**Contrato:** sin rutas.

**Notas técnicas:** estructura `features/` + `shared/` de [6.4](../../conventions.md#64-convenciones-del-frontend-angular), dentro del workspace de pnpm. El paso de Sakai de Angular 21 a 22 no se ha probado. Sin marca blanca: el panel usa los colores de PlayerTech.
**Impacto en arquitectura:** aplicación nueva `apps/web` (ADR 0036).
**Impacto en documentación:** [6.4](../../conventions.md#64-convenciones-del-frontend-angular) (plantilla y menú), [6.3](../../testing.md) (pruebas de la web activas), `apps/web/CLAUDE.md` (nuevo), `CLAUDE.md`, `README.md`.
