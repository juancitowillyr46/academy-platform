# 7. Épicas e historias de usuario

## 7.1 Cómo se trabaja el backlog

El backlog vive en `docs/backlog/`: este archivo explica cómo se trabaja y el orden; cada épica tiene su carpeta `epic-NN-<nombre>/` con un `README.md` (descripción, criterios, contrato y tabla de historias) y un archivo por historia (`hu-NN-MM-<slug>.md`). El **Estado** de una historia vive solo en la tabla de su épica; al terminarla, su PR lo actualiza ahí y, si cambia el de la épica, en la tabla de 7.2. Una historia *por refinar* que solo es una fila recibe su archivo al refinarse.

**Códigos:** épicas `EP-NN`; historias `HU-NN.MM` (`NN` = épica, `MM` = historia). Un código no se reutiliza ni se renumera; una historia nueva recibe el siguiente número libre de su épica. Ver [Códigos](../README.md#códigos).

**Formato de la épica**

| Campo | Contenido |
|---|---|
| Descripción | Objetivo en una frase + **Incluye** / **No incluye** |
| Criterios de aceptación | De 2 a 4 condiciones verificables que la dan por terminada |
| Contrato de la épica | Mapa de endpoints (método, ruta, propósito). Se revisa al empezar la épica para que las rutas, nombres y paginación sean coherentes entre sí |
| Estado | Pendiente · En curso · Hecha · Descartada |
| Prioridad | MVP · Post-MVP · Futuro |
| Esfuerzo | Suma de los tamaños de sus historias |

**Formato de la historia (HU)**

| Campo | Contenido |
|---|---|
| Encabezado | `HU-NN.MM Título` (verbo + objeto) · Prioridad · Tamaño · Depende de · Estado |
| Descripción | *Como… quiero… para…* en una línea. En las historias técnicas (EP-00), solo el objetivo |
| Criterios de aceptación | De 2 a 5, en *Dado / Cuando / Entonces*, cada uno con su marca de verificación |
| Contrato | Endpoint, petición, respuesta y errores. **Es parte del entregable** |
| Notas técnicas | Tablas, reglas, detalles de implementación que no son del contrato |
| Impacto en arquitectura | Solo si agrega un módulo, un puerto o una tabla, cambia una barrera o pide un ADR. Si no, "—" |
| Impacto en documentación | Qué archivos de `docs/` se actualizan (diccionario, ADR, convenciones, `CLAUDE.md`). Si no, "—" |

**Tamaño:** **S** = una sesión de Claude Code (un subagente cierra la historia) · **M** = 2 o 3 sesiones · **L** = se divide antes de empezar. La capacidad de una iteración la marcan las revisiones del Product Owner, no las horas de código. Los tamaños son una primera estimación y se corrigen con las sesiones reales de [iterations.md](iterations.md).

**Prioridad:** **MVP** = necesario para el piloto · **Post-MVP** = después del piloto · **Futuro** = cuando se pida. Las historias Post-MVP y Futuro están *por refinar*: tienen solo descripción y criterios iniciales.

**Marcas de verificación** (ver [6.3](../testing.md#63-estrategia-de-pruebas)):

| Marca | Significado |
|---|---|
| `[Unit]` | Test unitario |
| `[Arq]` | Test de arquitectura |
| `[Int]` | Test de integración (API en memoria + PostgreSQL en Testcontainers) |
| `[E2E]` | Test punta a punta contra Supabase local |
| `[V]` | Verificación en CI (build, migración, escáner, contrato) |
| `[M]` | Revisión manual en el PR |

**Contratos: por historia, con mapa por épica**
- **Al empezar una épica** se revisa su *Contrato de la épica*: la lista de endpoints. Así las rutas y los nombres son coherentes antes de escribir código.
- **Cada historia entrega su contrato completo**: petición, respuesta, códigos de estado y errores. El contrato se escribe al refinar la historia y se confirma en el PR.
- **El contrato vivo es el OpenAPI generado por la API.** Se guarda en el repositorio (`apps/api/openapi/v1.json`); CI lo regenera y falla si el archivo no coincide con el código. Así cada cambio de contrato aparece en el diff del PR y no hay un YAML escrito a mano que mantener.
- Un cambio que rompe un contrato ya entregado (renombrar o quitar un campo) requiere anotarlo en *Impacto en arquitectura*.

**Lista para empezar (todas las historias):** tiene criterios y contrato; sus dependencias están Hechas; sus tablas están en el diccionario ([5.4](../data-model.md#54-diccionario-de-datos)).

**Terminada (todas las historias):** los tests marcados existen y pasan; CI en verde (incluida la verificación del OpenAPI); criterios `[M]` revisados en el PR; contrato visible en Scalar con sus errores; impactos aplicados en `docs/`; cambio de OpenSpec archivado (`openspec/specs/` al día); Estado actualizado a Hecha.

**Con OpenSpec (ADR 0026)**

| Paso | Qué se hace | Resultado |
|---|---|---|
| Refinar | Se completa el archivo de la historia en `docs/backlog/` | La historia, lista para empezar |
| Proponer | `/openspec-propose` con el archivo de la historia como insumo; se revisa y aprueba el cambio | `openspec/changes/hu-NN-MM-<slug>/`: `proposal.md`, `specs/<capacidad>/spec.md` (delta), `design.md`, `tasks.md`. La historia gana la línea `Cambio: …` |
| Implementar | `/openspec-apply-change`: tests primero, luego el código; se marcan las tareas | Código y tests |
| Cerrar | OpenAPI regenerado, impactos en `docs/`, Estado `Hecha`, `/openspec-archive-change` | `openspec/specs/<capacidad>/` actualizado; el cambio pasa a `openspec/changes/archive/`; en la historia, `Cambio:` pasa a `Spec: …` |

Reglas: **la historia es la fuente** (si un criterio cambia, primero se corrige la historia y después el cambio) · el cambio se llama igual que el archivo de la historia · títulos estructurales y `SHALL`/`MUST` en inglés, el resto en español · `openspec validate --strict` antes de pedir aprobación · reglas del proyecto para OpenSpec en `openspec/config.yaml`.

**Iteraciones, orquestador y subagentes (ADR 0027)**

- **Iteración por objetivo:** un objetivo y un conjunto de historias; termina cuando todas están fusionadas (pueden ser horas). Se registran en [iterations.md](iterations.md) con sesiones estimadas y reales.
- **Equipo:**

| Quién | Rol | Responsabilidad |
|---|---|---|
| Product Owner (persona) | Product Owner y Tech Lead | Refina las historias · fija el objetivo de la iteración · **aprueba las propuestas** (los escenarios son los tests) · responde dudas · **revisa y aprueba los PR** · comprueba los `[M]` · decide en la retrospectiva |
| Orquestador (sesión principal de Claude Code) | Coordinación | Calcula la frontera (historias listas con dependencias fusionadas) · lanza los subagentes y les pasa las respuestas · lanza al revisor · push y PR · cola de merge · tabla de estados · pruebas `[E2E]` · registro de la iteración |
| `story-developer` (una instancia por historia; [definición](../../.claude/agents/story-developer.md)) | Analista y desarrollador | Propone e implementa **su** historia en su worktree; se detiene al final de cada fase y ante cualquier duda |
| `tenant-isolation-reviewer` ([definición](../../.claude/agents/tenant-isolation-reviewer.md)) | Auditor multi-tenant | Revisa cada rama antes del PR (obligatorio desde HU-00.04 si toca API, EF Core o `database/`); solo señala, no edita |

- **Ciclo:** 1) frontera → 2) un `story-developer` por historia, fase PROPONER, en paralelo → 3) el Product Owner aprueba el lote y responde dudas → 4) fase IMPLEMENTAR en paralelo → 5) revisor de aislamiento → 6) push y PR → 7) revisión del Product Owner → 8) cola de merge de uno en uno (las demás ramas se actualizan con `main`, regeneran el OpenAPI y repiten los tests; el orquestador marca `Hecha`) → 9) nota de la iteración y nueva frontera.
- **Uso de tokens:**
  1. Una conversación nueva por iteración. El punto de partida es [iterations.md](iterations.md), no la conversación anterior.
  2. En historias de riesgo alto, el revisor de aislamiento mira el diseño antes de programar.
  3. Las correcciones se juntan: se espera a tener todos los hallazgos y se envían en una sola ronda.
  4. La revisión depende del riesgo. **Alto** (seguridad, aislamiento, dinero, permisos o datos sensibles): diseño y código. **Normal** (otro cambio en API, EF Core o `database/`): solo código. **Bajo** (sin esos cambios): sin revisor. Las pruebas no se reducen. Tras corregir un fallo de aislamiento, el revisor mira otra vez esa corrección.
  5. Al cerrar cada etapa se anota en `iterations.md` el contador de tokens del subagente. El contador parece acumulado y no equivale necesariamente al costo.
