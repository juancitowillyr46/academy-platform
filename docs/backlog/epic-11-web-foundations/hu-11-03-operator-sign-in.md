# HU-11.03 Entrar como operador
MVP · M · Depende de: HU-11.04, HU-01.14

Épica: [EP-11](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-11-03-operator-sign-in

**Descripción:** como operador, quiero entrar al panel con mi correo y contraseña, para administrar las academias.

**Criterios de aceptación**
1. `[Unit]` Dado un correo y una contraseña de operador, entonces entra a «Academias»; si no coinciden, muestra «El correo o la contraseña no coinciden.».
2. `[Unit]` Dada una cuenta que no es de operador, entonces se cierra la sesión y muestra «Esta cuenta no tiene acceso al panel.».
3. `[Unit]` Dado alguien sin sesión, cuando abre una ruta del panel, entonces llega a la pantalla de entrada.
4. `[M]` La sesión dura mientras la pestaña esté abierta (`sessionStorage`) y «Salir» la cierra.
5. `[M]` La pantalla es la del boceto W1.

**Contrato:** Supabase Auth (correo y contraseña). La API confirma que es operador al listar (HU-01.14): 403 `INSUFFICIENT_ROLE` si no lo es.

**Notas técnicas:** `@supabase/supabase-js` en `shared/auth/`, solo con la URL y la clave publicable. Sin registro ni «olvidé mi contraseña». El segundo factor queda pendiente antes de usar datos reales ([pendientes](../../open-questions.md)).
**Impacto en arquitectura:** —
**Impacto en documentación:** [4.3](../../security.md#43-usuarios-tenants-y-membresías) (sesión del operador en la web).
