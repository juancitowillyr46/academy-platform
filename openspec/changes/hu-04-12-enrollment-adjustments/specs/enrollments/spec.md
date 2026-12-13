# Spec Delta

## ADDED Requirements

### Requirement: The enrollment names its concepts
La inscripción SHALL devolver en `concepts` los nombres de sus conceptos, mensuales y de una sola vez, sin repetir y sin contar lo anulado.

#### Scenario: [Int] Conceptos de la inscripción
- **WHEN** consulta una inscripción con una matrícula y una mensualidad, y otra a la que le quitaron los cobros
- **THEN** la primera devuelve los dos nombres una sola vez y la segunda una lista vacía
