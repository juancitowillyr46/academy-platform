# 3.8 Arquitectura del móvil

La app móvil es el canal principal del producto: owner, admin y staff gestionan la academia desde el celular, con una mano y en la cancha (ADR 0031). Es una app Expo en `apps/mobile`, dentro del mismo repositorio que la API, que habla con la API .NET y con Supabase Auth, y comparte con la web los paquetes de `packages/`.

Este archivo describe la arquitectura y el stack. Las reglas de código y el sistema de diseño están en [6.5](conventions.md#65-convenciones-del-móvil-expo--react-native); las decisiones, en los ADR 0019 (reemplazado), 0031 y 0032 de [decisions.md](decisions.md).

**Estado:** la base existe desde HU-10.01 (proyecto, tema, layout raíz, lint y CI) y el cliente de la API con TanStack Query desde HU-10.02. Lo que este archivo marca como *(próximo)* lo agregan las demás historias de EP-10 ([3.8.8](#388-qué-existe-y-qué-falta)).

## 3.8.1 Stack

| Capa | Pieza | Versión | Para qué |
|---|---|---|---|
| Framework | Expo | SDK 58 (React Native 0.88, React 19.3) | App nativa iOS y Android desde un solo código; New Architecture |
| Navegación | Expo Router | 58 | Rutas por archivo en `app/`; sin `@react-navigation/*` |
| Componentes | gluestack-ui | v5 (`@gluestack-ui/core` 5.0.16) | Componentes accesibles, copiados a `src/shared/ui/` |
| Estilos | NativeWind + Tailwind CSS | NativeWind 5.0.0-rc.2 (fijada), Tailwind 4.3.5 | Utilidades `className` con los tokens del sistema de diseño |
| Compilación de CSS | `react-native-css`, `lightningcss` | 4.0.0-rc.1 y 1.30.1 (fijadas) | Otra versión de `lightningcss` rompe la compilación |
| Tipografía | Public Sans (`@expo-google-fonts/public-sans`) | 400 a 800 | Una familia por peso |
| Datos del servidor | TanStack Query (`@tanstack/react-query`) | 5 | Caché, recarga y reintentos |
| Estado de la app | Zustand · `useState` | — | Academia activa y preferencias |
| Formularios | React Hook Form · Zod | 7 | Validación tipada; `shared/errors` pone los errores de la API en los campos |
| Sesión | `@supabase/supabase-js` + Expo SecureStore | — | Login y renovación automática del token (cada hora, en segundo plano, solo con la app abierta). La sesión mide unos 1800 bytes y SecureStore admite unos 2048 por valor: se guarda en trozos. En la web, `localStorage` |
| Cliente de la API | `packages/api-client`: `openapi-typescript` (tipos generados) + `openapi-fetch` | 7 y 0.17 | Tipos generados del OpenAPI; llamadas tipadas con `fetch` |
| Dominio compartido | `packages/domain` | — | Mensaje en español por `code` (catálogo de 6.2) y errores por campo; formato de dinero y fechas *(próximo)* |
| Pruebas | Jest (`jest-expo`), Testing Library · Maestro *(próximo)* | Jest 30, Testing Library 14 | Pruebas mínimas: solo lo que piden los criterios |
| Lint | ESLint + `eslint-config-expo` + `eslint-plugin-boundaries` | ESLint 9 | Límites de importación entre features y `shared` |
| Builds | Expo Services: Build, Submit, Update *(próximo, HU-10.06)* | — | Compila iOS en la nube desde Windows; correcciones sin pasar por las tiendas |
| Herramientas | pnpm 12 con corepack, Node 24 | — | Workspace de pnpm; nada instalado de forma global |

## 3.8.2 Componentes

La app se organiza en tres capas que solo dependen hacia abajo: las rutas montan pantallas de una feature, las features usan `shared`, y `shared` es lo único que habla con los paquetes y con los servicios externos.

```mermaid
flowchart TB
  subgraph Phone["Celular · Expo Go en desarrollo, build de Expo en el piloto"]
    subgraph Routes["app/ · rutas de Expo Router (delgadas)"]
      L["_layout.tsx<br/>proveedores · fuente · splash"]
      RA["(auth)/<br/>login · registro · invitación"]
      RS["select-tenant"]
      RT["(app)/(tabs)/<br/>Inicio · Buscar · Cobros · Academia"]
    end
    subgraph Features["src/features/* · una carpeta por caso de uso"]
      F["home · players · payments · charges · …<br/>screens · components · api.ts · hooks"]
    end
    subgraph Shared["src/shared/*"]
      UI["ui · theme<br/>gluestack + tokens"]
      AU["auth<br/>sesión Supabase"]
      TE["tenant<br/>academia activa · marca"]
      AP["api<br/>TanStack Query"]
      ER["errors<br/>code → mensaje"]
    end
  end
  subgraph Pkg["packages/ · workspace de pnpm"]
    AC["api-client<br/>generado del OpenAPI"]
    DM["domain<br/>errores · formato"]
  end
  API["API .NET 10<br/>/api/v1/tenants/{tenantId}/..."]
  SA["Supabase Auth"]
  SS[("SecureStore<br/>sesión · academia activa")]

  L --> UI
  Routes --> Features
  Features --> Shared
  AP --> AC --> API
  ER --> DM
  AU --> SA
  AU --> SS
  TE --> SS
  TE --> AP
  AU --> AP
```

- **Rutas delgadas:** cada archivo de `app/` solo monta la pantalla de su feature; la lógica vive en `src/features/`.
- **Una feature no importa otra** y **`shared` no importa features.** ESLint lo verifica en CI (`mobile.yml`); una importación prohibida deja el PR en rojo.
- **Nada de datos de prueba:** una pestaña o sección sin API no se construye ni se muestra (la pestaña Cobros llega con EP-05).

## 3.8.3 Flujo de una petición

Desde que el usuario abre la app hasta que ve datos de su academia:

```mermaid
sequenceDiagram
  autonumber
  actor U as Usuario
  participant App as App (Expo)
  participant SS as SecureStore
  participant SA as Supabase Auth
  participant API as API .NET

  U->>App: Abre la app
  App->>SS: ¿Hay sesión y academia activa?
  alt Sin sesión
    App->>SA: Login (correo y contraseña)
    SA-->>App: JWT + refresh token
    App->>SS: Guarda la sesión
  end
  App->>API: GET /api/v1/me/tenants (Bearer)
  API-->>App: Academias del usuario y su marca
  App->>SS: Guarda la academia activa
  Note over App: Aplica el color primario de la academia al tema
  U->>App: Busca un jugador
  App->>API: GET /api/v1/tenants/{tenantId}/players (Bearer)
  alt Respuesta correcta
    API-->>App: 200 · lista paginada
    Note over App: TanStack Query la guarda en caché
  else Error
    API-->>App: Problem Details con code
    Note over App: Mensaje en español de packages/domain.<br/>Un 401 llama al cierre de sesión (HU-10.03 lleva al login)
  end
```

- La academia **nunca** viaja en el cuerpo: `shared/api` arma `/tenants/{tenantId}/...` con la academia activa en cada llamada; los tipos de la feature no tienen `tenantId`. Sin token, o sin academia en una ruta de academia, la llamada no sale.
- `packages/api-client/src/schema.d.ts` se genera con `corepack pnpm --filter @academy-platform/api-client generate` cada vez que cambia `apps/api/openapi/v1.json`; `mobile.yml` falla si quedó desactualizado.
- Los datos del servidor viven solo en TanStack Query; Zustand guarda la academia activa y las preferencias, nunca respuestas de la API.
- Variables `EXPO_PUBLIC_*`: solo valores públicos (URL de la API, URL y *anon key* de Supabase). La clave `service_role` nunca llega a la app.

## 3.8.4 Navegación

| Grupo | Rutas | Requiere | Historia |
|---|---|---|---|
| `(auth)` | login · registro · `invite/[token]` (enlace del correo o WhatsApp) | Sin sesión | HU-10.03 (login), HU-10.07 (registro e invitación) |
| `select-tenant` | Selector de academia (wireframe 2) o "sin academia" (wireframe 26); con una sola academia se entra directo | Sesión y sin academia activa | HU-10.05 |
| `(app)/(tabs)` | Barra inferior: Inicio · Buscar · Cobros · Academia; oculta en formularios | Sesión y academia | HU-02.15 a HU-02.17, HU-01.11; Cobros con EP-05 |

Hoy existen `(auth)/login`, `select-tenant` y `(app)/index`, un inicio provisional con el nombre de la academia, «Cambiar de academia» (con más de una) y «Salir» (con confirmación) hasta que lleguen las pestañas. El layout raíz protege cada grupo con `Stack.Protected` según la sesión y la academia activa. Un 401 de la API cierra la sesión, borra la caché de TanStack Query y la academia activa, y vuelve al login con «Tu sesión terminó. Entra de nuevo».

**Academia activa y marca (HU-10.05):** `shared/tenant` la guarda en Zustand y en SecureStore junto con el usuario de la sesión; otro usuario nunca la hereda y cerrar sesión la borra. Al abrir la app se entra con la guardada y se confirma con `GET /api/v1/me/tenants`; si ya no está (miembro deshabilitado o academia suspendida), se va al selector. `shared/theme/brand.tsx` cambia `primary` y `primary-soft` (con `vars()` de NativeWind) solo con los cuatro colores probados de 6.5, en claro y oscuro; `null` u otro color dejan el azul. El rol se muestra como «Dueño», «Administrador», «Personal» o «Solo consulta»; `MemberRole` aún no lista sus valores en el OpenAPI (HU-00.12).

## 3.8.5 Sistema de diseño en el código

Los tokens de [6.5](conventions.md#65-convenciones-del-móvil-expo--react-native) viven en `apps/mobile/global.css` y llegan a las pantallas como utilidades de Tailwind:

```mermaid
flowchart LR
  T["global.css<br/>:root claro · @media dark"] --> TH["@theme<br/>bg-surface · text-text-muted · rounded-field · text-title · font-bold"]
  TH --> C["src/shared/ui<br/>Button · Text · …"]
  C --> S["Pantallas<br/>solo tokens"]
  B["Marca de la academia<br/>(HU-10.05)"] -. reemplaza primary .-> T
```

- **Colores:** `background`, `surface`, `text`, `text-muted`, `neutral`, `primary`, `on-primary`, `primary-soft`, `danger(-soft)`, `warning(-soft)`, cada uno en claro y oscuro. La paleta de Tailwind está quitada: `bg-red-500` no genera nada.
- **Modo oscuro:** sigue al celular (`prefers-color-scheme`); la app nunca lo fuerza.
- **Espacios en base 4** (`p-5` = 20) y radios con nombre: `rounded-icon` (8), `rounded-field` (14), `rounded-block` (18).
- **Tipografía:** `font-regular` a `font-extrabold` eligen la familia de Public Sans por peso, porque en Android una fuente propia ignora `fontWeight`.
- **Componentes:** plantillas de gluestack-ui v5 para NativeWind v5, copiadas y ajustadas a los tokens. Hoy: proveedor, `Button` (principal, secundario, de texto y de peligro) y `Text` (título, monto, sección, cuerpo, nombre, etiqueta, pestaña).

## 3.8.6 Pruebas, lint y CI

| Verificación | Herramienta | Dónde corre |
|---|---|---|
| Tipos | `tsc --noEmit` | Local y `mobile.yml` |
| Lint con límites de importación | ESLint + `eslint-plugin-boundaries` | Local y `mobile.yml` |
| Pruebas `[Unit]` | Jest (`jest-expo`) + Testing Library (`renderRouter` de Expo Router) | Local y `mobile.yml` |
| Pruebas `[E2E]` del móvil | Maestro *(próximo)* | Local |
| Revisión manual `[M]` | Expo Go en el iPhone del Product Owner, o la versión web en VS Code (Simple Browser) | Local |

`mobile.yml` corre solo si cambian `apps/mobile/**`, `packages/**` o los archivos de pnpm; por eso no puede ser un check obligatorio en `main`.

## 3.8.7 Desarrollo y distribución

```mermaid
flowchart LR
  D["PC Windows<br/>corepack pnpm start"] -->|misma Wi-Fi · código QR| G["Expo Go<br/>iPhone del Product Owner"]
  D -->|http://localhost:8081| W["Versión web<br/>VS Code Simple Browser"]
  D -->|push| CI["GitHub Actions<br/>mobile.yml"]
  CI --> EB["Expo Build<br/>perfil preview"]
  EB --> TF["TestFlight (iOS)"]
  EB --> GP["Prueba interna (Android)"]
  D -->|corrección de JavaScript| EU["Expo Update"]
  EU --> TF
  EU --> GP
```

- **En desarrollo:** `corepack pnpm start` en `apps/mobile` y Expo Go en el celular, o la versión web para mirar colores y espacios. La web es una aproximación: la prueba que vale es el celular. Para que el celular llegue a Supabase y a la API locales: `apps/mobile/.env.local` (copia de `.env.example`) con la IP del PC en la red Wi-Fi, la API con `dotnet run --urls http://0.0.0.0:5080` (entorno `Development`) y, si el firewall de Windows bloquea, una regla de entrada para los puertos 5080 y 54321 en el perfil privado. El token sigue emitido por `127.0.0.1`, que es lo que la API valida.
- **En el piloto** *(próximo, HU-10.06)*: Expo Build genera el perfil *preview*; se distribuye por TestFlight y la prueba interna de Google Play, y las correcciones de JavaScript llegan con Expo Update, sin pasar por las tiendas.

## 3.8.8 Qué existe y qué falta

| Historia | Qué agrega | Estado |
|---|---|---|
| HU-10.01 | Proyecto Expo, tema y tokens, layout raíz, `Button` y `Text`, paquetes vacíos, lint y CI | Hecha |
| HU-10.02 | Cliente generado del OpenAPI y TanStack Query; token y academia en cada llamada | Hecha |
| HU-10.04 | Errores por `code` con mensajes en español; errores de validación en los campos; aviso de 401 para el cierre de sesión | Hecha |
| HU-10.03 | Login y cierre de sesión con Supabase; sesión en SecureStore renovada sola; rutas protegidas; un 401 lleva al login | Hecha |
| HU-10.05 | Elegir academia, recordarla por usuario y aplicar su color | Hecha |
| HU-10.06 | Builds del piloto y distribución | Pendiente |
| HU-10.07 | Registro y aceptar una invitación desde el celular | Pendiente |

El estado vive en la tabla de la épica ([EP-10](backlog/epic-10-mobile-foundations/README.md)); esta tabla resume qué pieza de la arquitectura trae cada historia.
