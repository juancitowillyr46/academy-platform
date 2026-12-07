## ADDED Requirements

### Requirement: The owner renames the academy from the phone
La pantalla «Datos de la academia» (boceto 19) SHALL dejar al owner cambiar el nombre con «Guardar cambios» y SHALL mostrar en «Lo cambia soporte» la zona horaria, la moneda y la dirección web; un admin SHALL verla sin poder cambiar nada.

#### Scenario: [M] Cambiar el nombre en el celular
- **WHEN** un owner cambia el nombre y toca «Guardar cambios», y cuando un admin abre la pantalla
- **THEN** el nombre nuevo se ve en la pestaña Academia, y el admin ve los datos sin campos editables
