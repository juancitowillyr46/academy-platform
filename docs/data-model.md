# 5. Modelo de datos

## 5.1 Diagrama del modelo

Versión completa con todos los campos: `docs/diagrams/modelo_datos.png` y `modelo_datos.svg` (33 tablas, 47 relaciones). La tabla Post-MVP `agreement_acceptances` (HU-01.08) todavía no está dibujada.

![Modelo de datos](diagrams/modelo_datos.png)

Versión resumida (claves y relaciones), que GitHub dibuja directamente desde este archivo:

```mermaid
erDiagram
  AUTH_USERS ||--o| PROFILES : "tiene"
  AUTH_USERS ||--o{ TENANT_MEMBERS : "pertenece"
  AUTH_USERS ||--o| PLATFORM_ADMINS : "administra"
  AUTH_USERS ||--o{ PEOPLE : "enlaza"
  TENANTS ||--o{ TENANT_MEMBERS : "tiene"
  TENANTS ||--o{ TENANT_INVITATIONS : "emite"
  TENANTS ||--o{ AUDIT_LOGS : "registra"
  TENANTS ||--o| TENANT_BRANDING : "marca"
  TENANTS ||--o| TENANT_LEGAL_PROFILES : "datos legales"
  TENANTS ||--o{ TENANT_SUBSCRIPTIONS : "suscribe"
  PLATFORM_PLANS ||--o{ TENANT_SUBSCRIPTIONS : "plan"
  TENANT_SUBSCRIPTIONS ||--o{ PLATFORM_PAYMENTS : "pagos"
  PEOPLE ||--o| GUARDIANS : "rol acudiente"
  PEOPLE ||--o| PLAYERS : "rol jugador"
  PEOPLE ||--o| PERSON_HEALTH : "salud"
  PEOPLE ||--o{ DATA_CONSENTS : "autoriza / es titular"
  DATA_CONSENTS ||--o{ PERSON_HEALTH : "respalda"
  PEOPLE ||--o{ TENANT_MEMBERS : "ficha del miembro"
  PLAYERS ||--o{ PLAYER_POSITIONS : "posiciones"
  GUARDIANS ||--o{ GUARDIAN_LINKS : "vincula"
  PLAYERS ||--o{ GUARDIAN_LINKS : "vinculado"
  TENANT_MEMBERS ||--o{ GROUPS : "entrena"
  SCHEDULE_TEMPLATES ||--o{ GROUPS : "horario"
  SCHEDULE_TEMPLATES ||--o{ SCHEDULE_TEMPLATE_SLOTS : "franjas"
  VENUES ||--o{ SCHEDULE_TEMPLATE_SLOTS : "lugar"
  GROUPS ||--o{ GROUP_ASSIGNMENTS : "integra"
  PLAYERS ||--o{ GROUP_ASSIGNMENTS : "asignado"
  ENROLLMENT_PACKAGES ||--o{ PACKAGE_ITEMS : "incluye"
  BILLING_CONCEPTS ||--o{ PACKAGE_ITEMS : "concepto"
  PLAYERS ||--o{ ENROLLMENTS : "inscrito"
  ENROLLMENT_PACKAGES ||--o{ ENROLLMENTS : "origen"
  ENROLLMENTS ||--o{ ENROLLMENT_ITEMS : "recurrentes"
  BILLING_CONCEPTS ||--o{ ENROLLMENT_ITEMS : "concepto"
  ENROLLMENT_ITEMS ||--o{ CHARGES : "genera"
  BILLING_CONCEPTS ||--o{ CHARGES : "concepto"
  PLAYERS ||--o{ CHARGES : "de"
  GUARDIANS ||--o{ CHARGES : "responsable"
  GUARDIANS ||--o{ PAYMENTS : "paga"
  TENANT_MEMBERS ||--o{ PAYMENTS : "registra"
  PAYMENTS ||--o{ PAYMENT_ALLOCATIONS : "se reparte"
  CHARGES ||--o{ PAYMENT_ALLOCATIONS : "se cubre"
  PAYMENTS ||--o| INVOICES : "se factura"
```

Todas las tablas de Personas, Grupos y Cobros tienen además `tenant_id` → `tenants` (no dibujado).

## 5.2 Convenciones de tablas

- `id uuid` (v7 generado en la API); `tenant_id` obligatorio en tablas del tenant; `created_at` y `updated_at` en todas.
- FK compuestas `(tenant_id, …)` hacia las tablas padre (índice único `(tenant_id, id)` en cada padre).
- Dinero `numeric(12,2)`. Listas cerradas: `text` + `check`, MAYÚSCULAS.
- **Auditoría:** `created_by` y `updated_by` (→ `auth.users`) en todas las tablas, junto a `created_at` y `updated_at`; las llena el interceptor de auditoría (`AuditSaveChangesInterceptor`, distinto del de tenant y registrado antes) desde `ICurrentUser` (vacías cuando actúa el worker). El mismo interceptor escribe en `audit_logs` (con `actor_type = SYSTEM` si no hay usuario) cada alta, cambio y borrado de las tablas del tenant, con los campos modificados, y los cambios de la propia academia (`tenants`, con `tenant_id` = su `id`, HU-01.10). Excepción: `audit_logs` es inmutable: no lleva `created_by`/`updated_by`; el actor es `user_id`. Únicas excepciones al interceptor: las funciones `create_tenant` (filas CREATE del alta de una academia), `renew_owner_invitation` (fila UPDATE al enviar la invitación OWNER) y `accept_invitation` (fila CREATE de la membresía y UPDATE de la invitación), con el mismo formato y en la misma transacción, porque su autor todavía no es miembro y RLS rechazaría su fila.
- **Tres conceptos distintos, sin columna `status` genérica:**

| Concepto | Pregunta | Columna | Ejemplo |
|---|---|---|---|
| Estado de negocio | ¿En qué etapa de su ciclo está? | `status` propio, con sus valores | Cobro `PARTIAL`, jugador `GRADUATED` |
| Activo / inactivo | ¿Se puede usar para cosas nuevas? Sigue visible en lo histórico | `is_active` | Concepto "Uniforme 2026" inactivo |
| Borrado | ¿Existe para la operación? Desaparece de las listas | `deleted_at`, `deleted_by` | Paquete creado por error |

- **Cómo se elimina cada tipo de dato:**

