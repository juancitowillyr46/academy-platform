# Spec Delta

## ADDED Requirements

### Requirement: Posiciones y pie dominante
«Datos del jugador» de la ficha SHALL mostrar «Posición» (la principal) y «Pie dominante» («Sin registrar» si no hay). En el boceto 8b, OWNER y ADMIN SHALL editarlos con «Posición principal», «También juega de» (varias, se cierra con «Listo», sin la principal) y «Pie dominante» («Derecho», «Izquierdo», «Ambos»), con las etiquetas Arquero, Defensa, Volante y Delantero.

#### Scenario: [M] Registrar posiciones y pie
- **WHEN** un admin abre el boceto 8b, elige «Volante», marca «Delantero» y «Defensa» en «También juega de», toca «Listo», elige «Izquierdo» y guarda
- **THEN** la ficha muestra «Volante» y «Izquierdo» con «Datos guardados», y al volver al boceto 8b siguen marcados
