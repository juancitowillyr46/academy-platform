# email-delivery Specification

## Purpose

Enviar correos por un puerto que no depende del proveedor.

## Requirements

### Requirement: Emails are sent through a provider-independent port
Los módulos SHALL enviar correos solo con `IEmailSender`; el adaptador SMTP SHALL entregarlos con la configuración de la API.

#### Scenario: [E2E] Entrega en Mailpit
- **WHEN** el adaptador envía un correo con Supabase local encendido
- **THEN** Mailpit lo recibe con su destinatario, asunto y texto