| Tipo | Cómo | Tablas |
|---|---|---|
| Financiero | Nunca se borra: se anula con estado y motivo (`VOID`, `REVERSED`) | `charges`, `payments`, `payment_allocations`, `invoices`, `enrollments`, `enrollment_items` |
| Legal o historial | Nunca se borra: se revoca o se cierra con fecha | `data_consents`, `agreement_acceptances`, `audit_logs`, `tenant_invitations`, `schedule_template_slots`, `group_assignments` |
| Accesos | Se deshabilita (`DISABLED`) | `tenant_members` |
| Catálogos y configuración | **Borrado lógico** | `billing_concepts`, `enrollment_packages`, `venues`, `schedule_templates`, `groups` |
| Personas | **Borrado lógico** si se registró por error y no tiene cobros; **anonimización** (`anonymized_at`) ante una solicitud legal, porque el borrado lógico no cumple una solicitud de supresión | `people`, `guardians`, `players` |
| Relaciones puras | Borrado físico, registrado en `audit_logs` | `guardian_links`, `package_items`, `player_positions` |

- **Borrado lógico en EF Core 10:** filtro con nombre (`SoftDelete`), separado del filtro del tenant (`Tenant`). Para ver borrados se apaga solo `SoftDelete`; el filtro `Tenant` nunca se apaga fuera de la membresía. Un `Remove()` se convierte en `deleted_at`/`deleted_by` en el interceptor de auditoría. Los índices únicos de estas tablas son parciales (`where deleted_at is null`). `profiles` solo lleva columnas de auditoría, sin filas en `audit_logs`; los cambios de `tenants` sí quedan en `audit_logs` (HU-01.10).
- **Barrera en la base:** `app_api` no tiene permiso `DELETE` en las tablas con borrado lógico ni en las financieras y legales (solo lo tiene en las relaciones puras `guardian_links`, HU-02.09, `player_positions`, HU-02.05, y `package_items`, HU-04.02), `audit_logs` es inmutable (sin `UPDATE`) y en `tenants` solo puede cambiar `name`, `updated_at` y `updated_by` (HU-01.10). `anon` y `authenticated` no tienen ningún privilegio sobre las tablas de `public` (Supabase se los da por defecto y RLS no frena `TRUNCATE`; la migración los revoca).
- Normalizado hasta FNBC, salvo excepciones conscientes: `tenant_id` repetido, montos y responsables históricos en `charges`, `charges.status`, campos jsonb (`settings`, `attributes`, `limits`, `features`).

## 5.3 Tablas por zona

**Núcleo:** `profiles`, `tenants`, `tenant_members`, `tenant_invitations`, `audit_logs`, `tenant_branding`, `tenant_legal_profiles`.

**Plataforma:** `platform_admins`, `platform_plans`, `tenant_subscriptions`, `platform_payments`.

**Personas:** `people`, `guardians`, `players`, `player_positions`, `guardian_links`, `person_health`, `data_consents`.

**Grupos:** `groups`, `group_assignments`, `venues`, `schedule_templates`, `schedule_template_slots`.

**Cobros:** `billing_concepts`, `enrollment_packages`, `package_items`, `enrollments`, `enrollment_items`, `charges`, `payments`, `payment_allocations`, `receipt_counters`, `invoices`.

## 5.4 Diccionario de datos

**Columnas comunes** (no se repiten en cada tabla):

