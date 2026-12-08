# Tasks

## 1. Pruebas primero

- [x] 1.1 `[Unit]` Validador: los 8 tipos de documento y un valor fuera de la lista (criterio 1)
- [x] 1.2 `[Int]` Registrar con `PPT`, corregir a `FOREIGN_ID`, `XX` → 400 (criterio 1)
- [x] 1.3 `[Int]` Ficha con `phone` y `email` para STAFF y en `null` para VIEWER (criterio 2)
- [x] 1.4 `[Int]` Vincular un acudiente nuevo sin celular con y sin avisos (criterio 3)
- [x] 1.5 `[Int]` 409 `GUARDIAN_PHONE_REQUIRED` al vincular por id y al activar los avisos; nada cambia (criterio 4). Tres pruebas que vinculaban a un adulto sin celular con avisos ahora los apagan (`LinkGuardianTests`, `DeletePersonTests`)
- [x] 1.6 `[Int]` Aislamiento: ficha y PATCH del vínculo de otra academia → 404 (ya cubierto por `Another_academy_is_isolated` de `ChangeGuardianLinkTests` y `Players_of_another_academy_are_not_visible` de `SearchPlayersTests`)
- [x] 1.7 Confirmar que las nuevas fallan; actualizar `docs/test-inventory.md`

## 2. API

- [x] 2.1 `DocumentType` con `Ppt`, `Pep`, `ForeignId` y migración del `check`
- [x] 2.2 `GetPlayerResponse`: `Phone` y `Email` con `PrivateData`
- [x] 2.3 `LinkGuardian`: celular condicional y 409 para el acudiente existente sin celular
- [x] 2.4 `ChangeGuardianLink`: 409 al activar avisos sin celular
- [x] 2.5 Mensaje de `GUARDIAN_PHONE_REQUIRED` en `packages/domain`
- [x] 2.6 Regenerar `apps/api/openapi/v1.json` y `packages/api-client`; todas las pruebas de la API pasan

## 3. Móvil

- [x] 3.1 `DOCUMENT_LABELS` con los 8 tipos
- [x] 3.2 Ficha: «Celular» y «Correo» en «Datos personales» (no VIEWER)
- [x] 3.3 Boceto 8: celular y correo opcionales, validados si tienen valor
- [x] 3.4 Agregar acudiente: celular obligatorio solo con avisos; el 409 en el celular
- [x] 3.5 `pnpm` lint, typecheck y Jest del móvil pasan

## 4. Revisión manual en el celular `[M]`

- [x] 4.1 Criterio 5 con owner, staff y viewer (al final del flujo, con el Product Owner)

## 5. Cierre

- [x] 5.1 Documentación: 5.4 y 5.6 de `data-model.md`, 6.2 de `conventions.md`, nota en HU-06.01
- [x] 5.2 Autorrevisión de aislamiento (8 puntos); historia delicada: pedir revisión del Product Owner en el PR
- [x] 5.3 Marcar la historia como Hecha en la tabla de EP-02
- [x] 5.4 `openspec validate --strict`
