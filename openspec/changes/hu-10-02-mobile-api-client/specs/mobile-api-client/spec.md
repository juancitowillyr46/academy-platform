## ADDED Requirements

### Requirement: Every API call carries the token and the active academy
El cliente de la API del móvil SHALL enviar `Authorization: Bearer <token>` en cada llamada y SHALL armar las rutas `/api/v1/tenants/{tenantId}/...` con la academia activa, sin que la feature pase `tenantId`.

#### Scenario: [Unit] Token y academia en la llamada
- **WHEN** el cliente, con un token y una academia activa falsos, llama a `GET /api/v1/tenants/{tenantId}/players`
- **THEN** la petición sale con `Authorization: Bearer <token>` y a `/api/v1/tenants/<academia activa>/players`
