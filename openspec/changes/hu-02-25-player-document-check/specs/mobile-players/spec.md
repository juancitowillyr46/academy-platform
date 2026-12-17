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

### Requirement: Duplicate phone and document notices share one warning card
Los tres avisos SHALL usar un componente ámbar con alerta. El celular repetido SHALL decir «Ese celular ya es de otro acudiente» y «Escribe otro número.», sin borde rojo, tanto junto al campo como encima del botón si no hay campo (criterio 7).

#### Scenario: [M] Tarjeta común de celular repetido
- **WHEN** un celular es de otro acudiente en Inscribir, Agregar acudiente, Editar acudiente o Editar datos
- **THEN** se muestra la misma tarjeta ámbar junto al campo o encima del botón con número guardado oculto
