# Design: HU-02.18 Reintentar ante un bloqueo mutuo

## Context

- Verificado (CI, PR 63): `InvalidOperationException -> PostgresException 40P01`; el filtro actual solo acepta `DbUpdateException` con `23505`, así que no reintenta.
- Verificado (experimento temporal, revertido): con ids al azar falla en la primera repetición, 3 de 3; reintentando también `40P01`, 5 de 5 corridas pasan.
- Deducido, no observado: EF ordena las inserciones de `people` por id.

## Decisions

- Filtro: `catch (Exception ex) when (attempt < MaxAttempts && ex.GetBaseException() is DbException { SqlState: "23505" or "40P01" })`, igual en forma al de `LinkGuardian`. Se limpia el `ChangeTracker` y se vuelve a leer.
- Es seguro repetir: hay un solo `SaveChanges`, y la base deshace entera la transacción cancelada.
- Descartado: ordenar los ids según el documento (depende del orden interno de EF) y un candado consultivo por documento (SQL a mano y transacción explícita para algo que el reintento resuelve).
- Prueba determinista: un disparador temporal en `players`, solo para la academia de la prueba, lanza `40P01` una vez (cuenta con una secuencia, que no se deshace) o siempre.

## Risks / Trade-offs

- [Cinco bloqueos seguidos] → 500, como hoy; no se oculta.
- [Otras escrituras] → `LinkGuardian` inserta una sola persona y `ChangeGuardianLink` no inserta personas; no se ha observado un bloqueo allí y no se tocan.