| Campo | Tipo | Reglas | Dónde |
|---|---|---|---|
| id | uuid | PK, generado en la API (`Guid.CreateVersion7()`) | Todas, salvo las 1 a 1 y las de clave compuesta |
| tenant_id | uuid | Obligatorio, FK → tenants; parte de las FK compuestas | Todas las tablas del tenant |
| created_at | timestamptz | Obligatorio, default now() | Todas |
| updated_at | timestamptz | Obligatorio, default now(); se actualiza en cada cambio | Todas las editables |
| created_by | uuid | Nulo = sistema (worker); FK → auth.users (set null) | Todas, salvo `audit_logs` |
| updated_by | uuid | Nulo = sistema; FK → auth.users (set null) | Todas las editables |
| deleted_at | timestamptz | Nulo = vigente | Tablas con borrado lógico ([5.2](#52-convenciones-de-tablas)) |
| deleted_by | uuid | FK → auth.users (set null) | Tablas con borrado lógico ([5.2](#52-convenciones-de-tablas)) |

**Datos de ejemplo usados en todo el diccionario** (uuid abreviados; el prefijo indica la tabla):

| Prefijo | Tabla | Prefijo | Tabla |
|---|---|---|---|
| `1000…` | auth.users | `9000…` | people |
| `2000…` | tenants | `a000…` | data_consents |
| `3000…` | tenant_members | `b000…` / `b100…` | groups / group_assignments |
| — | — | `b200…` / `b300…` / `b400…` | venues / schedule_templates / schedule_template_slots |
| `4000…` | tenant_invitations | `c000…` / `c100…` / `c200…` | payments / payment_allocations / invoices |
| `5000…` | audit_logs | `d000…` / `d100…` | billing_concepts / enrollment_packages |
| `6000…` / `7000…` / `8000…` | platform_plans / tenant_subscriptions / platform_payments | `e000…` / `e100…` / `f000…` | enrollments / enrollment_items / charges |

Escenario: **Academia Los Pumas** (`2000…0001`). Ana Restrepo es la owner; Diego Martínez, entrenador (staff). **María Gómez** (`9000…0001`) es la acudiente principal de **Juan** (`9000…0002`) y **Sofía** (`9000…0003`); **Andrés Pérez** (`9000…0004`), el papá, es acudiente secundario.

### Supabase Auth

**`auth.users`** (de Supabase; no se modifica)

| Campo | Tipo | Descripción | Ejemplo |
|---|---|---|---|
| id | uuid | Id del usuario; claim `sub` del JWT; `auth.uid()` | `1000…0001` |
| email | text | Correo de login (único en el proyecto) | `ana.owner@test.com` |
| encrypted_password | text | Hash bcrypt | `$2a$10$Xk3…` |
| email_confirmed_at | timestamptz | Confirmación del correo | `2026-10-29 09:15-05` |

### Núcleo

**`profiles`** — datos del usuario de la app (1 a 1 con auth.users). Lo crea `accept_invitation` con el nombre y el celular que el invitado escribió al unirse (HU-01.12); un usuario creado de otra forma puede no tenerlo

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| id | uuid | No | PK, FK → auth.users | Mismo id del usuario | `1000…0001` |
| full_name | text | No | — | Nombre completo | `Ana Restrepo` |
| phone | text | Sí | Formato internacional | Celular | `+573001110001` |
| avatar_path | text | Sí | Ruta en Storage | Foto de perfil | `avatars/1000…0001.jpg` |
| last_tenant_id | uuid | Sí | FK → tenants | Última academia usada | `2000…0001` |

**`tenants`** — cada negocio cliente; RLS: la leen sus miembros y solo su OWNER cambia el nombre (HU-01.10); el resto lo cambia la plataforma

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| name | text | No | — | Nombre comercial | `Academia Los Pumas` |
| slug | text | No | Único; `^[a-z0-9]+(-[a-z0-9]+)*$`; no reservado | Subdominio | `los-pumas` |
| business_type | text | No | ACADEMY, GYM, DAYCARE, OTHER | Tipo de negocio | `ACADEMY` |
| status | text | No | ACTIVE, SUSPENDED | Estado | `ACTIVE` |
| suspended_reason | text | Sí | — | Motivo de suspensión | `null` |
| timezone | text | No | Default `America/Bogota` | Zona horaria (IANA) | `America/Bogota` |
| currency | text | No | Default `COP` | Moneda ISO 4217 | `COP` |
| settings | jsonb | No | Default `{}` | Etiquetas y preferencias | `{"labels":{"player":"Alumno","guardian":"Acudiente"}}` |

**`tenant_members`** — membresía usuario–academia (barrera B3)

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| tenant_id | uuid | No | FK → tenants | Academia | `2000…0001` |
| user_id | uuid | No | FK → auth.users; único `(tenant_id, user_id)`; no cambia (trigger) | Usuario | `1000…0003` (Diego) |
| person_id | uuid | Sí | FK compuesta → people | Ficha de la persona en la academia | `9000…0010` |
| role | text | No | OWNER, ADMIN, STAFF, VIEWER | Rol | `STAFF` |
| status | text | No | ACTIVE, DISABLED; siempre queda un OWNER `ACTIVE` (trigger `guard_tenant_member`) | Estado | `ACTIVE` |
| joined_at | timestamptz | No | — | Ingreso | `2026-11-02 16:40-05` |

**`tenant_invitations`**

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| tenant_id | uuid | No | FK → tenants | Academia | `2000…0001` |
| email | text | No | En minúsculas; único por academia entre las pendientes que no son OWNER (único parcial) | Invitado | `nuevo.entrenador@test.com` |
| role | text | No | OWNER, ADMIN, STAFF, VIEWER; OWNER solo lo crea `create_tenant` y solo lo renueva `renew_owner_invitation` | Rol al aceptar | `STAFF` |
| token_hash | text | No | Único; SHA-256 | Hash del token enviado | `9f2c…e81b` |
| invited_by | uuid | Sí | FK → auth.users | Quién invitó | `1000…0001` (Ana) |
| expires_at | timestamptz | No | — | Vencimiento | `2026-12-04 23:59-05` |
| accepted_at | timestamptz | Sí | — | Vacío = pendiente | `null` |
| revoked_at | timestamptz | Sí | — | Cancelada | `null` |

**`audit_logs`** — historial inmutable (sin updated_at); lo escribe el interceptor en cada alta, cambio y borrado (excepciones: alta de academia, envío de la invitación OWNER y aceptación de una invitación, 5.2)

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| tenant_id | uuid | No | FK → tenants | Academia | `2000…0001` |
| user_id | uuid | Sí | FK → auth.users (set null); vacío = sistema | Quién | `1000…0001` (Ana) |
| actor_type | text | No | USER, SYSTEM | Tipo de actor | `USER` |
| action | text | No | CREATE, UPDATE, DELETE, RESTORE, LOGIN, INVITE | Acción | `UPDATE` |
| entity | text | No | Nombre de tabla (minúsculas) | Tabla afectada | `payments` |
| entity_id | uuid | Sí | — | Fila afectada | `c000…0015` |
| changes | jsonb | Sí | — | Antes y después | `{"before":{"payer_guardian_id":"9000…0004"},"after":{"payer_guardian_id":"9000…0001"}}` |
| request_id | text | Sí | — | Correlación con logs | `0HN7…:00000003` |

**`tenant_branding`** — marca blanca (1 a 1 con tenants)

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| tenant_id | uuid | No | PK, FK → tenants | Academia | `2000…0001` |
| display_name | text | Sí | Vacío = se muestra `tenants.name` (HU-01.10) | Nombre visible | `Academia Los Pumas FC` |
| logo_path | text | Sí | Ruta en Storage | Logo | `branding/2000…0001/logo.png` |
| icon_path | text | Sí | Ruta en Storage | Ícono / favicon | `branding/2000…0001/icon.png` |
| primary_color | text | Sí | `#RRGGBB` | Color principal | `#0B5D1E` |
| secondary_color | text | Sí | `#RRGGBB` | Color secundario | `#F2C200` |
| custom_domain | text | Sí | Único | Dominio propio | `app.lospumas.co` |
| custom_domain_verified_at | timestamptz | Sí | — | Verificación del CNAME | `null` |
| email_sender_name | text | Sí | — | Remitente | `Academia Los Pumas` |
| reply_to_email | text | Sí | — | Responder a | `contacto@lospumas.co` |
| whatsapp_number | text | Sí | Formato internacional | WhatsApp de la academia | `+573101234567` |
| receipt_footer | text | Sí | — | Pie de recibos | `Gracias por confiar en nosotros` |

**`tenant_legal_profiles`** — emisor de facturas y responsable de datos (1 a 1 con tenants); RLS: leen OWNER y ADMIN, escribe solo OWNER

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| tenant_id | uuid | No | PK, FK → tenants | Academia | `2000…0001` |
| legal_name | text | No | — | Razón social | `Club Deportivo Los Pumas` |
| tax_id_type | text | No | NIT, CC | Tipo de identificación | `NIT` |
| tax_id | text | No | 5 a 10 dígitos (API) | Número | `901234567` |
| tax_id_dv | text | Sí | NIT: obligatorio y correcto (módulo 11); CC: vacío (API) | Dígito de verificación | `7` |
| tax_regime | text | No | VAT_RESPONSIBLE, NOT_VAT_RESPONSIBLE, SIMPLE_REGIME | Régimen | `NOT_VAT_RESPONSIBLE` |
| address | text | No | — | Dirección | `Cra 10 # 20-30` |
| city_code | text | No | Código DANE que existe (API: lista DIVIPOLA en Tenancy, igual a la de `packages/domain`, de donde lo elige el móvil) | Municipio | `66001` (Pereira) |
| phone | text | Sí | — | Teléfono | `+573101234567` |
| email | text | No | — | Correo de facturación | `facturacion@lospumas.co` |
| data_policy_version | text | Sí | — | Versión de su política de datos | `1.0` |
| dpa_accepted_version | text | Sí | `app_api` no la escribe (trigger `guard_tenant_legal_profile`) | Contrato de transmisión aceptado (MVP: contrato firmado; con HU-01.08 pasa a `agreement_acceptances`) | `2026-11` |
| dpa_accepted_at | timestamptz | Sí | `app_api` no la escribe (mismo trigger) | Aceptación | `2026-11-15 10:00-05` |
| invoicing_provider | text | Sí | ALEGRA, FACTUS, DATAICO | Proveedor | `FACTUS` |
| invoicing_credentials_ref | text | Sí | Referencia a Vault, nunca la llave | Credenciales | `vault:factus_2000_0001` |

### Plataforma

**`platform_admins`** — sin `id`: la clave es `user_id`; RLS: cada usuario solo ve su fila; `app_api` no escribe

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| user_id | uuid | No | PK, FK → auth.users | Administrador de plataforma | `1000…0010` |

**`platform_plans`**

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| code | text | No | Único; FREE, BASIC, PRO (o PILOT) | Código | `BASIC` |
| name | text | No | — | Nombre | `Básico` |
| price_monthly | numeric(12,2) | No | ≥ 0 | Precio | `59900.00` |
| limits | jsonb | No | Default `{}` | Límites | `{"max_players":50,"max_members":3}` |
| features | jsonb | No | Default `{}` | Funciones | `{"invoicing":true,"white_label":true,"custom_domain":false}` |
| is_public | boolean | No | Default true | Visible en precios | `true` |
| is_active | boolean | No | Default true | Contratable | `true` |
| trial_days | int | Sí | > 0; vacío = sin prueba | Días de prueba gratis (EP-09) | `30` |
| is_signup_default | boolean | No | Default false; una sola fila activa en true | Plan que recibe el autorregistro (HU-01.08) | `false` |

**`tenant_subscriptions`**

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| tenant_id | uuid | No | FK → tenants; una vigente por tenant | Academia | `2000…0001` |
| plan_id | uuid | No | FK → platform_plans | Plan | `6000…0002` |
| status | text | No | TRIALING, ACTIVE, PAST_DUE, CANCELED | Estado | `ACTIVE` |
| price_override | numeric(12,2) | Sí | — | Precio especial | `29950.00` |
| trial_ends_at | timestamptz | Sí | — | Fin de prueba | `null` |
| current_period_start | date | No | — | Inicio del periodo | `2026-12-01` |
| current_period_end | date | No | — | Fin del periodo | `2026-12-31` |
| canceled_at | timestamptz | Sí | — | Cancelación | `null` |
| notes | text | Sí | — | Notas | `Piloto 50% primeros 3 meses` |

**`platform_payments`**

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| subscription_id | uuid | No | FK → tenant_subscriptions | Suscripción | `7000…0001` |
| amount | numeric(12,2) | No | > 0 | Monto | `29950.00` |
| period | text | No | `YYYY-MM` | Periodo | `2026-12` |
| method | text | No | CASH, TRANSFER, NEQUI, DAVIPLATA, CARD | Medio | `NEQUI` |
| reference | text | Sí | — | Referencia | `M1234567` |
| paid_at | timestamptz | No | — | Fecha de pago | `2026-12-02 18:30-05` |
| registered_by | uuid | No | FK → auth.users | Quién lo registró | `1000…0010` |

**`agreement_acceptances`** — aceptaciones de documentos de la plataforma (no se borran; una versión nueva es una fila nueva). Post-MVP: la crea HU-01.08

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| user_id | uuid | No | FK → auth.users | Quién acepta | `1000…0001` (Ana) |
| tenant_id | uuid | Sí | FK → tenants; obligatorio en TERMS_OF_SERVICE y DPA, vacío en PRIVACY_POLICY | En nombre de qué academia | `2000…0001` |
| document | text | No | TERMS_OF_SERVICE, DPA, PRIVACY_POLICY | Documento | `DPA` |
| version | text | No | La vigente al aceptar | Versión aceptada | `2026-11` |
| accepted_at | timestamptz | No | — | Fecha | `2027-03-02 19:10-05` |
| channel | text | No | APP, WEB, OPERATOR | Dónde se aceptó | `APP` |

Es tabla de plataforma, no del tenant (no implementa `ITenantEntity`): cada usuario ve sus filas y el administrador de plataforma, todas. Las versiones vigentes viven en la configuración de la API.

### Personas

**`people`** — todas las personas de la academia; RLS: leen los miembros activos, escriben OWNER, ADMIN y STAFF; el historial oculta los datos personales

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| first_name | text | No | — | Nombres | `Juan` |
| last_name | text | No | — | Apellidos | `Pérez Gómez` |
| birth_date | date | Sí | Obligatorio para jugadores (API) | Nacimiento | `2016-05-14` |
| document_type | text | Sí | CC, TI, RC, CE, PA, PPT, PEP, FOREIGN_ID; obligatorio al registrar (API) | Tipo de documento | `TI` |
| document_number | text | Sí | Único `(tenant_id, document_type, document_number)` entre los no borrados; obligatorio al registrar, 3 a 20 letras o números, en mayúsculas (API) | Número | `1088123456` |
| phone | text | Sí | `+` y de 8 a 15 dígitos (API); obligatorio para todo acudiente nuevo, también si es el mismo jugador; único entre acudientes no borrados de la academia (API, HU-02.24), sin índice único; índice normal `(tenant_id, phone)` con filtro `phone is not null and deleted_at is null` para limitar los bloqueos de la transacción serializable al número consultado; los jugadores lo pueden repetir; se cambia pero no se vacía | Celular (en menores, opcional) | `null` |
| email | text | Sí | Se cambia pero no se vacía (API) | Correo (en menores, opcional) | `null` |
| gender | text | Sí | FEMALE, MALE, UNDISCLOSED («Prefiere no decir»); opcional; dato personal: `null` para VIEWER y fuera del historial (HU-02.20) | Género | `FEMALE` |
| user_id | uuid | Sí | FK → auth.users | Cuenta, si tiene | `null` |
| anonymized_at | timestamptz | Sí | — | Anonimización a solicitud | `null` |

**`guardians`** — rol de acudiente (1 a 1 con people); RLS: leen los miembros activos, insertan OWNER, ADMIN y STAFF, y modifican OWNER y ADMIN (para el borrado lógico, HU-02.11). Un borrado siempre borra a la persona completa, nunca un solo rol

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| person_id | uuid | No | PK, FK compuesta → people | Persona | `9000…0001` (María) |
| invoice_name | text | Sí | Vacío = nombre de people | Facturar a otro nombre | `null` |
| invoice_document_type | text | Sí | CC, NIT, CE | Documento de facturación | `null` |
| invoice_document_number | text | Sí | — | Número | `null` |
| invoice_email | text | Sí | Obligatorio para facturar | Correo de facturas | `maria.gomez@mail.com` |
| address | text | Sí | — | Dirección | `Calle 5 # 8-12` |
| city_code | text | Sí | Código DANE | Municipio | `66001` |
| notify_channel | text | No | WHATSAPP, EMAIL | Canal de avisos | `WHATSAPP` |

**`players`** — rol de jugador (1 a 1 con people); RLS: igual que `guardians`; la búsqueda y el orden por nombre usan la función `normalize_search` (minúsculas y sin tildes)

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| person_id | uuid | No | PK, FK compuesta → people | Persona | `9000…0002` (Juan) |
| dominant_foot | text | Sí | RIGHT, LEFT, BOTH | Pie dominante | `LEFT` |
| status | text | No | ACTIVE, INACTIVE, GRADUATED | Estado | `ACTIVE` |
| joined_at | date | No | — | Ingreso como jugador | `2027-01-10` |
| league_card_number | text | Sí | 1 a 20 letras o números, en mayúsculas (API); puede repetirse entre jugadores; se cambia pero no se vacía; `null` para VIEWER y fuera del historial (HU-02.20) | Carné de la liga | `AB123` |
| attributes | jsonb | No | Default `{}` | Extras de la academia | `{"talla_uniforme":"M"}` |

**`player_positions`** — PK `(player_id, position)`; RLS: leen los miembros activos, cambian y borran OWNER y ADMIN (HU-02.05), y crean OWNER, ADMIN y STAFF (STAFF solo al registrar al jugador, HU-02.23: lo limita la API); relación pura con borrado real, que queda en `audit_logs`

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| player_id | uuid | No | PK, FK compuesta → players | Jugador | `9000…0002` |
| position | text | No | PK; GOALKEEPER, DEFENDER, MIDFIELDER, FORWARD | Posición | `MIDFIELDER` |
| is_primary | boolean | No | Una principal por jugador (único parcial) | Principal | `true` |

Juan: `MIDFIELDER` (principal) y `FORWARD` (secundaria).

**`guardian_links`** — PK `(guardian_id, player_id)`; RLS: igual que `guardians`, y borran OWNER y ADMIN; en `audit_logs`, `entity_id` queda vacío y los dos ids van en el detalle

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| guardian_id | uuid | No | PK, FK compuesta → guardians | Acudiente | `9000…0001` (María) |
| player_id | uuid | No | PK, FK compuesta → players | Jugador | `9000…0002` (Juan) |
| relationship | text | No | MOTHER, FATHER, GRANDPARENT, UNCLE_AUNT, SELF, OTHER | Parentesco | `MOTHER` |
| is_primary | boolean | No | Un principal por jugador (único parcial) | Responsable de la cuenta | `true` |
| receives_notifications | boolean | No | Default true; en `true` el acudiente necesita celular (API, `GUARDIAN_PHONE_REQUIRED`) | Recibe avisos | `true` |
| is_emergency_contact | boolean | No | Default false | Contacto de emergencia | `true` |

Juan tiene dos filas: María (`MOTHER`, principal) y Andrés (`FATHER`, secundario).

**`person_health`** — datos sensibles (1 a 1 con people; RLS solo OWNER y ADMIN)

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| person_id | uuid | No | PK, FK compuesta → people | Persona | `9000…0002` |
| health_insurer | text | Sí | — | EPS | `Sura EPS` |
| allergies | text | Sí | — | Alergias | `Penicilina` |
| medical_conditions | text | Sí | — | Condiciones | `Asma leve` |
| emergency_notes | text | Sí | — | Indicaciones | `Usa inhalador; está en su maleta` |
| consent_id | uuid | No | FK → data_consents (propósito HEALTH) | Autorización que respalda | `a000…0002` |

**`data_consents`** — autorizaciones (no se borran; se revocan). RLS: leen y registran OWNER, ADMIN y STAFF; revocan OWNER y ADMIN. El trigger `guard_data_consent` solo deja agregar `revoked_at`, una vez

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| subject_person_id | uuid | No | FK compuesta → people | Titular de los datos | `9000…0002` (Juan) |
| granted_by_person_id | uuid | No | FK compuesta → people | Quién autoriza | `9000…0001` (María) |
| purpose | text | No | GENERAL, HEALTH, IMAGES | Propósito | `HEALTH` |
| policy_version | text | No | Hasta 20 caracteres (API); una vigente por titular, quien autoriza, propósito y versión (único parcial `where revoked_at is null`) | Versión del texto | `1.0` |
| channel | text | No | APP, PAPER, WHATSAPP | Medio | `APP` |
| evidence_path | text | Sí | Ruta en Storage | Soporte escaneado | `null` |
| granted_at | timestamptz | No | — | Otorgada | `2027-01-10 09:00-05` |
| revoked_at | timestamptz | Sí | — | Revocada | `null` |

### Grupos

**`groups`**

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| name | text | No | — | Nombre | `Sub-10 A` |
| category | text | No | Texto libre | Categoría | `Sub-10` |
| birth_year_from | smallint | Sí | — | Año de nacimiento desde | `2016` |
| birth_year_to | smallint | Sí | ≥ birth_year_from | Hasta | `2017` |
| schedule_template_id | uuid | Sí | FK compuesta → schedule_templates; al crear, la plantilla por defecto; vacío = sin horario fijo | Horario | `b300…0001` (Horario estándar) |
| coach_member_id | uuid | Sí | FK compuesta → tenant_members | Entrenador | `3000…0003` (Diego) |
| capacity | smallint | Sí | > 0 | Cupo | `25` |
| is_active | boolean | No | Default true | Activo | `true` |

**`group_assignments`**

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| group_id | uuid | No | FK compuesta → groups | Grupo | `b000…0001` |
| player_id | uuid | No | FK compuesta → players; único vigente por grupo | Jugador | `9000…0002` |
| jersey_number | smallint | Sí | 1 a 99; único vigente por grupo | Camiseta | `10` |
| start_date | date | No | — | Desde | `2027-01-10` |
| end_date | date | Sí | Vacío = vigente | Hasta | `null` |

**`venues`** — lugares de entrenamiento (canchas)

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| name | text | No | Único por tenant entre no borrados (sin distinguir mayúsculas) | Nombre | `La Villa` |
| address | text | Sí | — | Dirección | `Villa Olímpica, Cra 12 # 30-15` |
| city | text | Sí | — | Ciudad | `Pereira` |
| maps_url | text | Sí | URL | Enlace para llegar | `https://maps.app.goo.gl/…` |
| notes | text | Sí | — | Indicaciones | `Entrada por la puerta 3` |
| is_active | boolean | No | Default true; no se desactiva con franjas vigentes | Activo | `true` |

Ejemplo: `b200…0001` La Villa · `b200…0002` Ukumari.

**`schedule_templates`** — plantillas de horario (el "horario estándar" y sus variantes)

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| name | text | No | Único por tenant entre no borrados | Nombre | `Horario estándar` |
| is_default | boolean | No | Solo una por tenant (único parcial) | La que toman los grupos nuevos | `true` |
| is_active | boolean | No | No se desactiva si la usa algún grupo activo | Activa | `true` |

Ejemplo: `b300…0001` Horario estándar (por defecto) · `b300…0002` Juvenil · `b300…0003` Porteros.

**`schedule_template_slots`** — franjas semanales de una plantilla

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| template_id | uuid | No | FK compuesta → schedule_templates | Plantilla | `b300…0001` |
| weekday | smallint | No | 1 = lunes … 7 = domingo (ISO 8601) | Día | `2` (martes) |
| venue_id | uuid | No | FK compuesta → venues | Lugar | `b200…0001` (La Villa) |
| start_time | time | No | Hora local de la academia (`tenants.timezone`) | Inicio | `15:30` |
| end_time | time | No | > start_time | Fin | `17:30` |
| area | text | Sí | — | Cancha o zona dentro del lugar | `Cancha 2` |
| valid_from | date | No | — | Vigente desde | `2027-01-10` |
| valid_to | date | Sí | Vacío = vigente; ≥ valid_from | Vigente hasta | `null` |

Ejemplo (Horario estándar, todos los grupos formativos):

| Día | Hora | Lugar | Grupos que la usan |
|---|---|---|---|
| Martes y jueves | 3:30–5:30 p. m. | La Villa | Sub-8, Sub-10, Sub-12 |
| Miércoles y viernes | 3:00–5:00 p. m. | Ukumari | Sub-8, Sub-10, Sub-12 |

La plantilla "Juvenil" (lunes y miércoles 6:00–8:00 p. m., Ukumari) la usan Sub-15 y Sub-17. Cambiar el estándar ("desde el 1 de febrero los jueves son en Ukumari") cierra la franja actual (`valid_to = 2027-01-31`) y crea la nueva (`valid_from = 2027-02-01`): un solo cambio para todos los grupos que la usan.

### Cobros

**`billing_concepts`**

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| code | text | No | Único por tenant entre no borrados; MAYÚSCULAS | Código | `MENSUALIDAD_SUB_10` |
| name | text | No | — | Nombre | `Mensualidad Sub-10` |
| category | text | No | MONTHLY_FEE, ENROLLMENT_FEE, UNIFORM, TOURNAMENT, OTHER | Categoría (reportes) | `MONTHLY_FEE` |
| billing_period | text | No | MONTHLY, ONCE | Periodicidad | `MONTHLY` |
| default_price | numeric(12,2) | No | ≥ 0 | Precio de lista | `80000.00` |
| is_active | boolean | No | Default true | Activo | `true` |

Otros conceptos de Los Pumas: `MATRICULA_2027` (ENROLLMENT_FEE, ONCE, 50.000) y `UNIFORME_COMPLETO` (UNIFORM, ONCE, 120.000).

**`enrollment_packages`**

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| name | text | No | — | Nombre | `Promo enero 2027` |
| description | text | Sí | — | Descripción | `Primeros 3 meses con 25% de descuento` |
| valid_from | date | Sí | — | Vigente desde | `2027-01-01` |
| valid_to | date | Sí | ≥ valid_from | Hasta | `2027-01-31` |
| is_active | boolean | No | Default true | Activo | `true` |

**`package_items`** — PK `(package_id, concept_id)`

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| package_id | uuid | No | PK, FK compuesta → enrollment_packages | Paquete | `d100…0002` (Promo enero) |
| concept_id | uuid | No | PK, FK compuesta → billing_concepts | Concepto | `d000…0001` (Mensualidad) |
| price | numeric(12,2) | Sí | ≥ 0; vacío = precio de lista | Precio en el paquete | `60000.00` |
| promo_months | smallint | Sí | > 0; solo conceptos MONTHLY | Meses con precio especial | `3` |
| quantity | smallint | No | Default 1; > 0 | Cantidad | `1` |

**`enrollments`** — no se borra, se termina. RLS: leen, crean y modifican OWNER, ADMIN y STAFF; VIEWER no ve nada. Una sola sin terminar por jugador (único `(tenant_id, player_id)` donde `status <> 'ENDED'`)

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| player_id | uuid | No | FK compuesta → players | Jugador | `9000…0002` |
| package_id | uuid | Sí | FK compuesta → enrollment_packages | Paquete de origen | `d100…0002` |
| billing_day | smallint | No | 1 a 28 | Día de cobro | `5` |
| start_date | date | No | — | Inicio | `2027-01-10` |
| end_date | date | Sí | — | Fin | `null` |
| status | text | No | ACTIVE, PAUSED, ENDED | Estado | `ACTIVE` |

**`enrollment_items`** — conceptos recurrentes de la inscripción. RLS: leen y crean OWNER, ADMIN y STAFF; modifican OWNER y ADMIN

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| enrollment_id | uuid | No | FK compuesta → enrollments | Inscripción | `e000…0001` |
| concept_id | uuid | No | FK compuesta → billing_concepts (MONTHLY) | Concepto | `d000…0001` |
| price | numeric(12,2) | No | ≥ 0; copiado del paquete | Precio pactado | `60000.00` |
| regular_price | numeric(12,2) | Sí | — | Precio después de la promoción | `80000.00` |
| promo_until_period | text | Sí | `YYYY-MM` | Último periodo con promoción | `2027-03` |
| discount_reason | text | Sí | Obligatorio si difiere del precio de lista | Motivo | `Promo enero 2027` |
| start_period | text | No | `YYYY-MM` | Primer periodo | `2027-01` |
| end_period | text | Sí | `YYYY-MM` | Último periodo | `null` |
| voided_at | timestamptz | Sí | El ítem no se borra: anulado no genera cobros | Anulado | `null` |

**`charges`** — lo que se debe. RLS: leen, crean y modifican OWNER, ADMIN y STAFF (STAFF cambia el estado al registrar un pago, HU-05.01). El trigger `guard_charge` solo deja cambiar `status` y `void_reason`, y no deja que STAFF anule un cobro

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| enrollment_id | uuid | Sí | FK compuesta → enrollments; vacío en cobros sueltos | Inscripción que lo creó | `e000…0001` |
| enrollment_item_id | uuid | Sí | FK compuesta → enrollment_items; único `(enrollment_item_id, period)` | Origen recurrente | `e100…0001` |
| player_id | uuid | Sí | FK compuesta → players | Jugador | `9000…0002` |
| concept_id | uuid | No | FK compuesta → billing_concepts | Concepto | `d000…0001` |
| responsible_guardian_id | uuid | No | FK compuesta → guardians; principal al generar (histórico) | Responsable | `9000…0001` (María) |
| description | text | No | — | Descripción | `Mensualidad Sub-10 enero 2027` |
| period | text | Sí | `YYYY-MM`; vacío en únicos | Periodo | `2027-01` |
| amount | numeric(12,2) | No | ≥ 0; histórico | Monto | `60000.00` |
| due_date | date | No | — | Vencimiento | `2027-01-05` |
| status | text | No | PENDING, PARTIAL, PAID, VOID | Estado ("vencido" se calcula) | `PENDING` |
| void_reason | text | Sí | Obligatorio si VOID | Motivo de anulación | `null` |

Ejemplo de cobro suelto: Uniforme completo de Juan, sin `enrollment_item_id`, $120.000, vence `2027-02-15`, `PENDING`.

**`payments`** — lo que se pagó. RLS: leen y registran OWNER, ADMIN y STAFF; modifican OWNER y ADMIN, solo para revertir (HU-05.04). El trigger `guard_payment` solo deja pasar de CONFIRMED a REVERSED, una vez y con fecha, quién y motivo: lo demás es histórico

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| payer_guardian_id | uuid | No | FK compuesta → guardians; vinculado a los jugadores de los cobros | Quién paga | `9000…0004` (Andrés) |
| amount | numeric(12,2) | No | > 0; igual a la suma de sus abonos (sin saldo a favor) | Monto | `100000.00` |
| method | text | No | CASH, TRANSFER, NEQUI, DAVIPLATA, CARD | Medio | `NEQUI` |
| reference | text | Sí | — | Referencia | `M98765432` |
| paid_on | date | No | No posterior a hoy en la zona de la academia; la hora del registro es `created_at` | Fecha del pago | `2027-01-12` |
| notes | text | Sí | — | Notas | `Lo entregó la abuela en efectivo` |
| status | text | No | CONFIRMED, REVERSED | Estado | `CONFIRMED` |
| receipt_number | integer | No | > 0; único `(tenant_id, receipt_number)`; se muestra «RC-000124» | Número de recibo | `124` |
| registered_by_member_id | uuid | No | FK compuesta → tenant_members | Quién registró | `3000…0003` (Diego) |
| registered_by_name | text | Sí | Copiado del perfil al registrar; vacío sin perfil | Nombre de quien registró | `Diego Pérez` |
| pending_after | numeric(12,2) | No | ≥ 0; lo que deben los responsables de los cobros pagados justo después del pago | Total pendiente | `180000.00` |
| idempotency_key | text | No | Único `(tenant_id, idempotency_key)`; encabezado `Idempotency-Key` | Llave del reintento | `8d0f6c1e-…` |
| request_hash | text | No | SHA-256 de la petición | Huella de la petición | `3f9a…` |
| reversed_at | timestamptz | Sí | Obligatorio si REVERSED | Cuándo se revirtió | `null` |
| reversed_by_member_id | uuid | Sí | Obligatorio si REVERSED; FK compuesta → tenant_members | Quién revirtió | `null` |
| reversed_by_name | text | Sí | Copiado del perfil al revertir; vacío sin perfil | Nombre de quien revirtió | `null` |
| reversal_reason | text | Sí | Obligatorio si REVERSED; hasta 500 caracteres en la API | Motivo de la reversa | `null` |

Sin foto del comprobante por ahora: `receipt_path` no se creó (HU-05.01).

**`payment_allocations`** — reparto del pago. RLS: leen y crean OWNER, ADMIN y STAFF; nadie modifica (sin `update` para `app_api`) ni borra

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| payment_id | uuid | No | FK compuesta → payments; único `(payment_id, charge_id)` | Pago | `c000…0015` |
| charge_id | uuid | No | FK compuesta → charges | Cobro | `f000…0040` |
| amount | numeric(12,2) | No | > 0; Σ = pago; Σ ≤ saldo del cobro | Monto aplicado | `60000.00` |
| balance_after | numeric(12,2) | No | ≥ 0; saldo del cobro justo después del abono | Saldo después | `0.00` |

**`receipt_counters`** — último número de recibo de cada academia. RLS: leen, crean y modifican OWNER, ADMIN y STAFF

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| tenant_id | uuid | No | Llave primaria; FK → tenants | Academia | `2000…0001` |
| last_number | integer | No | > 0; se toma en la transacción del pago | Último número | `124` |

El pago de $100.000 de Andrés: $60.000 a la mensualidad de enero de Juan (queda PAID) y $40.000 al uniforme (queda PARTIAL, saldo $80.000).

**`invoices`**

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| payment_id | uuid | No | Único; FK compuesta → payments | Pago facturado | `c000…0015` |
| provider | text | No | ALEGRA, FACTUS, DATAICO | Proveedor | `FACTUS` |
| external_id | text | Sí | — | Id en el proveedor | `INV-77812` |
| number | text | Sí | — | Número | `FE-1024` |
| cufe | text | Sí | — | Código único DIAN | `a1b2c3…` |
| status | text | No | PENDING, ISSUED, REJECTED | Estado | `ISSUED` |
| pdf_path | text | Sí | Ruta en Storage | PDF | `invoices/2000…0001/FE-1024.pdf` |
| error_message | text | Sí | — | Error del proveedor | `null` |
| issued_at | timestamptz | Sí | — | Emisión | `2027-01-12 19:15-05` |

## 5.5 Reglas de integridad clave

| Regla | Implementación |
|---|---|
| Un usuario, una membresía por tenant | Único `(tenant_id, user_id)` |
| Una suscripción vigente por tenant | Único parcial `tenant_id where status <> 'CANCELED'` |
| Un acudiente principal por jugador | Único parcial `guardian_links (player_id) where is_primary` |
| Todo acudiente necesita celular al registrarse o vincularse, reciba avisos o no | API: 400 en el campo si la persona es nueva, 409 `GUARDIAN_PHONE_REQUIRED` si ya existe; sin limpieza de datos históricos (HU-02.24) |
| Celular único entre acudientes no borrados de una academia | API: consulta de `people` y `guardians` dentro de transacción serializable con reintento al inscribir, vincular o cambiar celular; 409 `GUARDIAN_PHONE_ALREADY_EXISTS`. Sin índice único ni trigger; migración `AddPeoplePhoneIndex` con índice normal `(tenant_id, phone)`, filtrado por `phone is not null and deleted_at is null`, para limitar los bloqueos al número consultado; jugadores pueden repetirlo y duplicados guardados no se limpian ni bloquean otros cambios (HU-02.24) |
| Todo jugador que se registra queda inscrito | API: `POST /players` crea la inscripción en la misma transacción, sin cobros si no se indican; una migración inscribió a los activos anteriores (HU-04.11) |
| Una posición principal por jugador | Único parcial `player_positions (player_id) where is_primary` |
| Número de camiseta único por grupo (vigentes) | Único parcial `(group_id, jersey_number) where end_date is null` |
| Jugador una vez por grupo (vigente) | Único parcial `(group_id, player_id) where end_date is null` |
| Una plantilla de horario por defecto por tenant | Único parcial `schedule_templates (tenant_id) where is_default` |
| Franjas de una plantilla sin cruces el mismo día | Restricción de exclusión (`btree_gist`): `template_id =`, `weekday =`, rango de horas `&&`, rango de vigencia `&&` |
| Borrado físico imposible para la API | `app_api` sin `DELETE` en todas las tablas (HU-00.10); una relación pura lo recibe con `grant delete` en su migración |
| Lugar con franjas vigentes no se desactiva | API (409 `VENUE_IN_USE`) |
| Plantilla usada por grupos activos no se desactiva | API (409 `SCHEDULE_TEMPLATE_IN_USE`) |
| Una mensualidad por concepto recurrente y periodo | Único `(enrollment_item_id, period)` |
| Persona sin duplicar por documento | Único parcial `(tenant_id, document_type, document_number) where document_number is not null and deleted_at is null` |
| Únicos de catálogos ignoran los borrados | Todo único en tablas con borrado lógico es parcial `where deleted_at is null` (nombre del lugar, código del concepto, nombre de la plantilla) |
| Sin borrado físico accidental | `revoke delete` a `app_api` en tablas con borrado lógico, financieras y legales |
| Catálogo en uso no se borra | API: concepto con cobros, lugar o plantilla con franjas, grupo con asignaciones → 409 `*_IN_USE`; se desactiva (`is_active = false`) |
| Datos de salud con autorización | `person_health.consent_id` obligatorio |
| Factura única por pago | Único `invoices.payment_id` |
| Cambio de pagador bloqueado con factura vigente | Trigger en `payments` (factura `PENDING` o `ISSUED`) |
| Abonos = pago (sin saldo a favor) y ≤ saldo del cobro | API: 400 `VALIDATION_ERROR` si no suman el pago, 409 `ALLOCATION_EXCEEDS_BALANCE`; transacción serializable con reintento para pagos a la vez (HU-05.01) |
| Número de recibo consecutivo por academia, sin saltos | `receipt_counters` se incrementa en la misma transacción del pago; único `(tenant_id, receipt_number)` (HU-05.01) |
| Un pago por llave de idempotencia | Único `(tenant_id, idempotency_key)`; otra petición con la misma llave → 409 `IDEMPOTENCY_KEY_REUSED` (HU-05.01) |

## 5.6 Valores de listas cerradas

| Campo | Valores |
|---|---|
| tenants.business_type | ACADEMY, GYM, DAYCARE, OTHER |
| tenants.status | ACTIVE, SUSPENDED |
| tenant_members.role | OWNER, ADMIN, STAFF, VIEWER |
| tenant_members.status | ACTIVE, DISABLED |
| tenant_invitations.role | OWNER, ADMIN, STAFF, VIEWER |
| audit_logs.action | CREATE, UPDATE, DELETE, RESTORE, LOGIN, INVITE |
| audit_logs.actor_type | USER, SYSTEM |
| tenant_legal_profiles.tax_id_type | NIT, CC |
| tenant_legal_profiles.tax_regime | VAT_RESPONSIBLE, NOT_VAT_RESPONSIBLE, SIMPLE_REGIME |
| invoicing_provider / invoices.provider | ALEGRA, FACTUS, DATAICO |
| platform_plans.code | FREE, BASIC, PRO |
| tenant_subscriptions.status | TRIALING, ACTIVE, PAST_DUE, CANCELED |
| agreement_acceptances.document | TERMS_OF_SERVICE, DPA, PRIVACY_POLICY |
| agreement_acceptances.channel | APP, WEB, OPERATOR |
| method (pagos) | CASH, TRANSFER, NEQUI, DAVIPLATA, CARD |
| people.document_type | CC, TI, RC, CE, PA, PPT, PEP, FOREIGN_ID |
| people.gender | FEMALE, MALE, UNDISCLOSED |
| guardians.invoice_document_type | CC, NIT, CE |
| guardians.notify_channel | WHATSAPP, EMAIL |
| players.dominant_foot | RIGHT, LEFT, BOTH |
| players.status | ACTIVE, INACTIVE, GRADUATED |
| player_positions.position | GOALKEEPER, DEFENDER, MIDFIELDER, FORWARD |
| guardian_links.relationship | MOTHER, FATHER, GRANDPARENT, UNCLE_AUNT, SELF, OTHER |
| data_consents.purpose | GENERAL, HEALTH, IMAGES |
| data_consents.channel | APP, PAPER, WHATSAPP |
| billing_concepts.category | MONTHLY_FEE, ENROLLMENT_FEE, UNIFORM, TOURNAMENT, OTHER |
| billing_concepts.billing_period | MONTHLY, ONCE |
| enrollments.status | ACTIVE, PAUSED, ENDED |
| charges.status | PENDING, PARTIAL, PAID, VOID ("vencido" se calcula) |
| payments.status | CONFIRMED, REVERSED |
| invoices.status | PENDING, ISSUED, REJECTED |

En minúsculas a propósito: `audit_logs.entity`, `tenants.timezone`, `tenants.slug`, `groups.category`.

Números, no texto: `schedule_template_slots.weekday` (1 = lunes … 7 = domingo, ISO 8601).

## 5.7 Vistas

- `v_charge_balances` (`security_invoker = true`, HU-05.02): cada cobro con `category` (la del concepto), `amount`, `paid` (abonos de pagos `CONFIRMED`), `balance` y `paid_on` (la fecha del último pago, si está `PAID`). Lo vencido no es una columna: se calcula en la consulta con la fecha de la academia.
- El estado de cuenta del acudiente no es vista: es una consulta sobre `v_charge_balances` (los cobros de los que es responsable) y `payments` (los que hizo), con la fecha de la academia (HU-05.03).
- "Quién entrena un día" no es vista: es una consulta parametrizada por fecha (día de la semana y vigencia en la zona horaria de la academia).
- Reglas: siempre `security_invoker`; siempre con `tenant_id`; mapeadas en EF como entidades sin clave que implementan `ITenantEntity`; creadas en migraciones.
