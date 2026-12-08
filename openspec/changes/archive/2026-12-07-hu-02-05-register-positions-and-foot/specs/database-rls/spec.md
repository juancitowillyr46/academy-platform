# Spec Delta

## ADDED Requirements

### Requirement: Player positions are isolated by RLS
`player_positions` SHALL tener RLS: los miembros activos de la academia leen; OWNER y ADMIN insertan, cambian y borran. La academia A SHALL NOT leer ni escribir las posiciones de B. `app_api` SHALL tener `DELETE` solo en `guardian_links` y `player_positions`.

#### Scenario: [Int] RLS de las posiciones
- **WHEN** por SQL como `app_api`, un admin de A lee, inserta, cambia y borra posiciones de un jugador de B, y un staff de A intenta escribir las de un jugador de A
- **THEN** A ve cero filas de B y cambia cero filas, y al staff la base se lo impide

#### Scenario: [Int] Permisos de borrado
- **WHEN** se listan los permisos de `app_api` sobre las tablas de `public`
- **THEN** solo `guardian_links` y `player_positions` tienen `DELETE`
