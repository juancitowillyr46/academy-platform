## ADDED Requirements

### Requirement: Changes with a composite key record their ids
El cambio de una fila cuya clave tiene varias columnas SHALL guardar esas columnas en el antes y el después. Con clave de una columna, el detalle SHALL seguir igual. Sin cambios reales SHALL NOT haber fila.

#### Scenario: [Int] Clave de varias columnas
- **WHEN** se cambia un vínculo, se cambia un registro con clave de una columna y se guarda un vínculo sin cambios
- **THEN** la fila del vínculo tiene sus dos ids, la otra tiene el mismo detalle de antes y no hay fila para el guardado sin cambios
