## User story

HU-NN.MM — <!-- title, as in its epic file in docs/backlog/ -->

## Acceptance criteria

<!-- Automated criteria ([Unit], [Arq], [Int], [E2E], [V]) are covered by tests and CI. Check the manual ones here. -->

- [ ] [M] …

## Contract

- [ ] `apps/api/openapi/v1.json` regenerated (or no API change)
- [ ] Errors documented with their `code`

## Close

- [ ] "Impacto en arquitectura / documentación" applied in the affected `docs/` files
- [ ] Story status set to `Hecha` in its epic's table (`docs/backlog/epic-NN-*/README.md`)
- [ ] OpenSpec change archived (`openspec/specs/` updated) and `openspec validate --strict` passes
- [ ] Isolation test added for new tenant endpoints (A cannot read or write B)
- [ ] Design follows 6.1 (`docs/conventions.md`): no new abstractions without a listed reason
- [ ] No secrets, real personal data or `service_role` keys in the diff
