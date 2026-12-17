# Spec Delta

## ADDED Requirements

### Requirement: Celular siempre obligatorio para el acudiente
En «Agregar acudiente», el celular SHALL estar marcado como obligatorio siempre, y «Recibe los avisos de pago» SHALL NOT decir «Necesita el celular».

#### Scenario: [M] Acudiente sin avisos
- **WHEN** un staff apaga «Recibe los avisos de pago», deja el celular vacío y guarda
- **THEN** ve el error en el celular y no se guarda

### Requirement: Celular repetido entre acudientes
En «Inscribir», «Agregar acudiente», «Editar acudiente» y «Editar datos», tras 400 ms sin escribir el celular, el aviso «Ese celular ya es de otro acudiente.» SHALL salir debajo del campo y bloquear el envío hasta cambiarlo. Con un número guardado sin campo, SHALL salir encima del botón al guardar. La consulta no SHALL impedir que un jugador que no es acudiente repita el celular (criterio 4).

#### Scenario: [M] Consultar el celular antes de guardar (criterio 10)
- **WHEN** se escribe un celular válido de otro acudiente en las cuatro pantallas y pasan 400 ms sin cambios
- **THEN** aparece el aviso en el campo y no se envía; con celular guardado sin campo el 409 de guardar se muestra encima del botón

### Requirement: Text examples explain the expected input
Los campos de las cuatro pantallas SHALL mostrar los ejemplos del criterio 13: «Como en su documento», «Sin puntos ni espacios», «10 dígitos, empieza por 3», «nombre@correo.com», «Número del carné» y «dd/mm/aaaa». La tarjeta registrada SHALL decir «Celular terminado en NNNN».

#### Scenario: [M] Ejemplos y tarjeta minimizada (criterio 13)
- **WHEN** se abren las cuatro pantallas y se encuentra una persona registrada con celular terminado en 0101
- **THEN** los campos muestran sus ejemplos, las fechas usan «dd/mm/aaaa» y la tarjeta dice «Celular terminado en 0101» sin mostrar el celular completo

## REMOVED Requirements

### Requirement: Celular del acudiente según los avisos
**Reason**: el celular ya no depende de los avisos.
**Migration**: «Celular siempre obligatorio para el acudiente».
