## ADDED Requirements

### Requirement: A charged concept is in use
Un concepto con ítems recurrentes vigentes o cobros no anulados SHALL responder 409 CONCEPT_IN_USE al borrarlo o cambiar su periodicidad.

#### Scenario: [Int] Concepto cobrado
- **WHEN** se borra o se cambia la periodicidad de un concepto usado al inscribir
- **THEN** 409 CONCEPT_IN_USE
