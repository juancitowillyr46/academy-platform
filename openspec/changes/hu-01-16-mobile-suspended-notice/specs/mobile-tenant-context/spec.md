## ADDED Requirements

### Requirement: A suspended academy stops showing its data
Ante una respuesta 403 `TENANT_SUSPENDED` de la academia activa, la app SHALL dejar de mostrar sus datos, incluidos los guardados en memoria, y SHALL mostrar el aviso de academia suspendida.

#### Scenario: [Unit] La academia activa se suspende
- **WHEN** con datos ya cargados una llamada de la academia activa responde 403 `TENANT_SUSPENDED`
- **THEN** la caché queda sin esos datos, no hay academia activa y se muestra el aviso con su nombre

### Requirement: The notice gives a way out without the reason
El aviso SHALL mostrar el nombre de la academia sin el motivo, SHALL permitir pasar a otra academia si la persona tiene una y SHALL permitir cerrar sesión.

#### Scenario: [M] Salir del aviso
- **WHEN** en el celular ve el aviso una persona con otra academia y una con una sola
- **THEN** la primera puede cambiar de academia; las dos pueden salir; ninguna ve el motivo