- **Reglas de paralelo:** máximo **2** historias de código a la vez (se sube a 3 cuando el flujo esté probado) · **una sola migración** en vuelo · la tabla de estados y el push los maneja el orquestador · un subagente **nunca supone**: ante una duda se detiene y la devuelve.
- **Supabase local:** los subagentes no ejecutan `supabase start`, `supabase stop` ni `supabase db reset`; sus pruebas de integración usan Testcontainers. Las `[E2E]` las corre el orquestador, de una en una. Supabase en la nube no lo toca ningún agente.

## 7.2 Resumen y orden de trabajo (backend)

| Orden | Épica | Nombre | Prioridad | Historias MVP | Esfuerzo MVP | Estado |
|---|---|---|---|---|---|---|
| 1 | EP-00 | Fundaciones técnicas (API) | MVP | HU-00.01 a HU-00.07, HU-00.10 | 8 M | Hecha |
| 2 | EP-01 | Academias, miembros y acceso | MVP | HU-01.01, HU-01.02, HU-01.03, HU-01.04, HU-01.05, HU-01.07 | 3 S + 3 M | Pendiente |
| 3 | EP-02 | Personas: jugadores y acudientes | MVP | HU-02.01, HU-02.02, HU-02.08, HU-02.03, HU-02.04 | 4 S + 1 M | Pendiente |
| 4 | EP-04 | Conceptos e inscripciones | MVP | HU-04.01, HU-04.02, HU-04.03, HU-04.04, HU-04.06, HU-04.05 | 3 S + 3 M | Pendiente |
| 5 | EP-05 | Pagos y estado de cuenta | MVP | HU-05.01, HU-05.02, HU-05.03, HU-05.04, HU-05.05 | 3 S + 2 M | Pendiente |
| 6 | EP-07 | Notificaciones | MVP | HU-07.01 | 1 S | Pendiente |
| 7 | EP-03 | Grupos y horarios | MVP (parcial) | HU-03.05, HU-03.06, HU-03.01, HU-03.07 | 3 S + 1 M | Pendiente |
| 8 | EP-06 | Facturación electrónica | MVP | HU-06.01, HU-06.02, HU-06.03, HU-06.04 | 2 S + 2 M | Pendiente |
| 9 | EP-00 (cierre) | Aislamiento completo y despliegue del piloto | MVP | HU-00.09, HU-00.08 | 2 M | Pendiente |
| — | EP-10 | Fundaciones del móvil | MVP | HU-10.01 a HU-10.06 | — | Pendiente (empieza después de EP-01) |
| — | EP-11 | Fundaciones de la web | Post-MVP | HU-11.01 a HU-11.06 | — | Pendiente (después del piloto) |
| — | EP-08 | Marca blanca | Post-MVP | — | — | Pendiente |
| — | EP-09 | Planes y suscripciones | Post-MVP | — (en el piloto: plan "Piloto" por seed) | — | Pendiente |

