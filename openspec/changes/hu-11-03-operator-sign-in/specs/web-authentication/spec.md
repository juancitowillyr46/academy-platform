## Purpose

Entrada, sesión y salida del operador en el panel web, y rechazo de las cuentas que no son de operador.

## ADDED Requirements

### Requirement: The operator signs in with email and password
Con correo y contraseña de operador, la web SHALL entrar a «Academias»; si no coinciden SHALL mostrar «El correo o la contraseña no coinciden.».

#### Scenario: [Unit] Entrada correcta e incorrecta
- **WHEN** se envían credenciales de operador, y después unas que no coinciden
- **THEN** la primera navega a «Academias» y la segunda muestra el mensaje sin salir de la pantalla

### Requirement: Accounts that are not operators are rejected
Una cuenta que no es de operador SHALL quedar sin sesión y ver «Esta cuenta no tiene acceso al panel.».

#### Scenario: [Unit] Cuenta de academia
- **WHEN** entra una cuenta válida a la que la API responde 403 `INSUFFICIENT_ROLE`
- **THEN** se cierra la sesión y se muestra el mensaje

### Requirement: Panel routes need a session
Sin sesión, cualquier ruta del panel SHALL llevar a la pantalla de entrada.

#### Scenario: [Unit] Ruta protegida
- **WHEN** alguien sin sesión abre una ruta del panel
- **THEN** llega a la pantalla de entrada

### Requirement: The session lasts while the tab is open
La sesión SHALL guardarse en `sessionStorage`, durar mientras la pestaña esté abierta y cerrarse con «Salir».

#### Scenario: [M] Cerrar y salir
- **WHEN** se recarga la pestaña, se cierra y se abre otra, y se toca «Salir»
- **THEN** recargar la conserva, la pestaña nueva pide entrar y «Salir» vuelve a la entrada

### Requirement: The sign-in screen follows W1
La pantalla de entrada SHALL ser la del boceto W1, sin registro ni recuperación de contraseña.

#### Scenario: [M] Pantalla de entrada
- **WHEN** se abre el panel sin sesión
- **THEN** se ve como W1
