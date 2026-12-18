# Diseño

## Context
Los cobros salen de precios enteros por cantidad, así que sus saldos son enteros y siempre se pueden pagar completos.

## Decisions
- La regla `Money` del validador cambia «hasta dos decimales» por «sin centavos», con el mensaje «El valor va en pesos, sin centavos.». Se aplica al valor del pago y al de cada abono.
- `80000.00` sigue siendo válido: es un valor entero.
- El máximo pasa a ser el mayor valor entero que cabe en la columna, igual que en los precios. Ese límite se comparte desde `MoneyColumn` en vez de repetirse.
- Contrato: la petición y la respuesta no cambian de forma; el código de error ya existe.

## Risks
- Los datos guardados no se revisaron. Un pago anterior con centavos se conserva, y un cobro anterior con centavos no se podría saldar completo. No se corrigen datos en este cambio.
