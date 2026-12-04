## 1. Pruebas primero

- [ ] 1.1 `[Int]` Segundo acudiente: falla antes del código y pasa después
- [ ] 1.2 `[Int]` Vínculo repetido: falla antes del código y pasa después
- [ ] 1.3 `[Int]` Reutilizar al vincular: falla antes del código y pasa después
- [ ] 1.4 `[Int]` VIEWER no vincula: falla antes del código y pasa después
- [ ] 1.5 `[Int]` Aislamiento de vínculos: falla antes del código y pasa después
- [ ] 1.6 `[Int]` Jugador o acudiente inexistente: falla antes del código y pasa después
- [ ] 1.7 `[Unit]` Formatos del acudiente: falla antes del código y pasa después
- [ ] 1.8 `[Int]` Datos del acudiente inválidos: falla antes del código y pasa después
- [ ] 1.9 `[Unit]` SELF no se permite: falla antes del código y pasa después
- [ ] 1.10 `[Int]` Menor o la misma persona: falla antes del código y pasa después
- [ ] 1.11 `[Int]` Avisos: falla antes del código y pasa después
- [ ] 1.12 `[Int]` Estado del jugador: falla antes del código y pasa después
- [ ] 1.13 `[Int]` Vínculos a la vez: falla antes del código y pasa después
- [ ] 1.14 `[Int]` Fallo al vincular: falla antes del código y pasa después
- [ ] 1.15 `[Int]` Historial del vínculo: falla antes del código y pasa después
- [ ] 1.16 `[Int]` Vincular sin sesión: falla antes del código y pasa después

## 2. Código

- [ ] 2.1 Extensión de búsqueda por documento; las pruebas de HU-02.01 siguen pasando
- [ ] 2.2 Slice `LinkGuardian`; pasan todas, incluidas las `[Arq]`

## 3. Cierre

- [ ] 3.1 Revisión propia de los 8 puntos de aislamiento, anotada en el PR, con petición de revisión al Product Owner
- [ ] 3.2 Prueba manual y E2E con Supabase local; después se apaga
- [ ] 3.3 Regenerar `apps/api/openapi/v1.json`; pasa su prueba
- [ ] 3.4 Aplicar los impactos en `docs/`: revisar el diff
- [ ] 3.5 Marcar HU-02.03 como Hecha; nota en `iterations.md`
- [ ] 3.6 `openspec validate --strict`, build, formato y todas las pruebas en verde

## Workflow follow-up

- Archivar el cambio como último commit del PR; en la historia, `Cambio:` pasa a `Spec:`.
