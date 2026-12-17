# EP-08 — Marca blanca

**Estado:** Pendiente · **Prioridad:** Post-MVP · *por refinar*

**Descripción**
Que cada academia vea la plataforma con su identidad.
- **Incluye:** configurar marca, marca por subdominio. **Futuro:** dominio propio, correos de Auth con la marca.
- **Color (por refinar en HU-08.01):** la academia elige entre los colores probados de [6.5](../conventions.md#65-convenciones-del-móvil-expo--react-native), no un color libre, para que el texto se lea y no se confunda con el rojo de "vencido" ni con el ámbar de los avisos.
- **Logo en el recibo (HU-08.01):** cuando la academia tiene logo, el recibo de caja en PDF (HU-05.08, boceto 15g) lo muestra arriba a la izquierda (decisión del 2026-12-16).

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| HU-08.01 | Configurar marca (logo, colores, nombre visible, WhatsApp, pie de recibos) | Post-MVP | M | EP-01 | Pendiente |
| HU-08.02 | Marca por subdominio (`GET /api/v1/public/branding?host=`, solo datos públicos) | Post-MVP | S | HU-08.01 | Pendiente |
| HU-08.03 | Dominio propio | Futuro | — | HU-08.02 | Pendiente |
| HU-08.04 | Correos de Auth con la marca de la academia (*Send Email Hook*) | Futuro | — | HU-08.01 | Pendiente |
