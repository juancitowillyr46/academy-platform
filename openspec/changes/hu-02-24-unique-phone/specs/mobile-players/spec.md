# Spec Delta

## ADDED Requirements

### Requirement: Celular siempre obligatorio para el acudiente
En «Agregar acudiente», el celular SHALL estar marcado como obligatorio siempre, y «Recibe los avisos de pago» SHALL NOT decir «Necesita el celular».

#### Scenario: [M] Acudiente sin avisos
- **WHEN** un staff apaga «Recibe los avisos de pago», deja el celular vacío y guarda
- **THEN** ve el error en el celular y no se guarda

### Requirement: Celular repetido entre acudientes
En «Inscribir», «Agregar acudiente», «Editar acudiente» y «Editar datos», el aviso «Ese celular ya es de otro acudiente.» SHALL salir en el campo del celular, o encima del botón si el número guardado no está en el formulario.

#### Scenario: [M] Número de otro acudiente
- **WHEN** se guarda en cada pantalla un celular que ya es de otro acudiente
- **THEN** el aviso sale en el campo, y encima del botón con un jugador cuyo celular guardado no se muestra

## REMOVED Requirements

### Requirement: Celular del acudiente según los avisos
**Reason**: el celular ya no depende de los avisos.
**Migration**: «Celular siempre obligatorio para el acudiente».
