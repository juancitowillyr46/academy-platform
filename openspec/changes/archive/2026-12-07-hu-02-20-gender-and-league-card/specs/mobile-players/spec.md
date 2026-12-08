# Spec Delta

## ADDED Requirements

### Requirement: Género y carné de la liga
«Datos personales» de la ficha SHALL mostrar «Género» y «Datos del jugador» SHALL mostrar «Carné de la liga» («Sin registrar» si no hay); se editan en el boceto 8 (lista «Femenino», «Masculino», «Prefiere no decir») y en el boceto 8b. Un VIEWER SHALL NOT verlos.

#### Scenario: [M] Registrar género y carné
- **WHEN** un admin elige «Femenino» en el boceto 8 y escribe el carné en el boceto 8b, y luego entra un viewer
- **THEN** la ficha muestra «Femenino» y el carné en mayúsculas; el viewer no ve las dos filas
