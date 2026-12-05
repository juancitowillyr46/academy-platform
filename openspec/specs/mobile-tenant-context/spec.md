# mobile-tenant-context Specification

## Purpose

Academia activa en la app móvil: elegirla según las membresías del usuario, recordarla por usuario, usarla en cada llamada a la API y aplicar su color.

## Requirements

### Requirement: The user enters the right academy for their memberships
Tras iniciar sesión, la app SHALL entrar directo con una membresía, SHALL mostrar el selector con varias y SHALL mostrar «sin academia» sin membresías activas.

#### Scenario: [M] Una, varias o ninguna academia
- **WHEN** en el iPhone inician sesión `ana.owner` (una academia), `gloria.two` (dos) y `felipe.noacademy` (ninguna)
- **THEN** Ana entra directo al inicio de Los Pumas, Gloria ve «¿A qué academia entras?» con sus dos academias y su rol, y Felipe ve «Aún no tienes una academia» con su correo y «Salir»

### Requirement: Routes in (app) require an active academy
Con sesión y sin academia activa, las rutas del grupo `(app)` SHALL redirigir a `select-tenant`.

#### Scenario: [Unit] Redirección sin academia
- **WHEN** con sesión y sin academia activa se abre una ruta de `(app)`
- **THEN** se muestra `select-tenant`

### Requirement: The active academy is remembered per user and applies its color
La academia activa SHALL recordarse en SecureStore junto con el usuario, SHALL poder cambiarse con «Cambiar de academia» y SHALL aplicar su color primario si es uno de los colores probados de 6.5; con `null` u otro color, el azul por defecto. Cerrar sesión SHALL borrarla.

#### Scenario: [M] Recordar, cambiar y ver el color
- **WHEN** Gloria elige Los Pumas, cierra y vuelve a abrir la app, toca «Cambiar de academia», elige Tigres FC y después sale y entra Ana
- **THEN** al reabrir entra directo a Los Pumas en verde; tras cambiar, ve Tigres FC en morado (también en modo oscuro, con su versión clara); Ana nunca ve la academia de Gloria
