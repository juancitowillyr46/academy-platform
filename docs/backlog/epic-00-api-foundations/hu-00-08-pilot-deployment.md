# HU-00.08 Despliegue del piloto
MVP · M · Depende de: EP-06 — *por refinar*

Épica: [EP-00](README.md) · Estado: ver la tabla de la épica

**Descripción:** publicar la API en una VPS de Hostinger con Dokploy, siempre encendida (Hangfire corre los jobs) y en la región de Supabase, con HTTPS y variables de entorno, para que la app móvil la use en el piloto. La VPS se contrata al llegar a esta historia.

**Notas técnicas (iniciales):**
- Después de aplicar las migraciones (con un usuario distinto de `app_api`) se ejecuta `database/roles/app_api.sql`: contiene los permisos de `app_api`, incluido `execute` sobre `resolve_tenant_access` (HU-00.04). Sin ese paso, todas las rutas de academia responden 500 por permiso denegado.
- La API se conecta a Supabase con conexión directa o con el pooler en *session mode* (puerto 5432), nunca en *transaction mode* (6543), y sin `No Reset On Close` (HU-00.05, ver `docs/security.md` 4.2).
- Después del despliegue se repite en la nube la consulta de permisos de HU-00.10: `anon` y `authenticated` no tienen ningún permiso sobre las tablas de `public`, y `app_api` no puede modificar, borrar ni vaciar `audit_logs`. Las tablas que creara `supabase_admin` en `public` nacerían con permisos para esos roles.
