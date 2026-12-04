# HU-02.11 Borrar un jugador o un acudiente
MVP · M · Depende de: HU-02.09

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

**Descripción:** como owner o admin, quiero borrar un jugador o un acudiente registrado por error, para que no aparezca en la academia.

**Por refinar:** criterios y contrato se completan al evaluarla.
- El borrado es lógico: deja de verse y sus datos se conservan. Responde 204; después, 404.
- Queda en el historial quién lo borró y cuándo.
- Un jugador que deja la academia no se borra: se cambia su estado (HU-02.12).
- Por decidir: quién puede borrar; qué pasa si es acudiente principal o tiene deudas, pagos o autorizaciones; si una persona con los dos roles pierde solo uno; si se puede recuperar.

**Impacto en arquitectura:** —
**Impacto en documentación:** por definir.
