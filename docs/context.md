# 1. Contexto y alcance

**Producto:** plataforma SaaS multi-tenant para academias deportivas (inicialmente de fútbol) enfocada en **inscripciones, mensualidades, pagos y facturación electrónica**.

**Estrategia de validación:** servicio primero (cobros a mano y ayuda con facturación) y software cuando el proceso se repita. Unas 5 horas por semana.

**Usuarios:**

| Usuario | Descripción |
|---|---|
| Owner de academia | Dueño de la academia (tenant). Configura, cobra y decide |
| Admin | Gestiona todo dentro de la academia |
| Staff | Entrenador o recepción: registra jugadores y pagos |
| Viewer | Solo lectura |
| Acudiente | Paga y recibe recordatorios (sin acceso a la app en el MVP) |
| Administrador de plataforma | Tú: crea academias, planes y suscripciones |

**Fuera del alcance por ahora:** asistencia y sesiones de entrenamiento (los horarios ya quedan definidos con plantillas; las sesiones y sus excepciones llegan con la asistencia), sucursales dentro de una academia (`branches`, ver ADR 0021), reporte de progreso, pasarela de pagos real, API oficial de WhatsApp, portal o app para acudientes, autorregistro de academias (HU-01.08; en el piloto las crea el operador), web de administración para las academias (llega después del piloto; mientras tanto la administración la hace el operador).

**Interfaces (ver [3.5](architecture.md#35-reparto-de-funcionalidades-móvil-y-web)):** app **móvil** (React Native con Expo) para la operación diaria en la cancha, en el MVP; **web** (Angular) para la administración, después del piloto. Durante el piloto, el operador de la plataforma administra con Scalar.
