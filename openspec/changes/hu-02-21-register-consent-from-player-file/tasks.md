# Tasks

## 1. Pruebas primero

- [ ] 1.1 `[Int]` Ficha con `hasActiveConsent`: vigente, revocada, solo HEALTH, VIEWER `null`, la de otra academia no cuenta (criterio 1)
- [ ] 1.2 `[Unit]` `consentRequest` arma el cuerpo con «1.0», el canal y el acudiente elegido (criterio 5)
- [ ] 1.3 Confirmar que las nuevas fallan; actualizar `docs/test-inventory.md`

## 2. API y dominio

- [ ] 2.1 `GetPlayer`: `HasActiveConsent` (sin consultar para VIEWER)
- [ ] 2.2 `DATA_POLICY_VERSION` en `packages/domain`
- [ ] 2.3 Regenerar `apps/api/openapi/v1.json` y `packages/api-client`; todas las pruebas de la API pasan

## 3. Móvil

- [ ] 3.1 Fila «Autorización de datos: Sí/No» con el ícono (no VIEWER)
- [ ] 3.2 Hoja 5b, `useRegisterConsent`, aviso «Autorización registrada» y error con reintento
- [ ] 3.3 `pnpm` lint, typecheck y Jest del móvil pasan

## 4. Revisión manual en el celular `[M]`

- [ ] 4.1 Criterios 2 a 4 con owner, staff y viewer (al final del flujo, con el Product Owner)

## 5. Cierre

- [ ] 5.1 Documentación: `open-questions.md` sección 9
- [ ] 5.2 Autorrevisión de aislamiento (8 puntos); historia delicada: pedir revisión del Product Owner en el PR
- [ ] 5.3 Marcar la historia como Hecha en la tabla de EP-02
- [ ] 5.4 `openspec validate --strict`
