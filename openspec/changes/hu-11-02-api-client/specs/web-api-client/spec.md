## Purpose

Cómo la web llama a la API: un solo servicio que solo admite las rutas, métodos, cuerpos y filtros del contrato OpenAPI.

## ADDED Requirements

### Requirement: Requests are built from the contract route
Dada una ruta y un método del contrato, el servicio SHALL enviar la petición con sus parámetros codificados y sin los filtros vacíos; si falta un parámetro de ruta SHALL NOT enviar nada.

#### Scenario: [Unit] Parámetros, filtros vacíos y parámetro faltante
- **WHEN** se llama con un parámetro de ruta que tiene caracteres especiales y un filtro vacío, y después sin el parámetro de ruta
- **THEN** la primera petición sale con el parámetro codificado y sin el filtro, y la segunda falla sin ninguna petición

### Requirement: What is not in the contract does not compile
Una ruta, un método, un cuerpo o un filtro que no estén en el contrato SHALL dar error de compilación.

#### Scenario: [V] Llamadas inválidas
- **WHEN** el código usa una ruta, un método, un campo de cuerpo o un filtro que no existen
- **THEN** la compilación falla en esa línea
