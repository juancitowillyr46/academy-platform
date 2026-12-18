## ADDED Requirements

### Requirement: Payments are in whole pesos
El valor de un pago y el de cada abono SHALL ir en pesos enteros; con centavos SHALL responder 400 `VALIDATION_ERROR` y no guardar nada.

#### Scenario: [Int] Pago o abono con centavos
- **WHEN** se registra un pago de $80.000,50, o un pago de $80.000 repartido en abonos de $40.000,50 y $39.999,50
- **THEN** responden 400 `VALIDATION_ERROR`, nombran el campo y no se guarda ningún pago
