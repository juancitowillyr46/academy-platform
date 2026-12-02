# tenant-isolation Specification

## Purpose

Contexto del tenant por petición (barrera B3: membresía y estado de la academia desde la ruta) y filtro global más interceptor de `SaveChanges` (barrera B4: aislamiento de filas y protección de `TenantId`).

## Requirements

### Requirement: Tenant route resolves membership (B3)
Todo endpoint bajo `/api/v1/tenants/{tenantId}/...` SHALL ejecutarse solo si el usuario autenticado es miembro `ACTIVE` de un tenant `ACTIVE`; el `tenantId` SHALL salir únicamente de la ruta y publicarse en `ITenantContext`. Un no miembro, un miembro `DISABLED` y un tenant inexistente SHALL ser indistinguibles: 404 `RESOURCE_NOT_FOUND`. Un miembro `ACTIVE` de un tenant `SUSPENDED` SHALL recibir 403 `TENANT_SUSPENDED`.

#### Scenario: [Int] Membresía y estado del tenant en la ruta
- **WHEN** un usuario llama a un endpoint de academia con el `tenantId` de la ruta
- **THEN** miembro ACTIVE de tenant ACTIVE continúa; no miembro, miembro DISABLED o tenant inexistente responden 404 `RESOURCE_NOT_FOUND` con el mismo cuerpo; tenant SUSPENDED responde 403 `TENANT_SUSPENDED`

### Requirement: Global tenant filter hides other academies' rows (B4)
Toda entidad `ITenantEntity` SHALL tener un filtro global de EF Core con nombre `Tenant` que limita las consultas al tenant de `ITenantContext`; sin tenant en el contexto el filtro SHALL devolver cero filas. Pedir por id un registro de otra academia SHALL responder 404.

#### Scenario: [Int] Aislamiento entre dos academias (A no lee ni escribe B)
- **WHEN** un miembro de la academia A lista o pide por id un registro de la academia B
- **THEN** solo recibe filas de A y 404 `RESOURCE_NOT_FOUND` para el registro de B

### Requirement: TenantId comes only from the route
Los requests SHALL NOT tener `tenantId`; si el cuerpo trae uno, SHALL ignorarse y el registro SHALL quedar en la academia de la ruta.

#### Scenario: [Int] Request manipulado con tenantId de otra academia
- **WHEN** un miembro de A crea un registro con un campo `tenantId` de B en el cuerpo
- **THEN** el campo se ignora y el registro queda en la academia de la ruta (A)

### Requirement: SaveChanges interceptor assigns and protects TenantId
El interceptor de `SaveChanges` SHALL asignar `TenantId` desde `ITenantContext` al crear una `ITenantEntity` (sin tenant en el contexto, lanza error) y SHALL lanzar error si `TenantId` cambia al modificar. Al modificar o borrar, el `TenantId` original de la entidad SHALL ser el de `ITenantContext`; si no, lanza error. (Un `Update`/`Attach`/`Remove` de una entidad no cargada de otra academia no emite `UPDATE`/`DELETE`). El código de las features SHALL NOT asignar `TenantId`.

#### Scenario: [Unit] Asignación y protección de TenantId
- **WHEN** se crea una entidad de academia y se llama a `SaveChanges`
- **THEN** su `TenantId` es el de `ITenantContext`
- **WHEN** se modifica una entidad existente cambiando su `TenantId`
- **THEN** `SaveChanges` lanza error

#### Scenario: [Unit] Update o Remove de una entidad de otra academia
- **WHEN** se hace `Update` o `Remove` de una entidad no cargada con el `TenantId` de otra academia y se llama a `SaveChanges`
- **THEN** lanza error; con una entidad de la propia academia funciona

#### Scenario: [Int] Update y Remove forzados sobre un registro de B desde A
- **WHEN** código de una feature de A arma a mano la entidad de B y llama a `Update` o `Remove`
- **THEN** `SaveChanges` falla y el registro de B no se modifica

### Requirement: TenantId is a concurrency token
`TenantId` SHALL ser token de concurrencia en toda `ITenantEntity`: `UPDATE`/`DELETE` llevan `AND tenant_id = @original`, y una entidad armada a mano con el `Id` de otra academia y el `TenantId` de la propia afecta 0 filas (`DbUpdateConcurrencyException`, 500 genérico sin SQL ni nombres internos).

#### Scenario: [Int] Id de B con el TenantId de A
- **WHEN** código de una feature de A arma una entidad con el `Id` de B y el `TenantId` de A y llama a `Update` o `Remove`
- **THEN** la fila de B no se modifica ni se mueve a A y la respuesta es un 500 genérico sin SQL ni nombres internos

### Requirement: Source code does not bypass tenant isolation
El código de `src/` SHALL NOT asignar `TenantId` fuera del interceptor, usar `SetProperty` sobre `TenantId` ni llamar `IgnoreQueryFilters()` sin argumentos.

#### Scenario: [Arq] Código que salta el aislamiento
- **WHEN** una prueba analiza el código de `src/` (salvo el interceptor y `TenantContext`)
- **THEN** falla, con archivo y línea, si asigna `TenantId`, usa `SetProperty` sobre `TenantId` o llama `IgnoreQueryFilters()` sin argumentos
