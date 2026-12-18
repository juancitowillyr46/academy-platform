# Spec Delta

## ADDED Requirements

### Requirement: Enrollment checks the player document while typing
Inscribir SHALL consultar tras 400 ms y mostrar tarjeta ámbar con alerta: «Existe un jugador con ese documento»; coincidencia exacta bloquea Continuar con «Búscalo en lugar de inscribirlo de nuevo.»; otro tipo permite continuar con «Está registrado como RC.» (criterio 5).

#### Scenario: [M] Documento repetido al inscribir
- **WHEN** se deja de escribir el documento durante 400 ms en el paso 1
- **THEN** la tarjeta muestra coincidencia exacta bloqueante u otro tipo informativo según los bocetos 11e y 11f

### Requirement: Player editing excludes its own document
Editar datos SHALL usar el mismo aviso con `exceptPlayerId`; su documento no avisa y un acudiente que no juega solo se rechaza al guardar, debajo del campo (criterio 6).

#### Scenario: [M] Documento al editar jugador
- **WHEN** se edita el documento propio, el de otro jugador y el de un acudiente que no juega
- **THEN** el propio no avisa, el otro jugador muestra la tarjeta y el acudiente solo muestra el error de guardar bajo el campo

## MODIFIED Requirements

### Requirement: Celular repetido entre acudientes
En las cuatro pantallas, tras 400 ms, el celular repetido SHALL bloquear el envío y usar la misma tarjeta ámbar con alerta que los dos avisos de documento: «Ese celular ya es de otro acudiente» y «Escribe otro número.», sin borde rojo. Con número guardado sin campo SHALL salir encima del botón al guardar. Un jugador que no es acudiente puede repetirlo (HU-02.25 criterio 7).

#### Scenario: [M] Consultar el celular antes de guardar (criterio 10)
- **WHEN** se escribe un celular válido de otro acudiente en las cuatro pantallas y pasan 400 ms sin cambios
- **THEN** aparece la tarjeta ámbar junto al campo y no se envía; con celular guardado sin campo el 409 se muestra con la misma tarjeta encima del botón