**Por qué este orden:** todo depende del tenant y las membresías (EP-01); un cobro necesita jugador y acudiente (EP-02 antes de EP-04); el dinero es lo que más valora la academia (EP-04 y EP-05 antes de EP-03); la facturación depende de los pagos y de trámites externos (resolución DIAN, credenciales del proveedor) que avanzan en paralelo. La prueba "academia A no ve a la academia B" se agrega en cada épica; HU-00.09 solo la completa y revisa al final.

**Despliegue:** el piloto corre en una VPS de Hostinger con Dokploy (ADR 0022). Se contrata y configura en el cierre (orden 9), no antes.

## 7.3 Ejemplo de una HU de punta a punta (HU-04.04)

Esbozo de referencia: cómo se recorre una historia desde que está lista hasta el PR. Los nombres de la infraestructura (`ToProblem`, `RequireTenantRole`, …) se fijan en EP-00. Reglas de diseño en [6.1](../conventions.md#61-código-net).

```
Móvil (staff)                 API                                   Base
 │ Formulario "Cobro suelto"   │                                     │
 │ RHF + Zod (forma)           │                                     │
 │ POST /tenants/{t}/charges ─►│ B2 JWT · B3 membresía (404)         │
 │                             │ FluentValidation (400)              │
 │                             │ CreateChargeHandler                 │
 │                             │  ├ concepto (Billing, DbContext)    │
 │                             │  ├ acudiente principal              │
 │                             │  │   (People.Contracts)             │
 │                             │  └ Charge.CreateOneOff(...)         │
 │                             │ SaveChanges → interceptor ─────────►│ RLS (B1/B5)
 │◄──────────── 201 { id, … } ─│                                     │
 │ invalida caché del jugador  │                                     │
```

**0. Lista para empezar:** criterios y contrato; dependencias (HU-04.01, EP-02) Hechas; tabla `charges` en [5.4](../data-model.md#54-diccionario-de-datos) (la crea HU-04.03).

**1. Propuesta (`/openspec-propose`):** cambio `openspec/changes/hu-04-04-add-one-off-charge/`, rama con el mismo nombre.
- `proposal.md`: enlace a la historia, por qué e impacto.
- `specs/charges/spec.md`: `### Requirement: Agregar un cobro suelto` con `#### Scenario: [Int] Cobro PENDING con el acudiente principal` · `[Int] Monto vacío usa el precio de lista` · `[Int] A no crea un cobro en B → 404`.
- `design.md`: contrato, archivos (`Billing/Features/CreateCharge/*`, `People.Contracts/IGuardianDirectory.cs`, feature `charges` del móvil), migración: ninguna.
- `tasks.md`: tests primero, código, cierre.
- `openspec validate --strict` y aprobación.

**2. Implementación (`/openspec-apply-change`):** tests primero, luego el código hasta que pasen.

**3. Caso de uso en la API** (un slice = un caso de uso; el handler es el caso de uso):

```csharp
// Modules/Billing/Features/CreateCharge/
public sealed record CreateChargeRequest(
    Guid PlayerId, Guid ConceptId, decimal? Amount, DateOnly DueDate, string? Description);

public sealed class CreateChargeValidator : AbstractValidator<CreateChargeRequest>
{
    public CreateChargeValidator()
    {
        RuleFor(x => x.PlayerId).NotEmpty();
        RuleFor(x => x.ConceptId).NotEmpty();
        RuleFor(x => x.Amount).GreaterThanOrEqualTo(0).When(x => x.Amount is not null);
    }
}

public sealed class CreateChargeHandler(AppDbContext db, IGuardianDirectory guardians)
{
    public async Task<Result<CreateChargeResponse>> Handle(CreateChargeRequest r, CancellationToken ct)
    {
        var concept = await db.Set<BillingConcept>().FindAsync([r.ConceptId], ct);
        if (concept is null) return Result.NotFound();            // de otra academia → también 404

        // People es dueño de jugadores y acudientes: Billing pregunta por su contrato
        var guardianId = await guardians.GetPrimaryGuardianId(r.PlayerId, ct);
        if (guardianId is null) return Result.NotFound();

        var charge = Charge.CreateOneOff(concept, r.PlayerId, guardianId.Value,
                                         r.Amount ?? concept.ListPrice,   // criterio 2
                                         r.DueDate, r.Description);
        db.Add(charge);
        await db.SaveChangesAsync(ct);                                  // interceptor: TenantId, auditoría
        return CreateChargeResponse.From(charge);
    }
}
```

**4. Contrato:** se regenera `apps/api/openapi/v1.json` (CI falla si no coincide) y, con él, `packages/api-client`.

**5. Móvil:**

```
apps/mobile/
├── app/(app)/players/[playerId]/charge.tsx     → ruta delgada: solo monta la pantalla
└── src/features/charges/
    ├── pages/CreateChargeScreen.tsx            → formulario (teclado numérico en el monto)
    ├── data/useCreateCharge.ts                 → mutación con TanStack Query
    └── schema.ts                               → Zod: la misma forma que el validador de la API
```

```ts
export function useCreateCharge(playerId: string) {
  const tenantId = useActiveTenant();                   // shared/tenant (Zustand + SecureStore)
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (body: CreateChargeRequest) => api.charges.create(tenantId, body),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['players', playerId, 'charges'] }),
  });
}
```

Un error de la API se muestra por su `code` (mensajes de `packages/domain`); los `errors` de validación se marcan en los campos.

**6. Cierre:** CI en verde (build, analizadores, `dotnet format`, tests, OpenAPI) · impactos "—" · estado `Hecha` en la tabla de `epic-04-concepts-enrollments/README.md` · `/openspec-archive-change` (crea o actualiza `openspec/specs/charges/`) · PR "feat(billing): add a one-off charge (HU-04.04)" con la plantilla.
