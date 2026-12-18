# 9. Pendientes y preguntas abiertas

| Tema | Pregunta | Cuándo decidir |
|---|---|---|
| Plan de la VPS | Plan (KVM 1 o 2), plazo de pago y región (la misma de Supabase) | Al llegar a HU-00.08 |
| Worker y RLS | ¿Rol de sistema que salta RLS, o políticas con contexto de sistema (`app.is_system`)? | Al implementar HU-04.05 |
| Sesiones y excepciones | Sesiones de entrenamiento por día y excepciones (lluvia, cambio de cancha puntual) a partir de las plantillas | Cuando se aborde asistencia |
| Sucursales (`branches`) | Solo si un cliente necesita vista consolidada o comparte acudientes entre sedes (ADR 0021) | Cuando aparezca el caso |
| Sesión entre subdominios | ¿Una sesión por academia o cookie compartida en `.tuapp.com`? | EP-08 |
| Región de Supabase | **Resuelto:** us-east-1 (Estados Unidos, lista de la SIC); el proyecto en la nube se crea con esa región | HU-00.02 |
| Wireframes del móvil | Validar los bocetos (ADR 0031) con la academia piloto (¿desde dónde registran pagos hoy?, ¿se entiende el pago parcial?) | Antes de EP-10 |
| Cuentas de desarrollador | Apple (USD 99/año) y Google (USD 25 una vez) a nombre de quién | Antes de HU-10.06 |
| Acceso del acudiente | Si los acudientes entran a la app: rol (¿`GUARDIAN`?), permisos y qué ven | Después del piloto |
| Nombre comercial | Propuesto: **PlayerTech** (logo en los bocetos). Falta revisar dominio, tiendas y registro de marca en la SIC. No afecta el código (ADR 0024) | Antes de HU-10.06 |
| Conteo en Cobros | El inicio cuenta jugadores con pagos vencidos; la lista de Cobros, ¿por jugador o por acudiente (quien paga)? Propuesta: Cobros agrupa por acudiente y el inicio dice "14 jugadores (11 familias)" | Al llegar a EP-05 |
| Marcas de terceros | El diseño toma patrones de iOS, pero no usa marcas ajenas. Revisar las reglas de Meta para el botón "Recordar por WhatsApp" y las de revisión de la App Store | Antes de HU-10.06 |
| Licencia del repositorio | Público: ¿MIT, otra, o todos los derechos reservados? | Antes del primer release |
| Licencia de PrimeNG | Renovar la licencia Community cada año y confirmar elegibilidad (menos de 5 desarrolladores, menos de 10 empleados, menos de USD 1 M de ingresos); si se deja de calificar, pasar a la comercial | Cada año desde la emisión (al empezar la web) |
| Licencia de QuestPDF | **Resuelto para hoy:** Community 2026.9.2 (HU-05.08, [3.1](architecture.md#questpdf-versión-uso-y-licencia)). Confirmar cada año que los ingresos brutos siguen por debajo de USD 1 M. La licencia no nombra el caso de un SaaS con varias academias: se asume que cuentan los ingresos de quien opera la plataforma | Cada año y antes de cada actualización |
| Revisión del recibo | El recibo de caja (HU-05.08) no tiene valor fiscal y dice «Este documento no es factura de venta.». Falta que lo revise un contador | Antes del piloto con datos reales |
| Centavos en los pagos | La API acepta valores con 2 decimales, pero el valor en letras del recibo se escribe sin centavos. ¿Se rechazan los centavos al registrar el pago? | Antes del piloto con datos reales |
| Migración a Angular 23 | Angular 23 se espera hacia junio de 2027; Angular 22 tiene LTS hasta junio de 2028 | Planificar en 2027 |
| Proveedor de facturación | Factus, Alegra o Dataico: sandbox, modelo aliado y precio | Antes de HU-06.02 |
| Cambio de slug | El slug se genera a partir del nombre (HU-01.01). Cuando el subdominio sea visible, ¿el owner puede cambiarlo? ¿Se redirige el anterior o se bloquea? | EP-08 |
| Validación legal | Revisión con un especialista en protección de datos | Antes del piloto con datos reales |
| Contacto directo con un menor | La ficha del jugador permite llamar, escribir por WhatsApp o enviar correo al celular y al correo del jugador, que puede ser menor (HU-02.19). ¿Se deja así, se avisa o solo se ofrece contactar a sus acudientes? | Antes del piloto con datos reales |
| Representante legal | Un acudiente vinculado puede no ser el representante legal del menor (HU-02.02). ¿Limitar por parentesco o pedir un soporte? | Antes del piloto con datos reales |
| Texto oficial de la autorización | Dónde guarda cada academia el texto y su versión vigente. Hoy se guarda la versión que envía la app, sin comprobarla (HU-02.02); desde la ficha la app envía el valor fijo «1.0» de `DATA_POLICY_VERSION` en `packages/domain` (HU-02.21, decisión del 2026-12-06). `tenant_legal_profiles.data_policy_version` existe pero ninguna ruta lo expone: al resolver este punto, la app debe enviar la versión de la academia | Antes del piloto con datos reales |
| Efecto de revocar una autorización | Hoy solo queda la fecha (HU-02.02). ¿Qué datos se ocultan o anonimizan, y en qué plazo? | Antes del piloto con datos reales |
| Menor que cumple 18 años | La autorización que dio su acudiente sigue vigente (HU-02.02). ¿Debe autorizar de nuevo por sí mismo? | Antes del piloto con datos reales |
| Contrato de transmisión | Texto del contrato academia–plataforma | Antes del piloto |
| Dueño sin acceso | Si el único owner pierde el acceso (cambió de correo o dejó el club), nadie de la academia puede invitar al operador para dar soporte (ADR 0031). ¿Operación de plataforma "asignar un owner nuevo"? ¿Qué respaldo se pide (carta, documento)? | Antes del piloto |
| Registro del contrato firmado | El operador lo escribe a mano en la base y ese cambio no queda en `audit_logs` (HU-01.07). ¿Hacer una operación de plataforma? | Antes de crear la primera academia real |
| Lista de municipios | HU-01.07 solo revisa que el código DANE tenga 5 dígitos. ¿Validar contra la lista oficial? | HU-06.01 |
| Estado de cuenta | **Resuelto:** no es una vista, es una consulta sobre `v_charge_balances` y `payments` | HU-05.03 |
| Distribución automática de pagos | **Resuelto:** el celular propone el reparto de la deuda más vieja a la más nueva y la API solo valida los abonos | HU-05.01 |
| Política de privacidad de la plataforma | Owner y staff crean su cuenta desde la invitación (HU-01.12) y hoy no queda constancia de que aceptaron la política de privacidad de la plataforma. ¿Basta un aviso en el registro o hay que registrar la aceptación (`agreement_acceptances` + `POST /api/v1/me/agreements`)? | Con la validación legal, antes del piloto con datos reales |
| SMTP de Supabase Auth | Pendiente: el proyecto en la nube (us-east-1) todavía no existe. Al crearlo, configurar un SMTP propio y revisar el límite de correos por hora de Auth (*Rate Limits*). En local, Mailpit captura los correos | Al crear el proyecto en la nube, antes de HU-00.08 |
| Proveedor de correo | Resend es el candidato. Confirmar precio, dominio verificado y envío por SMTP o por su API | Antes de HU-00.08 |
| Límite de correos de invitación | Un owner o admin puede enviar muchos. En el piloto no hay límite (HU-01.03) | Antes de abrir el autorregistro (HU-01.08) |
| Correo del owner mal escrito | No se puede corregir desde la API; mientras tanto se corrige a mano en la base y no se envía la invitación (HU-01.09) | Antes de crear la primera academia real |
| Confirmación de correo en la nube | El proyecto en la nube debe exigir confirmar el correo. En local se confirma solo, y así la regla `EMAIL_NOT_CONFIRMED` (HU-01.04) no protege | Al crear el proyecto en la nube, antes de HU-00.08 |
| Registro cerrado y clave secreta en la nube | El proyecto en la nube debe tener el registro público cerrado y la contraseña mínima en 8 (como `supabase/config.toml`), y la clave secreta solo como variable de entorno del servidor (ADR 0033, HU-01.12) | Al crear el proyecto en la nube, antes de HU-00.08 |
| Token de invitación en el proxy | El token va en la URL de aceptar (HU-01.04), de la vista previa y de la página `/invite/{token}` (HU-01.13): el proxy no debe guardar esas rutas en sus registros | En HU-00.08 |
| Enlaces de instalación | Enlaces de App Store y Google Play (o de la distribución del piloto) para «Listo» de la página de invitación; mientras estén vacíos dice «Pide al dueño de tu academia el enlace para instalar PlayerTech» | En HU-10.06 |
| Página de invitación en la nube | CORS de Supabase Auth desde el dominio de la API (en local se verificó `*`) y HTTPS del proxy | Al publicar la API (HU-00.08) |
| Segundo factor del operador | El operador entra solo con correo y contraseña. Agregar TOTP y exigirlo en la API para las rutas `/platform` (ADR 0036), y limitar los intentos de entrada | Antes de crear la primera academia real |
| CAPTCHA en el registro | Turnstile o hCaptcha en Supabase Auth (en React Native requiere WebView) | Antes de abrir el autorregistro (HU-01.08) |
| Versiones locales y nube | Al crear el proyecto en la nube: comparar Postgres y Auth con las imágenes locales (CLI fijada, `major_version`, imagen de las pruebas) y decidir si se versionan los archivos de versión que deja `supabase link` | Al crear el proyecto en la nube |
| Celulares de acudientes y VIEWER | VIEWER ve los celulares de los acudientes en `GET /players/{id}`; revisar con los permisos de VIEWER (HU-02.24). No se modifica ese permiso en esta historia | Antes del piloto con datos reales |
