## ADDED Requirements

### Requirement: The owner renames the academy from the phone
La pantalla «Datos de la academia» (boceto 19) SHALL dejar al owner cambiar el nombre con «Guardar cambios», con la ayuda «Así aparece tu academia para tu equipo y los acudientes.», y SHALL mostrar sin título la zona horaria, la moneda y la dirección web con la nota «Estos datos los configura la plataforma.» y el ícono de información; un admin SHALL verla sin poder cambiar nada.

#### Scenario: [M] Cambiar el nombre en el celular
- **WHEN** un owner cambia el nombre y toca «Guardar cambios», y cuando un admin abre la pantalla
- **THEN** se ve el aviso «Nombre guardado», el nombre nuevo se ve en la pestaña Academia, y el admin ve los datos sin campos editables
