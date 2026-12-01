## User story

HU-x.y — <!-- title, as in docs/specification.md section 7 -->

## Acceptance criteria

<!-- Automated criteria ([Unit], [Arq], [Int], [E2E], [V]) are covered by tests and CI. Check the manual ones here. -->

- [ ] [M] …

## Contract

- [ ] `apps/api/openapi/v1.json` regenerated (or no API change)
- [ ] Errors documented with their `code`

## Close

- [ ] "Impacto en arquitectura / documentación" applied in `docs/specification.md`
- [ ] Story status set to `Hecha` in `docs/specification.md`
- [ ] Isolation test added for new tenant endpoints (A cannot read or write B)
- [ ] No secrets, real personal data or `service_role` keys in the diff
