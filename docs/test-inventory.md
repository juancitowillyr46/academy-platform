# 6.3.1 Inventario de pruebas

Lista de cada prueba automatizada del repositorio, para ubicarla por historia y criterio. La estrategia y las marcas están en [6.3](testing.md).

**Cómo se mantiene:** quien crea, renombra o borra una prueba actualiza su fila aquí en el mismo commit, a mano. Una prueba con datos (`[Theory]`) lleva una fila por cada caso, con el nombre que muestra `dotnet test`. Aquí no van resultados: esos los dan cada corrida y el CI.

**Historia y criterio:** los que cita el comentario de la prueba (`// [Int] HU-01.10, criterion 2`); si no cita ninguno, los del comentario o `<summary>` de su clase (en el móvil, del archivo). «—» si no hay cita.

Estado: 915 pruebas al 2026-12-18 (rama de HU-00.13).

## Resumen

| Suite | Proyecto | Marca | Pruebas |
|---|---|---|---:|
| Unitarias | `apps/api/tests/AcademyPlatform.UnitTests` | `[Unit]` | 96 |
| Arquitectura | `apps/api/tests/AcademyPlatform.Architecture.Tests` | `[Arq]` | 66 |
| Integración | `apps/api/tests/AcademyPlatform.Integration.Tests` | `[Int]` | 723 |
| Punta a punta | `apps/api/tests/AcademyPlatform.E2E.Tests` | `[E2E]` | 6 |
| Móvil (Jest) | `apps/mobile/__tests__` | `[Unit]` | 24 |
| **Total** | | | **915** |

## Unitarias

| Área | Clase | Historias | Pruebas |
|---|---|---|---:|
| Billing | ChargeBalanceTests | HU-05.01 | 5 |
| Billing | EnrollmentPlanTests | HU-04.03 | 5 |
| Billing | PackageItemPolicyTests | HU-04.02 | 1 |
| Billing | RegisterPaymentValidatorTests | HU-05.01 | 12 |
| Billing | RemoveChargesValidatorTests | HU-04.09 | 5 |
| Conventions | ControlCharacterTests | HU-00.13 | 5 |
| Conventions | PagedResultTests | — | 2 |
| Conventions | UpperSnakeEnumConverterTests | — | 5 |
| Conventions | ValidatedOptionsTests | — | 2 |
| People | ChangeGuardianLinkValidatorTests | HU-02.04 | 2 |
| People | CorrectPersonValidatorTests | HU-02.10, HU-02.13 | 2 |
| People | LinkGuardianValidatorTests | HU-02.03, HU-02.24 | 5 |
| People | RegisterPlayerValidatorTests | HU-02.01, HU-02.23 | 19 |
| People | UpdatePlayerValidatorTests | HU-02.05, HU-02.12, HU-02.19 | 2 |
| Tenancy | InviteMemberValidatorTests | HU-01.03 | 4 |
| Tenancy | RenameTenantValidatorTests | HU-01.10 | 4 |
| Tenancy | SlugGeneratorTests | HU-01.01 | 5 |
| Tenancy | TaxIdCheckDigitTests | HU-01.07 | 4 |
| Tenancy | TenantSaveChangesInterceptorTests | — | 7 |

| # | Área | Clase | Historia | Criterio | Prueba |
|---:|---|---|---|---|---|
| 1 | Billing | ChargeBalanceTests | HU-05.01 | 5 | `The_status_follows_the_allocations(amount: 120000, paid: 0, status: Pending)` |
| 2 | Billing | ChargeBalanceTests | HU-05.01 | 5 | `The_status_follows_the_allocations(amount: 120000, paid: 60000, status: Partial)` |
| 3 | Billing | ChargeBalanceTests | HU-05.01 | 5 | `The_status_follows_the_allocations(amount: 120000, paid: 119999.99, status: Partial)` |
| 4 | Billing | ChargeBalanceTests | HU-05.01 | 5 | `The_status_follows_the_allocations(amount: 120000, paid: 120000, status: Paid)` |
| 5 | Billing | ChargeBalanceTests | HU-05.01 | 5 | `The_status_follows_the_allocations(amount: 0, paid: 0, status: Paid)` |
| 6 | Billing | EnrollmentPlanTests | HU-04.03 | — | `An_amount_out_of_range_has_no_plan` |
| 7 | Billing | EnrollmentPlanTests | HU-04.03 | 1 | `Prices_are_copied_from_the_package` |
| 8 | Billing | EnrollmentPlanTests | HU-04.03 | 3 | `The_first_charge_is_due_on_the_start_date_or_today(start: "2027-01-01", period: "2027-01", due: "2027-01-10")` |
| 9 | Billing | EnrollmentPlanTests | HU-04.03 | 3 | `The_first_charge_is_due_on_the_start_date_or_today(start: "2027-01-10", period: "2027-01", due: "2027-01-10")` |
| 10 | Billing | EnrollmentPlanTests | HU-04.03 | 3 | `The_first_charge_is_due_on_the_start_date_or_today(start: "2027-02-20", period: "2027-02", due: "2027-02-20")` |
| 11 | Billing | PackageItemPolicyTests | HU-04.02 | 2 | `Promo_months_only_apply_to_monthly_concepts` |
| 12 | Billing | RegisterPaymentValidatorTests | HU-05.01 | 3 | `The_allocations_add_up_to_the_payment(amount: 100000, first: 40000, second: 60000, field: null)` |
| 13 | Billing | RegisterPaymentValidatorTests | HU-05.01 | 3 | `The_allocations_add_up_to_the_payment(amount: 100000, first: 40000, second: 50000, field: "Allocations")` |
| 14 | Billing | RegisterPaymentValidatorTests | HU-05.01 | 3 | `The_allocations_add_up_to_the_payment(amount: 100000, first: 40000, second: 70000, field: "Allocations")` |
| 15 | Billing | RegisterPaymentValidatorTests | HU-05.01 | 3 | `The_allocations_add_up_to_the_payment(amount: 100000, first: 100000, second: 0, field: "Allocations[1].Amount")` |
| 16 | Billing | RegisterPaymentValidatorTests | HU-05.01 | 3 | `The_allocations_add_up_to_the_payment(amount: 100000.005, first: 40000, second: 60000.005, field: "Amount")` |
| 17 | Billing | RegisterPaymentValidatorTests | HU-05.01 | 3 | `The_allocations_add_up_to_the_payment(amount: 0, first: 0, second: 0, field: "Amount")` |
| 18 | Billing | RegisterPaymentValidatorTests | HU-05.01 | 3 | `The_shape_is_checked` |
| 19 | Billing | RegisterPaymentValidatorTests | HU-05.01 | 4 | `The_idempotency_key_is_required(key: null, valid: False)` |
| 20 | Billing | RegisterPaymentValidatorTests | HU-05.01 | 4 | `The_idempotency_key_is_required(key: "", valid: False)` |
| 21 | Billing | RegisterPaymentValidatorTests | HU-05.01 | 4 | `The_idempotency_key_is_required(key: " ", valid: False)` |
| 22 | Billing | RegisterPaymentValidatorTests | HU-05.01 | 4 | `The_idempotency_key_is_required(key: "00000000-0000-0000-0000-000000000001", valid: True)` |
| 23 | Billing | RegisterPaymentValidatorTests | HU-05.01 | 4 | `A_long_idempotency_key_is_rejected` |
| 24 | Billing | RemoveChargesValidatorTests | HU-04.09 | 5 | `The_reason_is_required(text: null, times: 1, valid: False)` |
| 25 | Billing | RemoveChargesValidatorTests | HU-04.09 | 5 | `The_reason_is_required(text: "", times: 1, valid: False)` |
| 26 | Billing | RemoveChargesValidatorTests | HU-04.09 | 5 | `The_reason_is_required(text: " ", times: 3, valid: False)` |
| 27 | Billing | RemoveChargesValidatorTests | HU-04.09 | 5 | `The_reason_is_required(text: "a", times: 201, valid: False)` |
| 28 | Billing | RemoveChargesValidatorTests | HU-04.09 | 5 | `The_reason_is_required(text: "a", times: 200, valid: True)` |
| 29 | Conventions | ControlCharacterTests | HU-00.13 | 5 | `Control_characters_are_rejected(useCase: "create academy", field: "Name")` |
| 30 | Conventions | ControlCharacterTests | HU-00.13 | 5 | `Control_characters_are_rejected(useCase: "register payment", field: "Notes")` |
| 31 | Conventions | ControlCharacterTests | HU-00.13 | 5 | `Control_characters_are_rejected(useCase: "remove charges", field: "Reason")` |
| 32 | Conventions | ControlCharacterTests | HU-00.13 | 5 | `Control_characters_are_rejected(useCase: "rename academy", field: "Name")` |
| 33 | Conventions | ControlCharacterTests | HU-00.13 | 5 | `Control_characters_are_rejected(useCase: "reverse payment", field: "Reason")` |
| 34 | Conventions | PagedResultTests | — | — | `Caps_page_size_at_100_and_computes_total_pages` |
| 35 | Conventions | PagedResultTests | — | — | `Empty_list_has_zero_pages` |
| 36 | Conventions | UpperSnakeEnumConverterTests | — | — | `ApplyUpperSnakeEnums_converts_required_and_optional_enums` |
| 37 | Conventions | UpperSnakeEnumConverterTests | — | — | `Converts_both_ways(value: Active, code: "ACTIVE")` |
| 38 | Conventions | UpperSnakeEnumConverterTests | — | — | `Converts_both_ways(value: NotApplicableYet, code: "NOT_APPLICABLE_YET")` |
| 39 | Conventions | UpperSnakeEnumConverterTests | — | — | `Converts_both_ways(value: PastDue, code: "PAST_DUE")` |
| 40 | Conventions | UpperSnakeEnumConverterTests | — | — | `Unknown_value_gives_a_clear_error` |
| 41 | Conventions | ValidatedOptionsTests | — | — | `Startup_fails_naming_the_missing_section` |
| 42 | Conventions | ValidatedOptionsTests | — | — | `Startup_succeeds_when_the_section_is_present` |
| 43 | People | ChangeGuardianLinkValidatorTests | HU-02.04 | 7 | `Each_field_is_checked` |
| 44 | People | ChangeGuardianLinkValidatorTests | — | — | `Self_is_not_allowed` |
| 45 | People | CorrectPersonValidatorTests | HU-02.10 | 4 | `Each_field_is_checked` |
| 46 | People | CorrectPersonValidatorTests | HU-02.13 | 1 | `Every_document_type_is_accepted` |
| 47 | People | LinkGuardianValidatorTests | — | — | `Each_field_is_checked` |
| 48 | People | LinkGuardianValidatorTests | — | — | `Self_is_not_allowed` |
| 49 | People | LinkGuardianValidatorTests | HU-02.03 | 7 | `Valid_requests` |
| 50 | People | RegisterPlayerValidatorTests | HU-02.01 | 3 | `Birth_date_is_required` |
| 51 | People | RegisterPlayerValidatorTests | — | — | `Birth_date_range(date: "1899-12-31", valid: False)` |
| 52 | People | RegisterPlayerValidatorTests | — | — | `Birth_date_range(date: "2026-12-04", valid: True)` |
| 53 | People | RegisterPlayerValidatorTests | — | — | `Birth_date_range(date: "2026-12-05", valid: False)` |
| 54 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "12 345", valid: False)` |
| 55 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "12", valid: False)` |
| 56 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "12.345", valid: False)` |
| 57 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "123", valid: True)` |
| 58 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "AB12345678901234567X", valid: True)` |
| 59 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "AB12345678901234567XY", valid: False)` |
| 60 | People | RegisterPlayerValidatorTests | — | — | `Only_an_adult_is_their_own_guardian(birthDate: "2008-12-04", adult: True)` |
| 61 | People | RegisterPlayerValidatorTests | — | — | `Only_an_adult_is_their_own_guardian(birthDate: "2008-12-05", adult: False)` |
| 62 | People | RegisterPlayerValidatorTests | HU-02.23 | 2, 3 | `Optional_player_data_is_validated` |
| 63 | People | RegisterPlayerValidatorTests | — | — | `Player_and_guardian_are_different_people(type: Cc, number: "ab1", valid: False)` |
| 64 | People | RegisterPlayerValidatorTests | — | — | `Player_and_guardian_are_different_people(type: Ce, number: "AB1", valid: True)` |
| 65 | People | RegisterPlayerValidatorTests | HU-02.23 | 2 | `Positions_at_registration(primary: Forward, others: [Defender, Defender], field: "Player.OtherPositions")` |
| 66 | People | RegisterPlayerValidatorTests | HU-02.23 | 2 | `Positions_at_registration(primary: Forward, others: [Forward], field: "Player.OtherPositions")` |
| 67 | People | RegisterPlayerValidatorTests | HU-02.23 | 2 | `Positions_at_registration(primary: Forward, others: null, field: null)` |
| 68 | People | RegisterPlayerValidatorTests | HU-02.23 | 2 | `Positions_at_registration(primary: null, others: [Forward], field: "Player.PrimaryPosition")` |
| 69 | People | UpdatePlayerValidatorTests | HU-02.05 | 2 | `Positions_and_foot_are_checked` |
| 70 | People | UpdatePlayerValidatorTests | HU-02.12 | 6 | `The_status_is_required` |
| 71 | Tenancy | InviteMemberValidatorTests | HU-01.03 | 3 | `Only_the_owner_role_is_rejected(role: Admin, valid: True)` |
| 72 | Tenancy | InviteMemberValidatorTests | HU-01.03 | 3 | `Only_the_owner_role_is_rejected(role: Owner, valid: False)` |
| 73 | Tenancy | InviteMemberValidatorTests | HU-01.03 | 3 | `Only_the_owner_role_is_rejected(role: Staff, valid: True)` |
| 74 | Tenancy | InviteMemberValidatorTests | HU-01.03 | 3 | `Only_the_owner_role_is_rejected(role: Viewer, valid: True)` |
| 75 | Tenancy | RenameTenantValidatorTests | — | — | `The_name_has_at_most_100_characters_after_trimming` |
| 76 | Tenancy | RenameTenantValidatorTests | HU-01.10 | 2 | `An_empty_name_is_invalid(name: "   ")` |
| 77 | Tenancy | RenameTenantValidatorTests | HU-01.10 | 2 | `An_empty_name_is_invalid(name: "")` |
| 78 | Tenancy | RenameTenantValidatorTests | HU-01.10 | 2 | `An_empty_name_is_invalid(name: null)` |
| 79 | Tenancy | SlugGeneratorTests | HU-01.01 | 5 | `Generates_the_slug_and_the_next_one_when_taken` |
| 80 | Tenancy | SlugGeneratorTests | HU-01.01 | 5 | `Keeps_40_characters_with_the_suffix_and_cuts_at_a_hyphen` |
| 81 | Tenancy | SlugGeneratorTests | HU-01.01 | 5 | `Name_without_letters_or_numbers_has_no_candidates` |
| 82 | Tenancy | SlugGeneratorTests | HU-01.01 | 5 | `Removes_accents_and_joins_hyphens` |
| 83 | Tenancy | SlugGeneratorTests | HU-01.01 | 5 | `Skips_reserved_slugs` |
| 84 | Tenancy | TaxIdCheckDigitTests | HU-01.07 | 8 | `Check_digit_matches(taxId: "800197268", expected: '4')` |
| 85 | Tenancy | TaxIdCheckDigitTests | HU-01.07 | 8 | `Check_digit_matches(taxId: "900000001", expected: '2')` |
| 86 | Tenancy | TaxIdCheckDigitTests | HU-01.07 | 8 | `Check_digit_matches(taxId: "900000003", expected: '7')` |
| 87 | Tenancy | TaxIdCheckDigitTests | HU-01.07 | 8 | `Check_digit_matches(taxId: "901234567", expected: '7')` |
| 88 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Create_assigns_TenantId_from_context_and_overrides_any_value` |
| 89 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Create_without_tenant_throws` |
| 90 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Modifying_TenantId_throws` |
| 91 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Remove_of_entity_from_another_tenant_throws` |
| 92 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Update_and_remove_of_own_tenant_entity_work` |
| 93 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Update_and_remove_with_foreign_Id_and_own_TenantId_do_not_touch_the_foreign_row` |
| 94 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Update_of_unloaded_entity_from_another_tenant_throws` |
| 95 | People | LinkGuardianValidatorTests | HU-02.24 | Contrato (formato) | `Phone_format_is_checked_when_sent(receivesNotifications: True)` |
| 96 | People | LinkGuardianValidatorTests | HU-02.24 | Contrato (formato) | `Phone_format_is_checked_when_sent(receivesNotifications: False)` |

## Arquitectura

| Área | Clase | Historias | Pruebas |
|---|---|---|---:|
| General | AuditRulesTests | — | 2 |
| General | DependencyRulesTests | — | 8 |
| General | InvitePageScriptRulesTests | HU-01.13 | 10 |
| General | RawSqlRulesTests | — | 20 |
| General | SecretKeyRulesTests | HU-01.12, HU-01.13 | 8 |
| General | SolutionStructureTests | — | 12 |
| General | TenantRulesTests | — | 6 |

| # | Área | Clase | Historia | Criterio | Prueba |
|---:|---|---|---|---|---|
| 1 | General | AuditRulesTests | — | — | `Rule_reports_file_and_line_of_each_audit_log_write` |
| 2 | General | AuditRulesTests | — | — | `Source_does_not_write_audit_logs_outside_the_audit_interceptor` |
| 3 | General | DependencyRulesTests | — | — | `Contracts_referencing_another_Contracts_is_reported` |
| 4 | General | DependencyRulesTests | — | — | `Host_may_reference_everything` |
| 5 | General | DependencyRulesTests | — | — | `Module_referencing_Providers_Supabase_is_reported` |
| 6 | General | DependencyRulesTests | — | — | `Module_referencing_another_module_contracts_is_allowed` |
| 7 | General | DependencyRulesTests | — | — | `Module_referencing_another_module_core_is_reported` |
| 8 | General | DependencyRulesTests | — | — | `Non_host_project_outside_the_allowed_set_is_reported` |
| 9 | General | DependencyRulesTests | — | — | `Shared_Kernel_referencing_any_project_is_reported` |
| 10 | General | DependencyRulesTests | — | — | `Solution_respects_all_dependency_rules` |
| 11 | General | InvitePageScriptRulesTests | — | — | `Rule_reports_each_forbidden_api(line: "document.cookie = 'a=b';")` |
| 12 | General | InvitePageScriptRulesTests | — | — | `Rule_reports_each_forbidden_api(line: "document.write(name);")` |
| 13 | General | InvitePageScriptRulesTests | — | — | `Rule_reports_each_forbidden_api(line: "el.innerHTML = name;")` |
| 14 | General | InvitePageScriptRulesTests | — | — | `Rule_reports_each_forbidden_api(line: "el.insertAdjacentHTML('beforeend', name);")` |
| 15 | General | InvitePageScriptRulesTests | — | — | `Rule_reports_each_forbidden_api(line: "el.outerHTML = name;")` |
| 16 | General | InvitePageScriptRulesTests | — | — | `Rule_reports_each_forbidden_api(line: "eval(code);")` |
| 17 | General | InvitePageScriptRulesTests | — | — | `Rule_reports_each_forbidden_api(line: "localStorage.setItem('t', token);")` |
| 18 | General | InvitePageScriptRulesTests | — | — | `Rule_reports_each_forbidden_api(line: "new Function(code)();")` |
| 19 | General | InvitePageScriptRulesTests | — | — | `Rule_reports_each_forbidden_api(line: "sessionStorage.token = token;")` |
| 20 | General | InvitePageScriptRulesTests | HU-01.13 | 3 | `Invitation_page_script_follows_the_rules` |
| 21 | General | RawSqlRulesTests | — | — | `Rule_ignores_comments_and_regular_queries` |
| 22 | General | RawSqlRulesTests | — | — | `Rule_reports_each_forbidden_pattern(line: "await command.ExecuteNonQueryAsync(ct);")` |
| 23 | General | RawSqlRulesTests | — | — | `Rule_reports_each_forbidden_pattern(line: "await db.Database.ExecuteSqlAsync($\"delete from x"···)` |
| 24 | General | RawSqlRulesTests | — | — | `Rule_reports_each_forbidden_pattern(line: "await db.Set<X>().ExecuteDeleteAsync(ct);")` |
| 25 | General | RawSqlRulesTests | — | — | `Rule_reports_each_forbidden_pattern(line: "await db.Set<X>().ExecuteUpdateAsync(s => s.SetPro"···)` |
| 26 | General | RawSqlRulesTests | — | — | `Rule_reports_each_forbidden_pattern(line: "await using var command = new NpgsqlCommand(sql, c"···)` |
| 27 | General | RawSqlRulesTests | — | — | `Rule_reports_each_forbidden_pattern(line: "await using var connection = new NpgsqlConnection("···)` |
| 28 | General | RawSqlRulesTests | — | — | `Rule_reports_each_forbidden_pattern(line: "await using var reader = await command.ExecuteRead"···)` |
| 29 | General | RawSqlRulesTests | — | — | `Rule_reports_each_forbidden_pattern(line: "await using var source = NpgsqlDataSource.Create(c"···)` |
| 30 | General | RawSqlRulesTests | — | — | `Rule_reports_each_forbidden_pattern(line: "command.ExecuteNonQuery();")` |
| 31 | General | RawSqlRulesTests | — | — | `Rule_reports_each_forbidden_pattern(line: "db.Database.ExecuteSqlRaw(\"delete from x\");")` |
| 32 | General | RawSqlRulesTests | — | — | `Rule_reports_each_forbidden_pattern(line: "db.Database.SqlQuery<int>($\"select 1\");")` |
| 33 | General | RawSqlRulesTests | — | — | `Rule_reports_each_forbidden_pattern(line: "db.Set<X>().ExecuteUpdate(s => s.SetProperty(x => "···)` |
| 34 | General | RawSqlRulesTests | — | — | `Rule_reports_each_forbidden_pattern(line: "db.Set<X>().FromSql($\"select * from x\");")` |
| 35 | General | RawSqlRulesTests | — | — | `Rule_reports_each_forbidden_pattern(line: "db.Set<X>().FromSqlRaw(\"select * from x\");")` |
| 36 | General | RawSqlRulesTests | — | — | `Rule_reports_each_forbidden_pattern(line: "db.Set<X>().Where(x => x.Id == id).ExecuteDelete()"···)` |
| 37 | General | RawSqlRulesTests | — | — | `Rule_reports_each_forbidden_pattern(line: "using var command = connection.CreateCommand();")` |
| 38 | General | RawSqlRulesTests | — | — | `Rule_reports_each_forbidden_pattern(line: "var connection = db.Database.GetDbConnection();")` |
| 39 | General | RawSqlRulesTests | — | — | `Rule_reports_each_forbidden_pattern(line: "var n = await command.ExecuteScalarAsync(ct);")` |
| 40 | General | RawSqlRulesTests | — | — | `Source_has_no_bulk_operations_or_raw_sql_outside_the_allowed_files` |
| 41 | General | SecretKeyRulesTests | — | — | `Rule_reports_each_reference(line: "// uses the service_role key")` |
| 42 | General | SecretKeyRulesTests | — | — | `Rule_reports_each_reference(line: "\"Key\": \"sb_secret_abc\"")` |
| 43 | General | SecretKeyRulesTests | — | — | `Rule_reports_each_reference(line: "\"SecretKey\": \"x\"")` |
| 44 | General | SecretKeyRulesTests | — | — | `Rule_reports_each_reference(line: "string key = options.SecretKey;")` |
| 45 | General | SecretKeyRulesTests | HU-01.12 | 8 | `Secret_key_is_used_only_by_the_accounts_adapter` |
| 46 | General | SecretKeyRulesTests | HU-01.13 | 3 | `Rule_checks_the_page_files(file: "app.css", line: "/* service_role */")` |
| 47 | General | SecretKeyRulesTests | HU-01.13 | 3 | `Rule_checks_the_page_files(file: "app.js", line: "const key = 'sb_secret_abc';")` |
| 48 | General | SecretKeyRulesTests | HU-01.13 | 3 | `Rule_checks_the_page_files(file: "index.html", line: "<meta name=\"key\" content=\"sb_secret_abc\">")` |
| 49 | General | SolutionStructureTests | — | — | `Expected_projects_exist_and_are_in_the_solution` |
| 50 | General | SolutionStructureTests | — | — | `Required_file_exists(relativePath: ".claude/agents/story-developer.md")` |
| 51 | General | SolutionStructureTests | — | — | `Required_file_exists(relativePath: ".claude/agents/tenant-isolation-reviewer.md")` |
| 52 | General | SolutionStructureTests | — | — | `Required_file_exists(relativePath: ".editorconfig")` |
| 53 | General | SolutionStructureTests | — | — | `Required_file_exists(relativePath: ".github/workflows/api.yml")` |
| 54 | General | SolutionStructureTests | — | — | `Required_file_exists(relativePath: "CLAUDE.md")` |
| 55 | General | SolutionStructureTests | — | — | `Required_file_exists(relativePath: "README.md")` |
| 56 | General | SolutionStructureTests | — | — | `Required_file_exists(relativePath: "apps/api/CLAUDE.md")` |
| 57 | General | SolutionStructureTests | — | — | `Required_file_exists(relativePath: "apps/api/Directory.Build.props")` |
| 58 | General | SolutionStructureTests | — | — | `Required_file_exists(relativePath: "apps/api/Directory.Packages.props")` |
| 59 | General | SolutionStructureTests | — | — | `Required_file_exists(relativePath: "docs/README.md")` |
| 60 | General | SolutionStructureTests | — | — | `Required_file_exists(relativePath: "global.json")` |
| 61 | General | TenantRulesTests | — | — | `Audit_interceptor_is_exempt_only_from_the_TenantId_assignment_rule` |
| 62 | General | TenantRulesTests | — | — | `Rule_allows_only_SoftDelete_in_IgnoreQueryFilters` |
| 63 | General | TenantRulesTests | — | — | `Rule_detects_CurrentValue_and_OriginalValue_assignments` |
| 64 | General | TenantRulesTests | — | — | `Rule_exceptions_match_the_full_relative_path` |
| 65 | General | TenantRulesTests | — | — | `Rule_reports_file_and_line_of_each_forbidden_pattern` |
| 66 | General | TenantRulesTests | — | — | `Source_does_not_bypass_tenant_isolation` |

## Integración

| Área | Clase | Historias | Pruebas |
|---|---|---|---:|
| Billing | BillingConceptTests | HU-04.01 | 12 |
| Billing | ChargeQueriesTests | HU-05.02, HU-05.03 | 15 |
| Billing | EnrollmentPackageTests | HU-04.01, HU-04.02 | 22 |
| Billing | EnrollmentTests | HU-04.03, HU-04.09, HU-04.10, HU-04.11, HU-04.12, HU-00.13 | 31 |
| Billing | PaymentTests | HU-05.01, HU-05.04, HU-02.11 | 16 |
| Conventions | EnumCheckVerifierTests | — | 2 |
| Conventions | HostConventionsTests | — | 1 |
| Conventions | JsonConventionsTests | — | 1 |
| Conventions | ProblemDetailsTests | — | 6 |
| OpenApi | OpenApiContractTests | — | 1 |
| OpenApi | OpenApiDocsTests | HU-00.03, HU-00.07 | 4 |
| People | ChangeGuardianLinkTests | HU-02.04, HU-02.13 | 19 |
| People | CheckGuardianPhoneTests | HU-02.24 | 9 |
| People | CheckPlayerDocumentTests | HU-02.25 | 10 |
| People | ConsentTests | HU-02.02 | 26 |
| People | CorrectPersonTests | HU-02.10, HU-02.13, HU-02.24 | 23 |
| People | DeletePersonTests | HU-02.03, HU-02.11 | 20 |
| People | FindPersonByDocumentTests | HU-04.12, HU-02.24 | 10 |
| People | GenderAndLeagueCardTests | HU-02.20 | 5 |
| People | LinkGuardianTests | HU-02.03, HU-02.13, HU-04.12, HU-02.24 | 35 |
| People | RegisterPlayerTests | HU-02.01, HU-02.18, HU-02.23, HU-02.24, HU-02.25, HU-00.13 | 48 |
| People | PlayerPositionsTests | HU-02.05 | 14 |
| People | SearchGuardiansTests | HU-02.14 | 20 |
| People | SearchPlayersTests | HU-02.08, HU-02.13, HU-02.14, HU-02.15, HU-02.16, HU-02.19, HU-02.21, HU-05.02 | 33 |
| People | UnlinkGuardianTests | HU-02.09 | 14 |
| People | UpdatePlayerTests | HU-02.12, HU-02.19 | 14 |
| Plataforma | AppApiRoleTests | — | 1 |
| Plataforma | AuditAndSoftDeleteTests | HU-00.10, HU-04.05 | 19 |
| Plataforma | AuthenticationTests | — | 7 |
| Plataforma | ConnectionStringGuardTests | HU-00.05, HU-00.06 | 12 |
| Plataforma | CoreSchemaTests | — | 5 |
| Plataforma | DatabaseHealthTests | — | 2 |
| Plataforma | DatabasePrivilegesTests | HU-00.10, HU-01.10, HU-02.05, HU-02.09, HU-04.02 | 10 |
| Plataforma | RlsPolicyTests | HU-00.04, HU-00.05 | 8 |
| Plataforma | SeedTests | — | 1 |
| Plataforma | SimultaneousRequestsTests | HU-00.13 | 7 |
| Plataforma | TenantEntitiesAuditTests | HU-00.10 | 8 |
| Tenancy | AcceptInvitationTests | HU-01.04 | 20 |
| Tenancy | CreateTenantTests | HU-01.01 | 26 |
| Tenancy | InvitationTests | HU-01.03, HU-01.13 | 21 |
| Tenancy | InvitePageTests | HU-01.13 | 10 |
| Tenancy | JoinWithInvitationTests | HU-01.12 | 20 |
| Tenancy | LegalProfileTests | HU-01.07 | 37 |
| Tenancy | ListMyTenantsTests | HU-01.02 | 12 |
| Tenancy | MemberTests | HU-01.05 | 24 |
| Tenancy | RenameTenantTests | HU-01.10, HU-00.13 | 25 |
| Tenancy | RevokeInvitationTests | HU-01.06 | 13 |
| Tenancy | SendOwnerInvitationTests | HU-01.09 | 15 |
| Tenancy | TenantIsolationTests | — | 9 |

| # | Área | Clase | Historia | Criterio | Prueba |
|---:|---|---|---|---|---|
| 1 | Billing | BillingConceptTests | HU-04.01 | 8 | `A_price_with_cents_is_rejected` |
| 2 | Billing | BillingConceptTests | HU-04.01 | 2 | `A_repeated_name_gets_another_code` |
| 3 | Billing | BillingConceptTests | HU-04.01 | 5 | `An_unused_concept_is_deleted` |
| 4 | Billing | BillingConceptTests | HU-04.01 | — | `Another_academy_is_isolated` |
| 5 | Billing | BillingConceptTests | HU-04.01 | 1 | `Creates_an_active_concept_with_its_code(role: "ADMIN")` |
| 6 | Billing | BillingConceptTests | HU-04.01 | 1 | `Creates_an_active_concept_with_its_code(role: "OWNER")` |
| 7 | Billing | BillingConceptTests | HU-04.01 | — | `Invalid_data_is_rejected(json: "{\"name\":\" \",\"category\":\"OTHER\",\"billingPe"···, field: "name")` |
| 8 | Billing | BillingConceptTests | HU-04.01 | — | `Invalid_data_is_rejected(json: "{\"name\":\"Uniforme\",\"billingPeriod\":\"ONCE\","···, field: "category")` |
| 9 | Billing | BillingConceptTests | HU-04.01 | — | `Invalid_data_is_rejected(json: "{\"name\":\"Uniforme\",\"category\":\"OTHER\",\"bi"···, field: "defaultPrice")` |
| 10 | Billing | BillingConceptTests | HU-04.01 | — | `Invalid_data_is_rejected(json: "{\"name\":\"Uniforme\",\"category\":\"OTHER\",\"bi"···, field: null)` |
| 11 | Billing | BillingConceptTests | HU-04.01 | 6 | `Other_roles_cannot_manage_them(role: "STAFF", list: OK, visible: 1)` |
| 12 | Billing | BillingConceptTests | HU-04.01 | 6 | `Other_roles_cannot_manage_them(role: "VIEWER", list: Forbidden, visible: 0)` |
| 13 | Billing | ChargeQueriesTests | HU-05.02 | 1 | `Charges_are_listed_with_their_balance` |
| 14 | Billing | ChargeQueriesTests | HU-05.02 | — | `Invalid_filters_are_rejected(path: "charges?playerId={0}&guardianId={0}")` |
| 15 | Billing | ChargeQueriesTests | HU-05.02 | — | `Invalid_filters_are_rejected(path: "charges?status=OTHER")` |
| 16 | Billing | ChargeQueriesTests | HU-05.02 | — | `Invalid_filters_are_rejected(path: "payments/summary")` |
| 17 | Billing | ChargeQueriesTests | HU-05.02 | — | `Invalid_filters_are_rejected(path: "payments?playerId={0}&guardianId={0}")` |
| 18 | Billing | ChargeQueriesTests | HU-05.02 | 4 | `Overdue_guardians_go_from_the_one_who_owes_most` |
| 19 | Billing | ChargeQueriesTests | HU-05.02 | 2 | `Overdue_uses_the_date_of_the_academy` |
| 20 | Billing | ChargeQueriesTests | HU-05.02 | 5 | `Payments_are_listed_by_day` |
| 21 | Billing | ChargeQueriesTests | HU-05.02 | 6 | `Payments_of_a_player_show_what_was_applied_to_them` |
| 22 | Billing | ChargeQueriesTests | HU-05.02 | 3 | `The_player_file_and_the_academy_show_what_is_owed` |
| 23 | Billing | ChargeQueriesTests | HU-05.02 | 7 | `Viewers_and_other_academies_see_nothing` |
| 24 | Billing | EnrollmentPackageTests | HU-04.01 | 3, 4 | `A_concept_in_a_package_is_protected` |
| 25 | Billing | EnrollmentPackageTests | HU-04.02 | 4 | `A_deactivated_package_is_not_available` |
| 26 | Billing | EnrollmentPackageTests | HU-04.02 | — | `A_package_is_replaced_and_deleted` |
| 27 | Billing | EnrollmentPackageTests | HU-04.02 | 6 | `A_package_with_a_deactivated_concept_is_not_available` |
| 28 | Billing | EnrollmentPackageTests | HU-04.02 | 9 | `A_price_with_cents_is_rejected` |
| 29 | Billing | EnrollmentPackageTests | HU-04.02 | — | `Another_academy_is_isolated` |
| 30 | Billing | EnrollmentPackageTests | HU-04.02 | 1 | `Creates_an_active_package(role: "ADMIN")` |
| 31 | Billing | EnrollmentPackageTests | HU-04.02 | 1 | `Creates_an_active_package(role: "OWNER")` |
| 32 | Billing | EnrollmentPackageTests | HU-04.02 | — | `Invalid_data_is_rejected(json: "{\"name\":\" \",\"items\":[{\"conceptId\":\"MONTHL"···, field: "name")` |
| 33 | Billing | EnrollmentPackageTests | HU-04.02 | — | `Invalid_data_is_rejected(json: "{\"name\":\"P\",\"items\":[]}", field: "items")` |
| 34 | Billing | EnrollmentPackageTests | HU-04.02 | — | `Invalid_data_is_rejected(json: "{\"name\":\"P\",\"items\":[{\"conceptId\":\"019200"···, field: "items[0].conceptId")` |
| 35 | Billing | EnrollmentPackageTests | HU-04.02 | — | `Invalid_data_is_rejected(json: "{\"name\":\"P\",\"items\":[{\"conceptId\":\"MONTHL"···, field: "items")` |
| 36 | Billing | EnrollmentPackageTests | HU-04.02 | — | `Invalid_data_is_rejected(json: "{\"name\":\"P\",\"items\":[{\"conceptId\":\"MONTHL"···, field: "items[0].price")` |
| 37 | Billing | EnrollmentPackageTests | HU-04.02 | — | `Invalid_data_is_rejected(json: "{\"name\":\"P\",\"items\":[{\"conceptId\":\"MONTHL"···, field: "items[0].price")` |
| 38 | Billing | EnrollmentPackageTests | HU-04.02 | — | `Invalid_data_is_rejected(json: "{\"name\":\"P\",\"items\":[{\"conceptId\":\"MONTHL"···, field: "items[0].promoMonths")` |
| 39 | Billing | EnrollmentPackageTests | HU-04.02 | — | `Invalid_data_is_rejected(json: "{\"name\":\"P\",\"items\":[{\"conceptId\":\"MONTHL"···, field: "items[0].quantity")` |
| 40 | Billing | EnrollmentPackageTests | HU-04.02 | — | `Invalid_data_is_rejected(json: "{\"name\":\"P\",\"items\":[{\"conceptId\":\"ONCE\""···, field: "items[0].promoMonths")` |
| 41 | Billing | EnrollmentPackageTests | HU-04.02 | — | `Invalid_data_is_rejected(json: "{\"name\":\"P\",\"validFrom\":\"2027-02-01\",\"val"···, field: "validTo")` |
| 42 | Billing | EnrollmentPackageTests | HU-04.02 | 3 | `Only_packages_in_their_dates_are_available` |
| 43 | Billing | EnrollmentPackageTests | HU-04.02 | 7 | `Other_roles_cannot_manage_them(role: "STAFF", list: OK, visible: 1)` |
| 44 | Billing | EnrollmentPackageTests | HU-04.02 | 7 | `Other_roles_cannot_manage_them(role: "VIEWER", list: Forbidden, visible: 0)` |
| 45 | Billing | EnrollmentPackageTests | HU-04.02 | 5 | `The_list_brings_the_items` |
| 46 | Billing | EnrollmentTests | HU-04.03 | — | `A_charge_is_not_rewritten_nor_deleted` |
| 47 | Billing | EnrollmentTests | HU-04.03 | 12 | `A_charged_concept_is_protected` |
| 48 | Billing | EnrollmentTests | HU-04.03 | 8 | `A_player_has_one_enrollment` |
| 49 | Billing | EnrollmentTests | HU-04.03 | 7 | `A_player_who_is_not_active_is_rejected(status: "GRADUATED")` |
| 50 | Billing | EnrollmentTests | HU-04.03 | 7 | `A_player_who_is_not_active_is_rejected(status: "INACTIVE")` |
| 51 | Billing | EnrollmentTests | HU-04.03 | 11 | `A_responsible_guardian_is_kept_when_their_last_player_is_deleted` |
| 52 | Billing | EnrollmentTests | HU-04.11 | 3 | `A_failed_enrollment_registers_nobody` |
| 53 | Billing | EnrollmentTests | HU-04.03 | 3 | `A_wrong_date_or_day_is_rejected(days: -1, billingDay: 5, field: "startDate")` |
| 54 | Billing | EnrollmentTests | HU-04.03 | 3 | `A_wrong_date_or_day_is_rejected(days: 0, billingDay: 0, field: "billingDay")` |
| 55 | Billing | EnrollmentTests | HU-04.03 | 3 | `A_wrong_date_or_day_is_rejected(days: 0, billingDay: 29, field: "billingDay")` |
| 56 | Billing | EnrollmentTests | HU-04.03 | 3 | `A_wrong_date_or_day_is_rejected(days: 90, billingDay: 5, field: "startDate")` |
| 57 | Billing | EnrollmentTests | HU-04.03 | 9 | `An_unavailable_choice_is_rejected` |
| 58 | Billing | EnrollmentTests | HU-04.03 | 14 | `Another_academy_is_isolated` |
| 59 | Billing | EnrollmentTests | HU-04.03 | 6 | `Charges_can_be_assigned_later` |
| 60 | Billing | EnrollmentTests | HU-04.03 | 4, 10 | `Charges_keep_their_prices_and_responsible` |
| 61 | Billing | EnrollmentTests | HU-04.03 | 1, 13 | `Enrolls_with_a_package` |
| 62 | Billing | EnrollmentTests | HU-04.03 | 2, 3, 5 | `Enrolls_with_loose_concepts` |
| 63 | Billing | EnrollmentTests | HU-04.09 | 5, 6, 7 | `Only_owners_and_admins_of_the_academy_remove_charges` |
| 64 | Billing | EnrollmentTests | HU-04.10 | 6 | `Only_who_charges_filters_players_without_charges` |
| 65 | Billing | EnrollmentTests | HU-04.09 | 2 | `Paid_charges_are_not_removed(status: "PAID", free: False)` |
| 66 | Billing | EnrollmentTests | HU-04.09 | 2 | `Paid_charges_are_not_removed(status: "PAID", free: True)` |
| 67 | Billing | EnrollmentTests | HU-04.09 | 2 | `Paid_charges_are_not_removed(status: "PARTIAL", free: False)` |
| 68 | Billing | EnrollmentTests | HU-04.03 | 11 | `Players_and_guardians_with_charges_are_not_deleted` |
| 69 | Billing | EnrollmentTests | HU-04.10 | 6 | `Players_without_charges_are_filtered` |
| 70 | Billing | EnrollmentTests | HU-04.11 | 1 | `Registration_enrolls_the_player` |
| 71 | Billing | EnrollmentTests | HU-04.11 | 2 | `Registration_without_enrollment_data_still_enrolls` |
| 72 | Billing | EnrollmentTests | HU-04.09 | 1, 4, 8 | `Removes_the_charges_and_assigns_others` |
| 73 | Billing | EnrollmentTests | HU-04.11 | 4 | `The_migration_enrolls_the_active_players` |
| 74 | Billing | EnrollmentTests | HU-04.09 | 3 | `There_must_be_charges_to_remove` |
| 75 | Billing | EnrollmentTests | HU-04.12 | 1 | `The_enrollment_names_its_concepts` |
| 76 | Billing | EnrollmentTests | HU-04.03 | 13 | `Viewers_see_no_enrollment` |
| 77 | Billing | PaymentTests | HU-05.01 | 10 | `A_guardian_who_paid_is_not_deleted` |
| 78 | Billing | PaymentTests | HU-05.01 | 1, 8 | `A_payment_covers_charges_of_siblings` |
| 79 | Billing | PaymentTests | HU-05.04 | 3 | `A_payment_is_reversed_once_and_with_a_reason` |
| 80 | Billing | PaymentTests | HU-02.11 | 15 | `A_player_with_a_reversed_payment_is_not_deleted` |
| 81 | Billing | PaymentTests | HU-05.04 | 4 | `A_reversal_and_a_payment_at_once_keep_the_balance` |
| 82 | Billing | PaymentTests | HU-05.01 | 3 | `Allocations_follow_the_balance` |
| 83 | Billing | PaymentTests | HU-05.01 | 11 | `Another_academy_is_isolated` |
| 84 | Billing | PaymentTests | HU-05.04 | 1, 2 | `Charges_of_a_reversed_payment_can_be_removed` |
| 85 | Billing | PaymentTests | HU-05.01 | 2 | `Only_a_linked_guardian_pays` |
| 86 | Billing | PaymentTests | HU-05.04 | 5 | `Only_owners_and_admins_of_the_academy_reverse` |
| 87 | Billing | PaymentTests | HU-05.01 | 6 | `Payments_at_once_never_overpay` |
| 88 | Billing | PaymentTests | HU-05.01 | 7 | `Receipt_numbers_are_consecutive_per_academy` |
| 89 | Billing | PaymentTests | HU-05.04 | 1, 2 | `Reversing_a_payment_restores_its_charges` |
| 90 | Billing | PaymentTests | HU-05.01 | 9 | `Staff_registers_and_viewers_do_not` |
| 91 | Billing | PaymentTests | HU-05.01 | 8 | `The_payment_keeps_what_the_receipt_shows` |
| 92 | Billing | PaymentTests | HU-05.01 | 4 | `The_same_key_registers_one_payment` |
| 93 | Conventions | EnumCheckVerifierTests | — | — | `Differences_name_the_enum_column_and_value` |
| 94 | Conventions | EnumCheckVerifierTests | — | — | `Matching_enum_and_check_have_no_differences` |
| 95 | Conventions | HostConventionsTests | — | — | `The_real_host_answers_unknown_routes_with_problem_details` |
| 96 | Conventions | JsonConventionsTests | — | — | `Json_uses_camel_case_upper_snake_enums_iso_dates_and_string_ids` |
| 97 | Conventions | ProblemDetailsTests | — | — | `Business_error_is_translated_by_ToProblem` |
| 98 | Conventions | ProblemDetailsTests | — | — | `Exception_gives_500_without_stack_trace_or_sql` |
| 99 | Conventions | ProblemDetailsTests | — | — | `Invalid_data_gives_400_validation_error_with_errors_per_field` |
| 100 | Conventions | ProblemDetailsTests | — | — | `Malformed_json_gives_400_validation_error` |
| 101 | Conventions | ProblemDetailsTests | — | — | `Method_not_allowed_gives_405_problem` |
| 102 | Conventions | ProblemDetailsTests | — | — | `Unknown_route_gives_404_problem` |
| 103 | OpenApi | OpenApiContractTests | — | — | `Versioned_contract_matches_the_generated_document` |
| 104 | OpenApi | OpenApiDocsTests | — | — | `Document_declares_bearer_applies_it_to_protected_endpoints_and_documents_problem_details` |
| 105 | OpenApi | OpenApiDocsTests | — | — | `Documentation_is_not_exposed_in_production(path: "/openapi/v1.json")` |
| 106 | OpenApi | OpenApiDocsTests | — | — | `Documentation_is_not_exposed_in_production(path: "/scalar")` |
| 107 | OpenApi | OpenApiDocsTests | HU-00.03, HU-00.07 | 2 | `Dev_me_is_documented_as_protected_with_bearer_and_401_problem_details` |
| 108 | People | ChangeGuardianLinkTests | HU-02.04 | — | `A_failure_changes_nothing` |
| 109 | People | ChangeGuardianLinkTests | HU-02.04 | — | `A_known_minor_is_not_made_primary` |
| 110 | People | ChangeGuardianLinkTests | HU-02.04 | — | `A_session_is_required` |
| 111 | People | ChangeGuardianLinkTests | HU-02.04 | — | `An_unknown_link_is_not_found` |
| 112 | People | ChangeGuardianLinkTests | HU-02.04 | — | `An_unknown_relationship_is_rejected` |
| 113 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Another_academy_is_isolated` |
| 114 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Changes_only_the_data_sent` |
| 115 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Changes_the_primary(role: "ADMIN")` |
| 116 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Changes_the_primary(role: "OWNER")` |
| 117 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Invalid_data(json: "{\"isPrimary\":false}", field: "isPrimary")` |
| 118 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Invalid_data(json: "{\"relationship\":\"SELF\"}", field: "relationship")` |
| 119 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Invalid_data(json: "{}", field: "body")` |
| 120 | People | ChangeGuardianLinkTests | HU-02.13 | 4 | `Notifications_need_the_guardian_phone` |
| 121 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Other_roles_cannot_change(role: "STAFF")` |
| 122 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Other_roles_cannot_change(role: "VIEWER")` |
| 123 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Self_is_not_removed` |
| 124 | People | ChangeGuardianLinkTests | HU-02.04 | — | `The_audit_log_says_which_links_changed` |
| 125 | People | ChangeGuardianLinkTests | HU-02.04 | — | `The_current_primary_changes_nothing` |
| 126 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Two_changes_at_once_keep_one_primary` |
| 127 | People | ConsentTests | HU-02.02 | — | `A_session_is_required` |
| 128 | People | ConsentTests | HU-02.02 | — | `Adults_authorize_for_themselves_and_minors_never_do` |
| 129 | People | ConsentTests | HU-02.02 | — | `An_active_consent_is_not_repeated` |
| 130 | People | ConsentTests | HU-02.02 | — | `An_unlinked_guardian_cannot_authorize` |
| 131 | People | ConsentTests | HU-02.02 | — | `Another_academy_is_isolated` |
| 132 | People | ConsentTests | HU-02.02 | — | `Changes_are_audited` |
| 133 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "channel", value: null)` |
| 134 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "grantedByPersonId", value: null)` |
| 135 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "policyVersion", value: "1 0")` |
| 136 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "policyVersion", value: "123456789012345678901")` |
| 137 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "policyVersion", value: null)` |
| 138 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "purpose", value: "HEALTH")` |
| 139 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "purpose", value: null)` |
| 140 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "subjectPersonId", value: null)` |
| 141 | People | ConsentTests | HU-02.02 | — | `Permissions` |
| 142 | People | ConsentTests | HU-02.02 | — | `Registers_the_consent_of_a_linked_guardian(role: "ADMIN", purpose: "IMAGES", channel: "PAPER")` |
| 143 | People | ConsentTests | HU-02.02 | — | `Registers_the_consent_of_a_linked_guardian(role: "OWNER", purpose: "GENERAL", channel: "APP")` |
| 144 | People | ConsentTests | HU-02.02 | — | `Registers_the_consent_of_a_linked_guardian(role: "STAFF", purpose: "GENERAL", channel: "WHATSAPP")` |
| 145 | People | ConsentTests | HU-02.02 | — | `Revoked_consents_can_be_granted_again_and_the_list_shows_both` |
| 146 | People | ConsentTests | HU-02.02 | — | `Revokes_once_without_deleting(role: "ADMIN")` |
| 147 | People | ConsentTests | HU-02.02 | — | `Revokes_once_without_deleting(role: "OWNER")` |
| 148 | People | ConsentTests | HU-02.02 | — | `Saved_consents_are_immutable` |
| 149 | People | ConsentTests | HU-02.02 | — | `The_list_needs_a_person` |
| 150 | People | ConsentTests | HU-02.02 | — | `The_same_consent_at_once` |
| 151 | People | ConsentTests | HU-02.02 | — | `Two_revocations_at_once` |
| 152 | People | ConsentTests | HU-02.02 | — | `Unknown_people_and_consents_are_not_found` |
| 153 | People | CorrectPersonTests | HU-02.10 | 11 | `A_birth_date_is_not_after_the_joined_date` |
| 154 | People | CorrectPersonTests | HU-02.10 | — | `A_document_belongs_to_one_person` |
| 155 | People | CorrectPersonTests | HU-02.10 | — | `A_failure_changes_nothing` |
| 156 | People | CorrectPersonTests | HU-02.10 | — | `A_session_is_required` |
| 157 | People | CorrectPersonTests | HU-02.10 | — | `Another_academy_is_isolated` |
| 158 | People | CorrectPersonTests | HU-02.10 | — | `Corrects_the_data_sent(role: "ADMIN")` |
| 159 | People | CorrectPersonTests | HU-02.10 | — | `Corrects_the_data_sent(role: "OWNER")` |
| 160 | People | CorrectPersonTests | HU-02.10 | — | `Guardians_and_grantors_stay_adults` |
| 161 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"birthDate\":\"1899-12-31\"}", field: "birthDate")` |
| 162 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"birthDate\":\"2999-01-01\"}", field: "birthDate")` |
| 163 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"documentNumber\":\"1.088\"}", field: "documentNumber")` |
| 164 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"email\":\"correo\"}", field: "email")` |
| 165 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"firstName\":\"\"}", field: "firstName")` |
| 166 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"lastName\":\"Pérez\\u0000\"}", field: "lastName")` |
| 167 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"phone\":\"3101234567\"}", field: "phone")` |
| 168 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{}", field: "body")` |
| 169 | People | CorrectPersonTests | HU-02.13 | 1 | `Migrant_documents_are_accepted` |
| 170 | People | CorrectPersonTests | HU-02.10 | — | `Only_players_and_guardians_are_found` |
| 171 | People | CorrectPersonTests | HU-02.10 | — | `Other_roles_cannot_correct(role: "STAFF")` |
| 172 | People | CorrectPersonTests | HU-02.10 | — | `Other_roles_cannot_correct(role: "VIEWER")` |
| 173 | People | CorrectPersonTests | HU-02.10 | — | `The_audit_log_hides_personal_data` |
| 174 | People | CorrectPersonTests | HU-02.10 | — | `Two_corrections_at_once_keep_both_fields` |
| 175 | People | DeletePersonTests | HU-02.11 | — | `A_deleted_document_can_be_registered_again` |
| 176 | People | DeletePersonTests | HU-02.03 | 10 | `A_deleted_guardian_document_can_be_linked_again` |
| 177 | People | DeletePersonTests | HU-02.11 | — | `A_failure_changes_nothing` |
| 178 | People | DeletePersonTests | HU-02.11 | — | `A_guardian_in_use_is_not_deleted` |
| 179 | People | DeletePersonTests | HU-02.11 | — | `A_person_with_the_other_role_is_not_deleted` |
| 180 | People | DeletePersonTests | HU-02.11 | — | `A_session_is_required` |
| 181 | People | DeletePersonTests | HU-02.11 | — | `Active_consents_block_deleting_a_player` |
| 182 | People | DeletePersonTests | HU-02.11 | — | `Another_academy_is_isolated` |
| 183 | People | DeletePersonTests | HU-02.11 | — | `Deletes_a_guardian_without_players(role: "ADMIN")` |
| 184 | People | DeletePersonTests | HU-02.11 | — | `Deletes_a_guardian_without_players(role: "OWNER")` |
| 185 | People | DeletePersonTests | HU-02.11 | — | `Deletes_a_player(role: "ADMIN")` |
| 186 | People | DeletePersonTests | HU-02.11 | — | `Deletes_a_player(role: "OWNER")` |
| 187 | People | DeletePersonTests | HU-02.11 | — | `Deleting_and_consenting_at_once_leave_no_consent_of_a_deleted_player` |
| 188 | People | DeletePersonTests | HU-02.11 | — | `Deleting_and_linking_a_guardian_at_once_leave_no_link_to_a_deleted_person` |
| 189 | People | DeletePersonTests | HU-02.11 | — | `Deleting_and_linking_a_player_at_once_leave_no_link_to_a_deleted_person` |
| 190 | People | DeletePersonTests | HU-02.11 | — | `Guardians_left_without_players_are_deleted_with_the_player` |
| 191 | People | DeletePersonTests | HU-02.11 | — | `Missing_or_deleted_people_are_not_found` |
| 192 | People | DeletePersonTests | HU-02.11 | — | `Other_roles_cannot_delete(role: "STAFF")` |
| 193 | People | DeletePersonTests | HU-02.11 | — | `Other_roles_cannot_delete(role: "VIEWER")` |
| 194 | People | DeletePersonTests | HU-02.11 | — | `The_audit_log_keeps_who_and_when_without_personal_data` |
| 195 | People | FindPersonByDocumentTests | HU-04.12 | 3 | `Another_academy_is_isolated` |
| 196 | People | FindPersonByDocumentTests | HU-04.12 | 3 | `Finds_adults_by_document(role: "ADMIN")` |
| 197 | People | FindPersonByDocumentTests | HU-04.12 | 3 | `Finds_adults_by_document(role: "OWNER")` |
| 198 | People | FindPersonByDocumentTests | HU-04.12 | 3 | `Finds_adults_by_document(role: "STAFF")` |
| 199 | People | FindPersonByDocumentTests | HU-04.12 | — | `Invalid_or_forbidden_lookups(role: "STAFF", query: "documentNumber=42123456", status: BadRequest, code: "VALIDATION_ERROR")` |
| 200 | People | FindPersonByDocumentTests | HU-04.12 | — | `Invalid_or_forbidden_lookups(role: "STAFF", query: "documentType=CC&documentNumber=%00", status: BadRequest, code: "VALIDATION_ERROR")` |
| 201 | People | FindPersonByDocumentTests | HU-04.12 | — | `Invalid_or_forbidden_lookups(role: "STAFF", query: "documentType=XX&documentNumber=42123456", status: BadRequest, code: "VALIDATION_ERROR")` |
| 202 | People | FindPersonByDocumentTests | HU-04.12 | — | `Invalid_or_forbidden_lookups(role: "VIEWER", query: "documentType=CC&documentNumber=42123456", status: Forbidden, code: "INSUFFICIENT_ROLE")` |
| 203 | People | FindPersonByDocumentTests | HU-04.12 | — | `Invalid_or_forbidden_lookups(role: null, query: "documentType=CC&documentNumber=42123456", status: Unauthorized, code: "UNAUTHENTICATED")` |
| 204 | People | GenderAndLeagueCardTests | HU-02.20 | 4 | `Another_academy_is_isolated` |
| 205 | People | GenderAndLeagueCardTests | HU-02.20 | 1 | `Saves_the_gender(role: "ADMIN")` |
| 206 | People | GenderAndLeagueCardTests | HU-02.20 | 1 | `Saves_the_gender(role: "OWNER")` |
| 207 | People | GenderAndLeagueCardTests | HU-02.20 | 2 | `Saves_the_league_card` |
| 208 | People | GenderAndLeagueCardTests | HU-02.20 | 3 | `The_file_shows_them_except_to_viewers` |
| 209 | People | LinkGuardianTests | HU-02.03 | — | `A_failure_leaves_nothing` |
| 210 | People | LinkGuardianTests | HU-02.03 | — | `A_guardian_is_linked_once` |
| 211 | People | LinkGuardianTests | HU-04.12 | 6 | `A_minor_guardian_is_reported_on_the_document` |
| 212 | People | LinkGuardianTests | HU-02.24 | 7 | `A_new_guardian_always_needs_a_phone` |
| 213 | People | LinkGuardianTests | HU-02.03 | — | `A_session_is_required` |
| 214 | People | LinkGuardianTests | HU-02.03 | — | `A_viewer_cannot_link` |
| 215 | People | LinkGuardianTests | HU-02.03 | — | `Another_academy_is_isolated` |
| 216 | People | LinkGuardianTests | HU-02.03 | — | `Existing_people_are_reused_without_changes` |
| 217 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "documentNumber", value: "1.088")` |
| 218 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "documentType", value: null)` |
| 219 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "email", value: "correo")` |
| 220 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "existingGuardianId", value: "0199aaaa-0000-7000-8000-000000000001")` |
| 221 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "firstName", value: null)` |
| 222 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "lastName", value: "Pérez\0")` |
| 223 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "phone", value: "3101234567")` |
| 224 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "relationship", value: null)` |
| 225 | People | LinkGuardianTests | HU-04.12 | 7 | `Linking_completes_a_missing_phone(saved: "+573101111111", expected: "+573101111111")` |
| 226 | People | LinkGuardianTests | HU-04.12 | 7 | `Linking_completes_a_missing_phone(saved: null, expected: "+573109999999")` |
| 227 | People | LinkGuardianTests | HU-02.03 | — | `Links_a_new_guardian(role: "ADMIN")` |
| 228 | People | LinkGuardianTests | HU-02.03 | — | `Links_a_new_guardian(role: "OWNER")` |
| 229 | People | LinkGuardianTests | HU-02.03 | — | `Links_a_new_guardian(role: "STAFF")` |
| 230 | People | LinkGuardianTests | HU-02.03 | — | `Notifications_can_be_off` |
| 231 | People | LinkGuardianTests | HU-02.24 | 8 | `A_saved_guardian_without_phone_cannot_be_linked` |
| 232 | People | LinkGuardianTests | HU-02.03 | — | `Players_of_any_status(status: "ACTIVE")` |
| 233 | People | LinkGuardianTests | HU-02.03 | — | `Players_of_any_status(status: "GRADUATED")` |
| 234 | People | LinkGuardianTests | HU-02.03 | — | `Players_of_any_status(status: "INACTIVE")` |
| 235 | People | LinkGuardianTests | HU-02.03 | — | `The_audit_log_hides_personal_data` |
| 236 | People | LinkGuardianTests | HU-02.03 | — | `The_guardian_is_another_adult` |
| 237 | People | LinkGuardianTests | HU-02.03 | — | `The_same_link_at_once(isNew: False)` |
| 238 | People | LinkGuardianTests | HU-02.03 | — | `The_same_link_at_once(isNew: True)` |
| 239 | People | LinkGuardianTests | HU-02.03 | — | `Unknown_player_or_guardian_is_not_found` |
| 240 | People | PlayerPositionsTests | — | — | `A_session_is_required` |
| 241 | People | PlayerPositionsTests | HU-02.05 | 5, 6 | `Another_academy_is_isolated` |
| 242 | People | PlayerPositionsTests | HU-02.05 | 2 | `Invalid_positions_change_nothing(reason: "others without primary", json: "{\"primaryPosition\":null,\"otherPositions\":[\"FO"···, field: "primaryPosition")` |
| 243 | People | PlayerPositionsTests | HU-02.05 | 2 | `Invalid_positions_change_nothing(reason: "out of the list", json: "{\"primaryPosition\":\"LIBERO\",\"otherPositions\""···, field: null)` |
| 244 | People | PlayerPositionsTests | HU-02.05 | 2 | `Invalid_positions_change_nothing(reason: "primary alone", json: "{\"primaryPosition\":\"DEFENDER\"}", field: "otherPositions")` |
| 245 | People | PlayerPositionsTests | HU-02.05 | 2 | `Invalid_positions_change_nothing(reason: "primary among others", json: "{\"primaryPosition\":\"DEFENDER\",\"otherPositions"···, field: "otherPositions")` |
| 246 | People | PlayerPositionsTests | HU-02.05 | 2 | `Invalid_positions_change_nothing(reason: "repeated", json: "{\"primaryPosition\":\"DEFENDER\",\"otherPositions"···, field: "otherPositions")` |
| 247 | People | PlayerPositionsTests | HU-02.05 | 5 | `Other_roles_cannot_change_them(role: "STAFF")` |
| 248 | People | PlayerPositionsTests | HU-02.05 | 5 | `Other_roles_cannot_change_them(role: "VIEWER")` |
| 249 | People | PlayerPositionsTests | HU-02.05 | 1 | `Saves_replaces_and_removes_the_positions(role: "ADMIN")` |
| 250 | People | PlayerPositionsTests | HU-02.05 | 1 | `Saves_replaces_and_removes_the_positions(role: "OWNER")` |
| 251 | People | PlayerPositionsTests | HU-02.05 | 3 | `The_dominant_foot_is_saved_and_kept` |
| 252 | People | PlayerPositionsTests | HU-02.05 | 4 | `The_file_has_the_positions_and_the_foot(role: "OWNER")` |
| 253 | People | PlayerPositionsTests | HU-02.05 | 4 | `The_file_has_the_positions_and_the_foot(role: "VIEWER")` |
| 254 | People | RegisterPlayerTests | HU-02.18 | 4 | `A_deadlock_is_retried` |
| 255 | People | RegisterPlayerTests | HU-02.01 | — | `A_failure_leaves_nothing` |
| 256 | People | RegisterPlayerTests | HU-02.01, HU-02.25 | 8; 4 | `A_player_is_registered_once` |
| 257 | People | RegisterPlayerTests | HU-02.23 | 4 | `A_registered_guardian_needs_a_phone(byId: False)` |
| 258 | People | RegisterPlayerTests | HU-02.23 | 4 | `A_registered_guardian_needs_a_phone(byId: True)` |
| 259 | People | RegisterPlayerTests | HU-02.18 | 4 | `A_repeated_deadlock_saves_nothing` |
| 260 | People | RegisterPlayerTests | HU-02.23 | 3 | `A_self_guardian_needs_a_phone` |
| 261 | People | RegisterPlayerTests | HU-02.01 | — | `A_session_is_required` |
| 262 | People | RegisterPlayerTests | HU-02.01 | — | `A_viewer_cannot_register` |
| 263 | People | RegisterPlayerTests | HU-02.01 | — | `Ambiguous_guardian` |
| 264 | People | RegisterPlayerTests | HU-02.01 | — | `An_adult_is_their_own_guardian` |
| 265 | People | RegisterPlayerTests | HU-02.01 | — | `An_unknown_guardian_is_not_found` |
| 266 | People | RegisterPlayerTests | HU-02.01 | — | `Another_academy_is_isolated` |
| 267 | People | RegisterPlayerTests | HU-02.18 | 3 | `Another_database_error_is_not_hidden` |
| 268 | People | RegisterPlayerTests | HU-02.01 | — | `Existing_people_are_reused_without_changes` |
| 269 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "documentNumber", value: null)` |
| 270 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "documentType", value: null)` |
| 271 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "email", value: "correo")` |
| 272 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "firstName", value: null)` |
| 273 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "phone", value: "3101234567")` |
| 274 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "phone", value: null)` |
| 275 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "birthDate", value: "2999-01-01")` |
| 276 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "birthDate", value: null)` |
| 277 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "documentNumber", value: "1.088")` |
| 278 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "documentType", value: null)` |
| 279 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "firstName", value: null)` |
| 280 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "lastName", value: "Pérez\0")` |
| 281 | People | RegisterPlayerTests | HU-02.23 | 2 | `Invalid_data(part: "player", field: "phone", value: "3101234567")` |
| 282 | People | RegisterPlayerTests | HU-02.01 | — | `Join_date_uses_the_time_zone_of_the_academy(timezone: "Pacific/Kiritimati")` |
| 283 | People | RegisterPlayerTests | HU-02.01 | — | `Join_date_uses_the_time_zone_of_the_academy(timezone: "Pacific/Pago_Pago")` |
| 284 | People | RegisterPlayerTests | HU-02.01 | — | `Minors_need_another_adult` |
| 285 | People | RegisterPlayerTests | HU-02.01 | — | `Missing_parts(part: "guardian")` |
| 286 | People | RegisterPlayerTests | HU-02.01 | — | `Missing_parts(part: "player")` |
| 287 | People | RegisterPlayerTests | HU-02.01 | — | `Missing_parts(part: "relationship")` |
| 288 | People | RegisterPlayerTests | HU-02.01 | — | `Registers_a_player_with_a_new_guardian(role: "ADMIN")` |
| 289 | People | RegisterPlayerTests | HU-02.01 | — | `Registers_a_player_with_a_new_guardian(role: "OWNER")` |
| 290 | People | RegisterPlayerTests | HU-02.01 | — | `Registers_a_player_with_a_new_guardian(role: "STAFF")` |
| 291 | People | RegisterPlayerTests | HU-02.23 | 1, 6 | `Registers_every_enrollment_field` |
| 292 | People | RegisterPlayerTests | HU-02.23 | 5 | `Saved_data_is_only_completed` |
| 293 | People | RegisterPlayerTests | HU-02.01 | — | `The_audit_log_hides_personal_data` |
| 294 | People | RegisterPlayerTests | HU-02.23 | 2 | `The_join_date_is_not_before_the_birth_date` |
| 295 | People | RegisterPlayerTests | HU-02.18 | 2 | `The_same_new_guardian_at_once` |
| 296 | People | RegisterPlayerTests | HU-02.18 | 1 | `The_same_player_at_once` |
| 297 | People | SearchGuardiansTests | — | — | `A_session_is_required` |
| 298 | People | SearchGuardiansTests | HU-02.14 | 6 | `Deleted_unknown_and_other_academy_guardians_are_not_found` |
| 299 | People | SearchGuardiansTests | HU-02.14 | 1 | `Every_role_searches_guardians_by_name(role: "ADMIN")` |
| 300 | People | SearchGuardiansTests | HU-02.14 | 1 | `Every_role_searches_guardians_by_name(role: "OWNER")` |
| 301 | People | SearchGuardiansTests | HU-02.14 | 1 | `Every_role_searches_guardians_by_name(role: "STAFF")` |
| 302 | People | SearchGuardiansTests | HU-02.14 | 1 | `Every_role_searches_guardians_by_name(role: "VIEWER")` |
| 303 | People | SearchGuardiansTests | HU-02.14 | 2 | `Invalid_or_forbidden_searches(role: "STAFF", query: "documentNumber=42123456", status: BadRequest, code: "VALIDATION_ERROR")` |
| 304 | People | SearchGuardiansTests | HU-02.14 | 2 | `Invalid_or_forbidden_searches(role: "STAFF", query: "documentType=CC", status: BadRequest, code: "VALIDATION_ERROR")` |
| 305 | People | SearchGuardiansTests | HU-02.14 | 2 | `Invalid_or_forbidden_searches(role: "STAFF", query: "documentType=XX&documentNumber=42123456", status: BadRequest, code: "VALIDATION_ERROR")` |
| 306 | People | SearchGuardiansTests | HU-02.14 | 2 | `Invalid_or_forbidden_searches(role: "STAFF", query: "search=%00", status: BadRequest, code: "VALIDATION_ERROR")` |
| 307 | People | SearchGuardiansTests | HU-02.14 | 2 | `Invalid_or_forbidden_searches(role: "VIEWER", query: "documentType=CC&documentNumber=42123456", status: Forbidden, code: "INSUFFICIENT_ROLE")` |
| 308 | People | SearchGuardiansTests | HU-02.14 | 3, 5 | `Profile_has_contact_and_players(role: "ADMIN", seesPrivateData: True)` |
| 309 | People | SearchGuardiansTests | HU-02.14 | 3, 5 | `Profile_has_contact_and_players(role: "OWNER", seesPrivateData: True)` |
| 310 | People | SearchGuardiansTests | HU-02.14 | 3, 5 | `Profile_has_contact_and_players(role: "STAFF", seesPrivateData: True)` |
| 311 | People | SearchGuardiansTests | HU-02.14 | 3, 5 | `Profile_has_contact_and_players(role: "VIEWER", seesPrivateData: False)` |
| 312 | People | SearchGuardiansTests | HU-02.14 | 2 | `The_exact_document_finds_the_guardian(role: "ADMIN")` |
| 313 | People | SearchGuardiansTests | HU-02.14 | 2 | `The_exact_document_finds_the_guardian(role: "OWNER")` |
| 314 | People | SearchGuardiansTests | HU-02.14 | 2 | `The_exact_document_finds_the_guardian(role: "STAFF")` |
| 315 | People | SearchGuardiansTests | HU-02.14 | 1 | `The_search_finds_the_complete_document(role: "STAFF", found: 1)` |
| 316 | People | SearchGuardiansTests | HU-02.14 | 1 | `The_search_finds_the_complete_document(role: "VIEWER", found: 0)` |
| 317 | People | SearchPlayersTests | HU-02.08 | — | `A_session_is_required` |
| 318 | People | SearchPlayersTests | HU-02.08 | — | `Every_role_searches_by_part_of_the_name(role: "ADMIN")` |
| 319 | People | SearchPlayersTests | HU-02.08 | — | `Every_role_searches_by_part_of_the_name(role: "OWNER")` |
| 320 | People | SearchPlayersTests | HU-02.08 | — | `Every_role_searches_by_part_of_the_name(role: "STAFF")` |
| 321 | People | SearchPlayersTests | HU-02.08 | — | `Every_role_searches_by_part_of_the_name(role: "VIEWER")` |
| 322 | People | SearchPlayersTests | HU-02.08 | — | `Filters_by_status(query: "", expected: "A,G,I")` |
| 323 | People | SearchPlayersTests | HU-02.08 | — | `Filters_by_status(query: "status=", expected: "A,G,I")` |
| 324 | People | SearchPlayersTests | HU-02.08 | — | `Filters_by_status(query: "status=ACTIVE,GRADUATED", expected: "A,G")` |
| 325 | People | SearchPlayersTests | HU-02.08 | — | `Filters_by_status(query: "status=INACTIVE", expected: "I")` |
| 326 | People | SearchPlayersTests | HU-02.08 | — | `Invalid_parameters_are_rejected(query: "search=a%00b")` |
| 327 | People | SearchPlayersTests | HU-02.08 | — | `Invalid_parameters_are_rejected(query: "status=0")` |
| 328 | People | SearchPlayersTests | HU-02.08 | — | `Invalid_parameters_are_rejected(query: "status=ACTIVE,")` |
| 329 | People | SearchPlayersTests | HU-02.08 | — | `Invalid_parameters_are_rejected(query: "status=OTHER")` |
| 330 | People | SearchPlayersTests | HU-02.08 | — | `Only_players_are_listed` |
| 331 | People | SearchPlayersTests | HU-02.08 | — | `Order_is_stable_between_pages` |
| 332 | People | SearchPlayersTests | HU-02.08 | — | `Players_of_another_academy_are_not_visible` |
| 333 | People | SearchPlayersTests | HU-02.16, HU-02.13, HU-02.14, HU-05.02 | 3, 4, 5 (HU-02.16); 2 (HU-02.13); 4 (HU-02.14); 3 (HU-05.02) | `Profile_has_guardians_and_balance_and_hides_private_data_from_viewers(role: "ADMIN", seesPrivateData: True)` |
| 334 | People | SearchPlayersTests | HU-02.16, HU-02.13, HU-02.14, HU-05.02 | 3, 4, 5 (HU-02.16); 2 (HU-02.13); 4 (HU-02.14); 3 (HU-05.02) | `Profile_has_guardians_and_balance_and_hides_private_data_from_viewers(role: "OWNER", seesPrivateData: True)` |
| 335 | People | SearchPlayersTests | HU-02.16, HU-02.13, HU-02.14, HU-05.02 | 3, 4, 5 (HU-02.16); 2 (HU-02.13); 4 (HU-02.14); 3 (HU-05.02) | `Profile_has_guardians_and_balance_and_hides_private_data_from_viewers(role: "STAFF", seesPrivateData: True)` |
| 336 | People | SearchPlayersTests | HU-02.16, HU-02.13, HU-02.14, HU-05.02 | 3, 4, 5 (HU-02.16); 2 (HU-02.13); 4 (HU-02.14); 3 (HU-05.02) | `Profile_has_guardians_and_balance_and_hides_private_data_from_viewers(role: "VIEWER", seesPrivateData: False)` |
| 337 | People | SearchPlayersTests | HU-02.21 | 1 | `Profile_has_the_active_consent` |
| 338 | People | SearchPlayersTests | HU-02.08 | — | `Search_has_a_maximum_length(length: 100, status: OK)` |
| 339 | People | SearchPlayersTests | HU-02.08 | — | `Search_has_a_maximum_length(length: 101, status: BadRequest)` |
| 340 | People | SearchPlayersTests | HU-02.15 | 7 | `Search_has_age_and_consent_and_filters_players_without_consent` |
| 341 | People | SearchPlayersTests | HU-02.08 | — | `Staff_search_by_the_complete_document(role: "ADMIN")` |
| 342 | People | SearchPlayersTests | HU-02.08 | — | `Staff_search_by_the_complete_document(role: "OWNER")` |
| 343 | People | SearchPlayersTests | HU-02.08 | — | `Staff_search_by_the_complete_document(role: "STAFF")` |
| 344 | People | SearchPlayersTests | HU-02.08 | — | `Unknown_player_is_not_found` |
| 345 | People | SearchPlayersTests | HU-02.08 | — | `Viewers_do_not_find_players_by_document` |
| 346 | People | SearchPlayersTests | HU-02.08 | — | `Wildcards_are_literal(search: "%", expected: "N Uno%")` |
| 347 | People | SearchPlayersTests | HU-02.08 | — | `Wildcards_are_literal(search: "\\", expected: "N Tres\\")` |
| 348 | People | SearchPlayersTests | HU-02.08 | — | `Wildcards_are_literal(search: "_", expected: "N Dos_")` |
| 349 | People | SearchPlayersTests | HU-02.08 | — | `Words_are_found_in_any_order` |
| 350 | People | UnlinkGuardianTests | HU-02.09 | — | `A_failure_changes_nothing` |
| 351 | People | UnlinkGuardianTests | HU-02.09 | — | `A_session_is_required` |
| 352 | People | UnlinkGuardianTests | HU-02.09 | — | `Active_consents_block_the_unlink` |
| 353 | People | UnlinkGuardianTests | HU-02.09 | — | `An_unknown_link_is_not_found` |
| 354 | People | UnlinkGuardianTests | HU-02.09 | — | `An_unlinked_guardian_can_be_linked_again` |
| 355 | People | UnlinkGuardianTests | HU-02.09 | — | `Another_academy_is_isolated` |
| 356 | People | UnlinkGuardianTests | HU-02.09 | — | `Other_roles_cannot_unlink(role: "STAFF")` |
| 357 | People | UnlinkGuardianTests | HU-02.09 | — | `Other_roles_cannot_unlink(role: "VIEWER")` |
| 358 | People | UnlinkGuardianTests | HU-02.09 | — | `The_audit_log_keeps_the_whole_link` |
| 359 | People | UnlinkGuardianTests | HU-02.09 | — | `The_primary_is_not_unlinked` |
| 360 | People | UnlinkGuardianTests | HU-02.09 | — | `Unlinking_and_consenting_at_once_leave_no_stray_consent` |
| 361 | People | UnlinkGuardianTests | HU-02.09 | — | `Unlinking_and_making_primary_at_once_keep_one_primary` |
| 362 | People | UnlinkGuardianTests | HU-02.09 | — | `Unlinks_a_guardian(role: "ADMIN")` |
| 363 | People | UnlinkGuardianTests | HU-02.09 | — | `Unlinks_a_guardian(role: "OWNER")` |
| 364 | People | UpdatePlayerTests | HU-02.12 | — | `A_failure_changes_nothing` |
| 365 | People | UpdatePlayerTests | HU-02.12 | — | `A_session_is_required` |
| 366 | People | UpdatePlayerTests | HU-02.12 | — | `Another_academy_is_isolated` |
| 367 | People | UpdatePlayerTests | HU-02.12 | — | `Changes_the_status(role: "ADMIN")` |
| 368 | People | UpdatePlayerTests | HU-02.12 | — | `Changes_the_status(role: "OWNER")` |
| 369 | People | UpdatePlayerTests | HU-02.19 | 5 | `Corrects_the_date_the_player_joined` |
| 370 | People | UpdatePlayerTests | HU-02.12 | — | `Invalid_status(json: "{\"status\":\"RETIRED\"}", namesTheField: False)` |
| 371 | People | UpdatePlayerTests | HU-02.12 | — | `Invalid_status(json: "{\"status\":null}", namesTheField: True)` |
| 372 | People | UpdatePlayerTests | HU-02.12 | — | `Invalid_status(json: "{}", namesTheField: True)` |
| 373 | People | UpdatePlayerTests | HU-02.12 | — | `Only_players_are_found` |
| 374 | People | UpdatePlayerTests | HU-02.12 | — | `Other_roles_cannot_change_it(role: "STAFF")` |
| 375 | People | UpdatePlayerTests | HU-02.12 | — | `Other_roles_cannot_change_it(role: "VIEWER")` |
| 376 | People | UpdatePlayerTests | HU-02.12 | — | `The_audit_log_keeps_the_change` |
| 377 | People | UpdatePlayerTests | HU-02.12 | — | `The_same_status_changes_nothing` |
| 378 | Plataforma | AppApiRoleTests | — | — | `Api_connects_as_app_api_and_does_not_bypass_rls` |
| 379 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `App_api_cannot_update_or_delete_audit_logs(sql: "delete from public.audit_logs")` |
| 380 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `App_api_cannot_update_or_delete_audit_logs(sql: "update public.audit_logs set entity = 'x'")` |
| 381 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Audit_logs_are_isolated_per_academy` |
| 382 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Audit_logs_record_create_update_and_delete_with_before_and_after` |
| 383 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Columns_marked_AuditIgnore_are_redacted_in_audit_logs` |
| 384 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Create_and_update_fill_audit_columns_from_the_current_user` |
| 385 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `EF_rejects_modified_or_deleted_AuditLog(modify: False, sync: False)` |
| 386 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `EF_rejects_modified_or_deleted_AuditLog(modify: False, sync: True)` |
| 387 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `EF_rejects_modified_or_deleted_AuditLog(modify: True, sync: False)` |
| 388 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `EF_rejects_modified_or_deleted_AuditLog(modify: True, sync: True)` |
| 389 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Forged_remove_with_B_id_and_A_tenant_leaves_B_intact_and_writes_no_audit_row` |
| 390 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Ignoring_only_SoftDelete_shows_own_deleted_rows_and_never_other_academies` |
| 391 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Member_of_A_cannot_update_or_delete_a_row_of_B_by_id` |
| 392 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Physical_delete_is_rejected_for_app_api(table: "audit_logs")` |
| 393 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Physical_delete_is_rejected_for_app_api(table: "tenant_invitations")` |
| 394 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Physical_delete_is_rejected_for_app_api(table: "tenant_members")` |
| 395 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Physical_delete_is_rejected_for_app_api(table: "test_items")` |
| 396 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Remove_is_a_soft_delete_hidden_from_lists_and_by_id` |
| 397 | Plataforma | AuditAndSoftDeleteTests | HU-04.05 | 2 | `Worker_without_user_is_recorded_as_SYSTEM` |
| 398 | Plataforma | AuthenticationTests | — | — | `Dev_me_returns_404_in_Production` |
| 399 | Plataforma | AuthenticationTests | — | — | `Protected_endpoint_returns_401_UNAUTHENTICATED_for_invalid_token(caso: "expired", token: Func`1 { Method = System.String <get_InvalidTokens>b__4_1(), Target = <>c { } })` |
| 400 | Plataforma | AuthenticationTests | — | — | `Protected_endpoint_returns_401_UNAUTHENTICATED_for_invalid_token(caso: "no token", token: Func`1 { Method = System.String <get_InvalidTokens>b__4_0(), Target = <>c { } })` |
| 401 | Plataforma | AuthenticationTests | — | — | `Protected_endpoint_returns_401_UNAUTHENTICATED_for_invalid_token(caso: "other issuer", token: Func`1 { Method = System.String <get_InvalidTokens>b__4_2(), Target = <>c { } })` |
| 402 | Plataforma | AuthenticationTests | — | — | `Protected_endpoint_returns_401_UNAUTHENTICATED_for_invalid_token(caso: "signed with another key", token: Func`1 { Method = System.String <get_InvalidTokens>b__4_3(), Target = <>c { } })` |
| 403 | Plataforma | AuthenticationTests | — | — | `Protected_endpoint_returns_401_UNAUTHENTICATED_for_invalid_token(caso: "tampered", token: Func`1 { Method = System.String Tampered(), Target = null })` |
| 404 | Plataforma | AuthenticationTests | — | — | `Valid_token_returns_its_claims` |
| 405 | Plataforma | ConnectionStringGuardTests | — | — | `Accepts_default_or_explicit_false(connectionString: "Host=h;Username=app_api")` |
| 406 | Plataforma | ConnectionStringGuardTests | — | — | `Accepts_default_or_explicit_false(connectionString: "Host=h;Username=app_api;No Reset On Close=false")` |
| 407 | Plataforma | ConnectionStringGuardTests | — | — | `Api_refuses_to_start_with_no_reset_on_close` |
| 408 | Plataforma | ConnectionStringGuardTests | — | — | `Api_refuses_to_start_without_connection_string` |
| 409 | Plataforma | ConnectionStringGuardTests | — | — | `Startup_services_validate_the_connection_string(connectionString: "Host=h;Username=app_api", rejected: False)` |
| 410 | Plataforma | ConnectionStringGuardTests | — | — | `Startup_services_validate_the_connection_string(connectionString: "Host=h;Username=app_api;No Reset On Close=true", rejected: True)` |
| 411 | Plataforma | ConnectionStringGuardTests | HU-00.05 | — | `Rejects_no_reset_on_close(connectionString: "Host=h;Username=app_api;No Reset On Close=true")` |
| 412 | Plataforma | ConnectionStringGuardTests | HU-00.05 | — | `Rejects_no_reset_on_close(connectionString: "Host=h;Username=app_api;NoResetOnClose=True")` |
| 413 | Plataforma | ConnectionStringGuardTests | HU-00.05 | — | `Rejects_no_reset_on_close(connectionString: "Host=h;Username=app_api;no reset on close = TRUE")` |
| 414 | Plataforma | ConnectionStringGuardTests | HU-00.06 | 5 | `Startup_fails_naming_the_missing_connection_string(connectionString: "   ")` |
| 415 | Plataforma | ConnectionStringGuardTests | HU-00.06 | 5 | `Startup_fails_naming_the_missing_connection_string(connectionString: "")` |
| 416 | Plataforma | ConnectionStringGuardTests | HU-00.06 | 5 | `Startup_fails_naming_the_missing_connection_string(connectionString: null)` |
| 417 | Plataforma | CoreSchemaTests | — | — | `Check_constraints_use_uppercase_codes_and_reject_other_values` |
| 418 | Plataforma | CoreSchemaTests | — | — | `Every_registered_enum_matches_its_column_check` |
| 419 | Plataforma | CoreSchemaTests | — | — | `Initial_migration_creates_core_tables_with_conventions` |
| 420 | Plataforma | CoreSchemaTests | — | — | `Rls_is_enabled_on_every_core_table` |
| 421 | Plataforma | CoreSchemaTests | — | — | `Unique_indexes_exist` |
| 422 | Plataforma | DatabaseHealthTests | — | — | `Health_db_returns_200_healthy_when_database_is_available` |
| 423 | Plataforma | DatabaseHealthTests | — | — | `Health_db_returns_503_when_database_does_not_respond` |
| 424 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `A_table_created_later_by_the_migrator_gives_no_privileges_to_client_roles` |
| 425 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "delete from public.tenant_members")` |
| 426 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "insert into public.audit_logs (id, tenant_id, acto"···)` |
| 427 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "select count(*) from public.tenants")` |
| 428 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "truncate public.audit_logs")` |
| 429 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "truncate public.tenants cascade")` |
| 430 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "update public.tenants set name = name")` |
| 431 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `Supabase_client_roles_have_no_privileges_on_public_tables_or_sequences(role: "anon")` |
| 432 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `Supabase_client_roles_have_no_privileges_on_public_tables_or_sequences(role: "authenticated")` |
| 433 | Plataforma | DatabasePrivilegesTests | HU-01.10, HU-02.05, HU-02.09 | — | `App_api_keeps_only_its_legitimate_privileges` |
| 434 | Plataforma | RlsPolicyTests | HU-00.04 | 3 | `Person_in_two_academies_cannot_write_to_the_other_from_the_route_of_the_first` |
| 435 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Admin_cannot_promote_to_owner` |
| 436 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Consecutive_requests_on_the_same_connection_do_not_share_user_or_tenant` |
| 437 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Every_public_table_has_rls_enabled` |
| 438 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Member_of_A_cannot_read_B_even_without_application_filters` |
| 439 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Resolve_tenant_access_uses_the_session_user_and_functions_are_hardened` |
| 440 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Session_without_user_or_tenant_sees_nothing` |
| 441 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Staff_cannot_delete_what_is_reserved_to_owner_or_admin` |
| 442 | Plataforma | SeedTests | — | — | `Seed_contains_development_cases_and_is_idempotent` |
| 443 | Plataforma | SimultaneousRequestsTests | HU-00.13 | 2 | `Changing_the_positions_of_a_player` |
| 444 | Plataforma | SimultaneousRequestsTests | HU-00.13 | 1 | `Correcting_a_person` |
| 445 | Plataforma | SimultaneousRequestsTests | HU-00.13 | 1 | `Creating_concepts_with_the_same_name` |
| 446 | Plataforma | SimultaneousRequestsTests | HU-00.13 | 1 | `Deleting_siblings` |
| 447 | Plataforma | SimultaneousRequestsTests | HU-00.13 | 1 | `Linking_guardians_to_a_player` |
| 448 | Plataforma | SimultaneousRequestsTests | HU-00.13 | 1 | `Registering_siblings` |
| 449 | Plataforma | SimultaneousRequestsTests | HU-00.13 | 1 | `Saving_the_legal_profile` |
| 450 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `Changing_the_TenantId_key_is_rejected_by_ef_and_by_the_database(table: "tenant_branding")` |
| 451 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `Changing_the_TenantId_key_is_rejected_by_ef_and_by_the_database(table: "tenant_legal_profiles")` |
| 452 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `Every_entity_with_a_TenantId_property_is_a_tenant_entity` |
| 453 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `Non_member_cannot_read_audit_logs_through_the_api_or_a_sql_session` |
| 454 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `TenantBranding_is_isolated_created_updated_and_audited` |
| 455 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `TenantInvitation_is_isolated_audited_and_never_exposes_token_hash` |
| 456 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `TenantLegalProfile_is_isolated_audited_and_never_exposes_credentials_ref` |
| 457 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `TenantMember_is_isolated_and_audited` |
| 458 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `A_session_is_required` |
| 459 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Accepting_is_audited_without_the_token` |
| 460 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Accepting_touches_nothing_else` |
| 461 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Another_email_is_rejected` |
| 462 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Existing_membership_is_not_changed(status: "ACTIVE", code: "ALREADY_MEMBER")` |
| 463 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Existing_membership_is_not_changed(status: "DISABLED", code: "MEMBER_DISABLED")` |
| 464 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Invited_user_accepts(role: "OWNER")` |
| 465 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Invited_user_accepts(role: "STAFF")` |
| 466 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Only_app_api_can_execute_the_function(role: "anon", allowed: False)` |
| 467 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Only_app_api_can_execute_the_function(role: "app_api", allowed: True)` |
| 468 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Only_app_api_can_execute_the_function(role: "authenticated", allowed: False)` |
| 469 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Only_app_api_can_execute_the_function(role: "service_role", allowed: False)` |
| 470 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Other_memberships_are_kept` |
| 471 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Simultaneous_accepts_create_one_membership` |
| 472 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Suspended_academy_is_rejected_and_hidden_from_other_emails` |
| 473 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Unconfirmed_email_is_rejected` |
| 474 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Unusable_tokens_are_rejected(change: "accepted_at = now()")` |
| 475 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Unusable_tokens_are_rejected(change: "expires_at = now() - interval '1 second'")` |
| 476 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Unusable_tokens_are_rejected(change: "revoked_at = now()")` |
| 477 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Unusable_tokens_are_rejected(change: "token_hash = 'renewed-' \|\| id::text")` |
| 478 | Tenancy | CreateTenantTests | HU-01.01 | — | `Concurrent_creations_get_different_slugs` |
| 479 | Tenancy | CreateTenantTests | HU-01.01 | — | `Creation_is_audited_with_the_admin_as_author(confirmed: False, ownerTable: "tenant_invitations")` |
| 480 | Tenancy | CreateTenantTests | HU-01.01 | — | `Creation_is_audited_with_the_admin_as_author(confirmed: True, ownerTable: "tenant_members")` |
| 481 | Tenancy | CreateTenantTests | HU-01.01 | — | `Database_rejects_creation_by_non_admins` |
| 482 | Tenancy | CreateTenantTests | HU-01.01 | — | `Existing_confirmed_owner_becomes_member` |
| 483 | Tenancy | CreateTenantTests | HU-01.01 | — | `Members_cannot_create_or_change_owner_invitations(role: "ADMIN")` |
| 484 | Tenancy | CreateTenantTests | HU-01.01 | — | `Members_cannot_create_or_change_owner_invitations(role: "OWNER")` |
| 485 | Tenancy | CreateTenantTests | HU-01.01 | — | `Missing_or_unconfirmed_owner_gets_an_invitation(hasUnconfirmedAccount: False)` |
| 486 | Tenancy | CreateTenantTests | HU-01.01 | — | `Missing_or_unconfirmed_owner_gets_an_invitation(hasUnconfirmedAccount: True)` |
| 487 | Tenancy | CreateTenantTests | HU-01.01 | — | `Name_without_letters_or_numbers_is_rejected` |
| 488 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "anon", signature: "public.create_platform_tenant(uuid, uuid, text, te"···, allowed: False)` |
| 489 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "anon", signature: "public.create_tenant(uuid, uuid, text, text, text,"···, allowed: False)` |
| 490 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "app_api", signature: "public.create_platform_tenant(uuid, uuid, text, te"···, allowed: True)` |
| 491 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "app_api", signature: "public.create_tenant(uuid, uuid, text, text, text,"···, allowed: False)` |
| 492 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "authenticated", signature: "public.create_platform_tenant(uuid, uuid, text, te"···, allowed: False)` |
| 493 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "authenticated", signature: "public.create_tenant(uuid, uuid, text, text, text,"···, allowed: False)` |
| 494 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "service_role", signature: "public.create_platform_tenant(uuid, uuid, text, te"···, allowed: False)` |
| 495 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "service_role", signature: "public.create_tenant(uuid, uuid, text, text, text,"···, allowed: False)` |
| 496 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_platform_admins_can_create(authenticated: False, status: Unauthorized, code: "UNAUTHENTICATED")` |
| 497 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_platform_admins_can_create(authenticated: True, status: Forbidden, code: "INSUFFICIENT_ROLE")` |
| 498 | Tenancy | CreateTenantTests | HU-01.01 | — | `Platform_admin_cannot_reach_any_academy` |
| 499 | Tenancy | CreateTenantTests | HU-01.01 | — | `Reserved_invalid_or_taken_slug_creates_nothing(slug: "", status: BadRequest, code: "VALIDATION_ERROR")` |
| 500 | Tenancy | CreateTenantTests | HU-01.01 | — | `Reserved_invalid_or_taken_slug_creates_nothing(slug: "Mala Forma", status: BadRequest, code: "VALIDATION_ERROR")` |
| 501 | Tenancy | CreateTenantTests | HU-01.01 | — | `Reserved_invalid_or_taken_slug_creates_nothing(slug: "admin", status: BadRequest, code: "VALIDATION_ERROR")` |
| 502 | Tenancy | CreateTenantTests | HU-01.01 | — | `Reserved_invalid_or_taken_slug_creates_nothing(slug: "los-pumas", status: Conflict, code: "SLUG_TAKEN")` |
| 503 | Tenancy | CreateTenantTests | HU-01.01 | — | `Reserved_invalid_or_taken_slug_creates_nothing(slug: "platform", status: BadRequest, code: "VALIDATION_ERROR")` |
| 504 | Tenancy | InvitationTests | HU-01.03 | — | `Academy_a_cannot_read_or_write_invitations_of_b` |
| 505 | Tenancy | InvitationTests | HU-01.03 | — | `Admin_invites_an_admin` |
| 506 | Tenancy | InvitationTests | HU-01.03 | — | `Existing_member_is_not_invited(status: "ACTIVE", code: "ALREADY_MEMBER")` |
| 507 | Tenancy | InvitationTests | HU-01.03 | — | `Existing_member_is_not_invited(status: "DISABLED", code: "MEMBER_DISABLED")` |
| 508 | Tenancy | InvitationTests | HU-01.03 | — | `Invalid_data_is_rejected(email: "a@test.com\r\nBcc: b@test.com", role: "STAFF")` |
| 509 | Tenancy | InvitationTests | HU-01.03 | — | `Invalid_data_is_rejected(email: "no-es-correo", role: "STAFF")` |
| 510 | Tenancy | InvitationTests | HU-01.03 | — | `Invalid_data_is_rejected(email: "nuevo@test.com", role: "COACH")` |
| 511 | Tenancy | InvitationTests | HU-01.03 | — | `Invalid_data_is_rejected(email: "nuevo@test.com", role: "OWNER")` |
| 512 | Tenancy | InvitationTests | HU-01.03 | — | `Inviting_again_renews_the_same_invitation` |
| 513 | Tenancy | InvitationTests | HU-01.03 | — | `Member_lookup_is_limited_to_the_session` |
| 514 | Tenancy | InvitationTests | HU-01.03 | — | `Nothing_is_saved_when_the_email_fails` |
| 515 | Tenancy | InvitationTests | HU-01.03 | — | `Only_app_api_can_execute_the_lookup(role: "anon", allowed: False)` |
| 516 | Tenancy | InvitationTests | HU-01.03 | — | `Only_app_api_can_execute_the_lookup(role: "app_api", allowed: True)` |
| 517 | Tenancy | InvitationTests | HU-01.03 | — | `Only_app_api_can_execute_the_lookup(role: "authenticated", allowed: False)` |
| 518 | Tenancy | InvitationTests | HU-01.03 | — | `Only_app_api_can_execute_the_lookup(role: "service_role", allowed: False)` |
| 519 | Tenancy | InvitationTests | HU-01.03 | — | `Other_roles_cannot_invite_or_list(role: "STAFF")` |
| 520 | Tenancy | InvitationTests | HU-01.03 | — | `Other_roles_cannot_invite_or_list(role: "VIEWER")` |
| 521 | Tenancy | InvitationTests | HU-01.03 | — | `Owner_and_admin_list_only_pending_invitations` |
| 522 | Tenancy | InvitationTests | HU-01.03 | — | `Owner_invites_a_staff_member` |
| 523 | Tenancy | InvitationTests | HU-01.03 | — | `Simultaneous_invitations_leave_only_one` |
| 524 | Tenancy | InvitationTests | HU-01.13 | 9 | `Email_link_opens_the_invitation_page` |
| 525 | Tenancy | InvitePageTests | HU-01.13 | — | `Config_has_only_public_values` |
| 526 | Tenancy | InvitePageTests | HU-01.13 | — | `Known_asset_is_served_with_its_type(file: "app.css", mediaType: "text/css")` |
| 527 | Tenancy | InvitePageTests | HU-01.13 | — | `Known_asset_is_served_with_its_type(file: "app.js", mediaType: "text/javascript")` |
| 528 | Tenancy | InvitePageTests | HU-01.13 | — | `Known_asset_is_served_with_its_type(file: "public-sans-400.ttf", mediaType: "font/ttf")` |
| 529 | Tenancy | InvitePageTests | HU-01.13 | — | `Known_asset_is_served_with_its_type(file: "public-sans-600.ttf", mediaType: "font/ttf")` |
| 530 | Tenancy | InvitePageTests | HU-01.13 | — | `Known_asset_is_served_with_its_type(file: "public-sans-700.ttf", mediaType: "font/ttf")` |
| 531 | Tenancy | InvitePageTests | HU-01.13 | — | `Page_is_the_same_for_any_token_and_has_the_security_headers` |
| 532 | Tenancy | InvitePageTests | HU-01.13 | — | `Unknown_asset_is_not_found(file: "..%2Fappsettings.json")` |
| 533 | Tenancy | InvitePageTests | HU-01.13 | — | `Unknown_asset_is_not_found(file: "index.html")` |
| 534 | Tenancy | InvitePageTests | HU-01.13 | — | `Unknown_asset_is_not_found(file: "other.js")` |
| 535 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Accepting_creates_the_profile(metadataPhone: "+573001112233", expectedPhone: "+570000000000", hasProfile: True)` |
| 536 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Accepting_creates_the_profile(metadataPhone: "+573001112233", expectedPhone: "+573001112233", hasProfile: False)` |
| 537 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Accepting_creates_the_profile(metadataPhone: "123", expectedPhone: null, hasProfile: False)` |
| 538 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Existing_account_is_rejected` |
| 539 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Invalid_input_is_rejected(fullName: "", phone: null, password: "Clave2026", field: "fullName")` |
| 540 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Invalid_input_is_rejected(fullName: "Ana Ruiz", phone: "3001112233", password: "Clave2026", field: "phone")` |
| 541 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Invalid_input_is_rejected(fullName: "Ana Ruiz", phone: null, password: "1234567", field: "password")` |
| 542 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Invited_user_without_an_account_joins` |
| 543 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Only_app_api_can_execute_the_function(role: "anon", allowed: False)` |
| 544 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Only_app_api_can_execute_the_function(role: "app_api", allowed: True)` |
| 545 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Only_app_api_can_execute_the_function(role: "authenticated", allowed: False)` |
| 546 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Only_app_api_can_execute_the_function(role: "service_role", allowed: False)` |
| 547 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Preview_and_join_do_not_cross_academies` |
| 548 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Unusable_invitations_are_rejected(change: "tenant_invitations set accepted_at = now()", status: Gone, code: "INVITATION_EXPIRED")` |
| 549 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Unusable_invitations_are_rejected(change: "tenant_invitations set expires_at = now() - interv"···, status: Gone, code: "INVITATION_EXPIRED")` |
| 550 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Unusable_invitations_are_rejected(change: "tenant_invitations set revoked_at = now()", status: Gone, code: "INVITATION_EXPIRED")` |
| 551 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Unusable_invitations_are_rejected(change: "tenant_invitations set token_hash = 'renewed-' \|\| "···, status: Gone, code: "INVITATION_EXPIRED")` |
| 552 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Unusable_invitations_are_rejected(change: "tenants set status = 'SUSPENDED'", status: Forbidden, code: "TENANT_SUSPENDED")` |
| 553 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Valid_invitation_is_previewed(hasAccount: False)` |
| 554 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Valid_invitation_is_previewed(hasAccount: True)` |
| 555 | Tenancy | LegalProfileTests | HU-01.07 | — | `A_citizen_id_has_no_check_digit` |
| 556 | Tenancy | LegalProfileTests | HU-01.07 | — | `A_session_is_required` |
| 557 | Tenancy | LegalProfileTests | HU-01.07 | — | `Another_academy_is_isolated` |
| 558 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "address", value: "Cra 1\nX")` |
| 559 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "cityCode", value: "6600")` |
| 560 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "cityCode", value: "6600a")` |
| 561 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "email", value: "a@b.test\n")` |
| 562 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "email", value: "correo")` |
| 563 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "legalName", value: "Club\0")` |
| 564 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "phone", value: "3101234567")` |
| 565 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "taxId", value: "12345678901")` |
| 566 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "taxId", value: "12a45")` |
| 567 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "taxIdDv", value: "22")` |
| 568 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "taxIdDv", value: "3")` |
| 569 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "taxIdDv", value: null)` |
| 570 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_and_admin_read(role: "ADMIN", allowed: True)` |
| 571 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_and_admin_read(role: "OWNER", allowed: True)` |
| 572 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_and_admin_read(role: "STAFF", allowed: False)` |
| 573 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_and_admin_read(role: "VIEWER", allowed: False)` |
| 574 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_saves(role: "ADMIN")` |
| 575 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_saves(role: "STAFF")` |
| 576 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_saves(role: "VIEWER")` |
| 577 | Tenancy | LegalProfileTests | HU-01.07 | — | `Owner_saves_and_replaces_the_legal_profile` |
| 578 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "address")` |
| 579 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "cityCode")` |
| 580 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "email")` |
| 581 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "legalName")` |
| 582 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "taxId")` |
| 583 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "taxIdType")` |
| 584 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "taxRegime")` |
| 585 | Tenancy | LegalProfileTests | HU-01.07 | — | `Saves_are_audited_once` |
| 586 | Tenancy | LegalProfileTests | HU-01.07 | — | `Saving_keeps_the_signed_agreement_and_the_invoicing_data` |
| 587 | Tenancy | LegalProfileTests | HU-01.07 | — | `The_database_rejects_the_signed_agreement_from_the_api(column: "dpa_accepted_at", value: "now()")` |
| 588 | Tenancy | LegalProfileTests | HU-01.07 | — | `The_database_rejects_the_signed_agreement_from_the_api(column: "dpa_accepted_version", value: "'9999'")` |
| 589 | Tenancy | LegalProfileTests | HU-01.07 | — | `Two_changes_at_once_do_not_mix` |
| 590 | Tenancy | LegalProfileTests | HU-01.07 | — | `Two_first_saves_at_once_keep_one_row` |
| 591 | Tenancy | LegalProfileTests | HU-01.07 | — | `Without_data_it_is_not_found` |
| 592 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Academy_without_branding_uses_its_name_and_the_list_is_sorted` |
| 593 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `App_api_acting_as_authenticated_is_rejected` |
| 594 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Database_returns_nothing_without_a_user` |
| 595 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Disabled_membership_and_suspended_academy_are_hidden` |
| 596 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Each_user_gets_only_their_academies` |
| 597 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Missing_session_is_rejected` |
| 598 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Only_app_api_can_execute_the_function(role: "anon", allowed: False)` |
| 599 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Only_app_api_can_execute_the_function(role: "app_api", allowed: True)` |
| 600 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Only_app_api_can_execute_the_function(role: "authenticated", allowed: False)` |
| 601 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Only_app_api_can_execute_the_function(role: "service_role", allowed: False)` |
| 602 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `User_gets_every_academy_with_its_role` |
| 603 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `User_without_memberships_gets_an_empty_list` |
| 604 | Tenancy | MemberTests | HU-01.05 | — | `A_membership_keeps_its_user_and_academy` |
| 605 | Tenancy | MemberTests | HU-01.05 | — | `A_session_is_required` |
| 606 | Tenancy | MemberTests | HU-01.05 | — | `Changes_are_audited_once` |
| 607 | Tenancy | MemberTests | HU-01.05 | — | `Invalid_status_is_rejected(json: "{ \"status\": \"DELETED\" }")` |
| 608 | Tenancy | MemberTests | HU-01.05 | — | `Invalid_status_is_rejected(json: "{ \"status\": null }")` |
| 609 | Tenancy | MemberTests | HU-01.05 | — | `Invalid_status_is_rejected(json: "{ }")` |
| 610 | Tenancy | MemberTests | HU-01.05 | — | `Members_are_isolated` |
| 611 | Tenancy | MemberTests | HU-01.05 | — | `Only_app_api_can_execute_the_function(role: "anon", allowed: False)` |
| 612 | Tenancy | MemberTests | HU-01.05 | — | `Only_app_api_can_execute_the_function(role: "app_api", allowed: True)` |
| 613 | Tenancy | MemberTests | HU-01.05 | — | `Only_app_api_can_execute_the_function(role: "authenticated", allowed: False)` |
| 614 | Tenancy | MemberTests | HU-01.05 | — | `Only_app_api_can_execute_the_function(role: "service_role", allowed: False)` |
| 615 | Tenancy | MemberTests | HU-01.05 | — | `Other_roles_cannot_change_the_status(role: "ADMIN")` |
| 616 | Tenancy | MemberTests | HU-01.05 | — | `Other_roles_cannot_change_the_status(role: "STAFF")` |
| 617 | Tenancy | MemberTests | HU-01.05 | — | `Other_roles_cannot_change_the_status(role: "VIEWER")` |
| 618 | Tenancy | MemberTests | HU-01.05 | — | `Other_roles_cannot_list(role: "STAFF")` |
| 619 | Tenancy | MemberTests | HU-01.05 | — | `Other_roles_cannot_list(role: "VIEWER")` |
| 620 | Tenancy | MemberTests | HU-01.05 | — | `Owner_and_admin_list_the_members(role: "ADMIN")` |
| 621 | Tenancy | MemberTests | HU-01.05 | — | `Owner_and_admin_list_the_members(role: "OWNER")` |
| 622 | Tenancy | MemberTests | HU-01.05 | — | `Owner_disables_a_member` |
| 623 | Tenancy | MemberTests | HU-01.05 | — | `Owner_reactivates_a_member` |
| 624 | Tenancy | MemberTests | HU-01.05 | — | `The_last_owner_cannot_be_disabled` |
| 625 | Tenancy | MemberTests | HU-01.05 | — | `Two_owners_cannot_disable_each_other_at_once` |
| 626 | Tenancy | MemberTests | HU-01.05 | — | `With_another_owner_an_owner_can_be_disabled(self: False)` |
| 627 | Tenancy | MemberTests | HU-01.05 | — | `With_another_owner_an_owner_can_be_disabled(self: True)` |
| 628 | Tenancy | RenameTenantTests | HU-01.10 | — | `A_session_is_required` |
| 629 | Tenancy | RenameTenantTests | HU-01.10 | — | `A_suspended_academy_is_not_renamed` |
| 630 | Tenancy | RenameTenantTests | HU-01.10 | — | `An_invalid_name_is_rejected(name: "   ")` |
| 631 | Tenancy | RenameTenantTests | HU-01.10 | — | `An_invalid_name_is_rejected(name: "")` |
| 632 | Tenancy | RenameTenantTests | HU-00.13 | 5 | `An_invalid_name_is_rejected(name: "Los\0Pumas")` |
| 633 | Tenancy | RenameTenantTests | HU-01.10 | — | `An_invalid_name_is_rejected(name: null)` |
| 634 | Tenancy | RenameTenantTests | HU-01.10 | — | `Another_academy_is_isolated` |
| 635 | Tenancy | RenameTenantTests | HU-01.10 | — | `Only_the_owner_renames(role: "ADMIN")` |
| 636 | Tenancy | RenameTenantTests | HU-01.10 | — | `Only_the_owner_renames(role: "STAFF")` |
| 637 | Tenancy | RenameTenantTests | HU-01.10 | — | `Only_the_owner_renames(role: "VIEWER")` |
| 638 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_and_admin_read_the_academy(role: "ADMIN", allowed: True)` |
| 639 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_and_admin_read_the_academy(role: "OWNER", allowed: True)` |
| 640 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_and_admin_read_the_academy(role: "STAFF", allowed: False)` |
| 641 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_and_admin_read_the_academy(role: "VIEWER", allowed: False)` |
| 642 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_renames_and_my_academies_show_the_new_name(withBrand: False)` |
| 643 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_renames_and_my_academies_show_the_new_name(withBrand: True)` |
| 644 | Tenancy | RenameTenantTests | HU-01.10 | — | `Renaming_is_audited_once` |
| 645 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "business_type = 'ACADEMY'")` |
| 646 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "currency = 'USD'")` |
| 647 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "settings = '{}'")` |
| 648 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "slug = 'otro'")` |
| 649 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "status = 'SUSPENDED'")` |
| 650 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "suspended_reason = 'x'")` |
| 651 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "timezone = 'UTC'")` |
| 652 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_owner_session_can_change_the_name_column` |
| 653 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `A_revoked_invitation_cannot_be_accepted` |
| 654 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `A_session_is_required` |
| 655 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Another_academys_invitation_is_not_found` |
| 656 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Only_pending_invitations_are_revoked(change: "accepted_at = now()")` |
| 657 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Only_pending_invitations_are_revoked(change: "revoked_at = now() - interval '1 day'")` |
| 658 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Owner_and_admin_revoke_a_pending_invitation(role: "ADMIN")` |
| 659 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Owner_and_admin_revoke_a_pending_invitation(role: "OWNER")` |
| 660 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Revoking_is_audited` |
| 661 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Staff_and_viewer_cannot_revoke(role: "STAFF")` |
| 662 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Staff_and_viewer_cannot_revoke(role: "VIEWER")` |
| 663 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `The_owner_invitation_cannot_be_revoked(role: "ADMIN")` |
| 664 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `The_owner_invitation_cannot_be_revoked(role: "OWNER")` |
| 665 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `The_same_email_can_be_invited_again` |
| 666 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Admin_sends_and_resends_the_invitation` |
| 667 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_is_saved_when_the_email_fails` |
| 668 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_to_send(setup: "MISSING", status: NotFound, code: "RESOURCE_NOT_FOUND")` |
| 669 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_to_send(setup: "update public.tenant_invitations set accepted_at ="···, status: Conflict, code: "NO_PENDING_INVITATION")` |
| 670 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_to_send(setup: "update public.tenant_invitations set revoked_at = "···, status: Conflict, code: "NO_PENDING_INVITATION")` |
| 671 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_to_send(setup: "update public.tenant_invitations set role = 'ADMIN"···, status: Conflict, code: "NO_PENDING_INVITATION")` |
| 672 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_to_send(setup: "update public.tenants set status = 'SUSPENDED' whe"···, status: Forbidden, code: "TENANT_SUSPENDED")` |
| 673 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Only_app_api_can_execute_the_function(role: "anon", allowed: False)` |
| 674 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Only_app_api_can_execute_the_function(role: "app_api", allowed: True)` |
| 675 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Only_app_api_can_execute_the_function(role: "authenticated", allowed: False)` |
| 676 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Only_app_api_can_execute_the_function(role: "service_role", allowed: False)` |
| 677 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Only_platform_admins_can_send` |
| 678 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Sending_gives_no_access_and_touches_nothing_else` |
| 679 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Sending_is_audited_without_the_token` |
| 680 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Simultaneous_sends_leave_one_valid_link` |
| 681 | Tenancy | TenantIsolationTests | — | — | `Active_member_of_active_tenant_continues` |
| 682 | Tenancy | TenantIsolationTests | — | — | `Create_ignores_tenantId_in_body_and_uses_the_route_tenant` |
| 683 | Tenancy | TenantIsolationTests | — | — | `Forged_update_and_delete_of_B_row_from_A_do_not_modify_it` |
| 684 | Tenancy | TenantIsolationTests | — | — | `Forged_update_and_delete_with_B_id_and_A_tenant_do_not_touch_B_and_leak_nothing` |
| 685 | Tenancy | TenantIsolationTests | — | — | `Member_of_A_cannot_write_B_rows` |
| 686 | Tenancy | TenantIsolationTests | — | — | `Member_of_A_lists_only_A_rows_and_gets_404_for_B_rows` |
| 687 | Tenancy | TenantIsolationTests | — | — | `Member_of_two_tenants_sees_only_the_route_tenant_rows` |
| 688 | Tenancy | TenantIsolationTests | — | — | `Non_member_disabled_member_and_unknown_tenant_are_indistinguishable_404` |
| 689 | Tenancy | TenantIsolationTests | — | — | `Suspended_tenant_returns_403_to_active_member_and_404_to_strangers` |
| 690 | People | RegisterPlayerTests | HU-02.24 | 1 | `Another_guardian_phone_cannot_be_registered(self: False, field: "guardian.phone")` |
| 691 | People | RegisterPlayerTests | HU-02.24 | 1 | `Another_guardian_phone_cannot_be_registered(self: True, field: "player.phone")` |
| 692 | People | RegisterPlayerTests | HU-02.24 | 4 | `Players_can_share_the_guardian_phone` |
| 693 | People | RegisterPlayerTests | HU-02.24 | 5 | `Different_guardians_with_the_same_phone_at_once` |
| 694 | People | RegisterPlayerTests | HU-02.24 | 6 | `Another_academy_and_deleted_guardians_do_not_reserve_the_phone` |
| 695 | People | LinkGuardianTests | HU-02.24 | 2 | `Another_guardian_phone_cannot_be_linked(saved: False)` |
| 696 | People | LinkGuardianTests | HU-02.24 | 2 | `Another_guardian_phone_cannot_be_linked(saved: True)` |
| 697 | People | CorrectPersonTests | HU-02.24 | 3, 4 | `Guardian_phone_changes_are_unique_but_players_can_repeat` |
| 698 | People | CheckGuardianPhoneTests | HU-02.24 | 11 | `Authorized_roles_get_only_availability_and_can_exclude_a_person(role: "OWNER")` |
| 699 | People | CheckGuardianPhoneTests | HU-02.24 | 11 | `Authorized_roles_get_only_availability_and_can_exclude_a_person(role: "ADMIN")` |
| 700 | People | CheckGuardianPhoneTests | HU-02.24 | 11 | `Authorized_roles_get_only_availability_and_can_exclude_a_person(role: "STAFF")` |
| 701 | People | CheckGuardianPhoneTests | HU-02.24 | 11 | `Players_deleted_people_and_deleted_guardian_roles_do_not_reserve_phones` |
| 702 | People | CheckGuardianPhoneTests | HU-02.24 | 11 | `Another_academy_is_isolated` |
| 703 | People | CheckGuardianPhoneTests | HU-02.24 | 11 | `Viewer_cannot_check_a_phone` |
| 704 | People | CheckGuardianPhoneTests | HU-02.24 | 11 | `Invalid_phones_are_reported_on_the_field(phone: null)` |
| 705 | People | CheckGuardianPhoneTests | HU-02.24 | 11 | `Invalid_phones_are_reported_on_the_field(phone: "3101111111")` |
| 706 | People | CheckGuardianPhoneTests | HU-02.24 | 11 | `Invalid_phones_are_reported_on_the_field(phone: "+57310abc111")` |
| 707 | People | FindPersonByDocumentTests | HU-02.24 | 12 | `Lookup_returns_only_phone_endings_in_exact_and_other_types` |
| 708 | People | LinkGuardianTests | HU-02.24 | 7 | `Existing_people_use_the_saved_phone_or_report_it_missing(hasPhone: True)` |
| 709 | People | LinkGuardianTests | HU-02.24 | 7 | `Existing_people_use_the_saved_phone_or_report_it_missing(hasPhone: False)` |
| 710 | People | CheckPlayerDocumentTests | HU-02.25 | 1 | `Authorized_roles_check_normalized_documents_and_exclude_the_player(role: "OWNER")` |
| 711 | People | CheckPlayerDocumentTests | HU-02.25 | 1 | `Authorized_roles_check_normalized_documents_and_exclude_the_player(role: "ADMIN")` |
| 712 | People | CheckPlayerDocumentTests | HU-02.25 | 1 | `Authorized_roles_check_normalized_documents_and_exclude_the_player(role: "STAFF")` |
| 713 | People | CheckPlayerDocumentTests | HU-02.25 | 1 | `Guardian_only_and_deleted_people_or_players_do_not_reserve_documents` |
| 714 | People | CheckPlayerDocumentTests | HU-02.25 | 2 | `Other_types_are_advisory_and_exact_matches_take_priority` |
| 715 | People | CheckPlayerDocumentTests | HU-02.25 | 3 | `Another_academy_is_isolated` |
| 716 | People | CheckPlayerDocumentTests | HU-02.25 | 3 | `Viewer_cannot_check_a_document` |
| 717 | People | CheckPlayerDocumentTests | HU-02.25 | 3 | `Invalid_documents_are_rejected(type: "XX", number: "30001")` |
| 718 | People | CheckPlayerDocumentTests | HU-02.25 | 3 | `Invalid_documents_are_rejected(type: "TI", number: null)` |
| 719 | People | CheckPlayerDocumentTests | HU-02.25 | 3 | `Invalid_documents_are_rejected(type: "TI", number: "\0")` |
| 720 | Billing | ChargeQueriesTests | HU-05.03 | 1 | `The_statement_groups_what_is_owed_by_player` |
| 721 | Billing | ChargeQueriesTests | HU-05.03 | 2 | `The_statement_has_totals_and_the_last_five_payments` |
| 722 | Billing | ChargeQueriesTests | HU-05.03 | 3 | `A_guardian_without_debt_gets_an_empty_statement` |
| 723 | Billing | ChargeQueriesTests | HU-05.03 | 4 | `The_statement_is_protected` |

## Punta a punta

| Área | Clase | Historias | Pruebas |
|---|---|---|---:|
| General | AnonKeyE2ETests | HU-00.05 | 1 |
| General | EmailE2ETests | HU-01.03 | 2 |
| General | JoinWithInvitationE2ETests | HU-01.12 | 2 |
| General | SupabaseAuthE2ETests | — | 1 |

| # | Área | Clase | Historia | Criterio | Prueba |
|---:|---|---|---|---|---|
| 1 | General | AnonKeyE2ETests | HU-00.05 | 2 | `Anon_key_cannot_read_tenants_through_the_rest_api` |
| 2 | General | EmailE2ETests | HU-01.03 | 6 | `Unreachable_server_is_a_delivery_failure` |
| 3 | General | EmailE2ETests | HU-01.03 | 9 | `Email_reaches_mailpit` |
| 4 | General | JoinWithInvitationE2ETests | HU-01.12 | 7 | `Public_sign_up_is_closed` |
| 5 | General | JoinWithInvitationE2ETests | HU-01.12 | 9 | `Joined_account_signs_in_and_accepts` |
| 6 | General | SupabaseAuthE2ETests | — | — | `Dev_me_returns_claims_of_a_real_supabase_token` |

## Móvil (Jest)

| Área | Clase | Historias | Pruebas |
|---|---|---|---:|
| Móvil | api-client.test.ts | — | 1 |
| Móvil | auth-routing.test.tsx | — | 2 |
| Móvil | charges-summary.test.ts | HU-04.10 | 3 |
| Móvil | consent.test.ts | HU-02.21 | 1 |
| Móvil | enrollment.test.ts | HU-02.17, HU-04.11, HU-04.12 | 4 |
| Móvil | errors.test.ts | — | 3 |
| Móvil | formats.test.ts | HU-02.19 | 2 |
| Móvil | guardian-detail.test.ts | HU-02.14 | 1 |
| Móvil | municipalities.test.ts | HU-01.11 | 5 |
| Móvil | root-layout.test.tsx | — | 1 |
| Móvil | tenant-routing.test.tsx | — | 1 |

| # | Área | Clase | Historia | Criterio | Prueba |
|---:|---|---|---|---|---|
| 1 | Móvil | api-client.test.ts | — | — | `API client › sends the bearer token and the active academy in the tenant route` |
| 2 | Móvil | auth-routing.test.tsx | — | — | `a 401 from the API signs out and shows the login with the session-ended notice` |
| 3 | Móvil | auth-routing.test.tsx | — | — | `without a session, a route in (app) shows the login` |
| 4 | Móvil | charges-summary.test.ts | HU-04.10 | 3 | `charges summary › adds each end of promotion as a new amount` |
| 5 | Móvil | charges-summary.test.ts | HU-04.10 | 3 | `charges summary › shows a package with a promotion` |
| 6 | Móvil | charges-summary.test.ts | HU-04.10 | 3 | `charges summary › shows loose concepts at their list price` |
| 7 | Móvil | consent.test.ts | HU-02.21 | 5 | `consent from the player file › sends the fixed policy version, the chosen channel and the chosen guardian` |
| 8 | Móvil | enrollment.test.ts | HU-02.17 | 3 | `enrollment requests › sends no consent for Aún no` |
| 9 | Móvil | enrollment.test.ts | HU-02.17 | 7 | `enrollment requests › lets an adult give the consent, alone or with a guardian` |
| 10 | Móvil | enrollment.test.ts | HU-04.11 | 5 | `registration with its enrollment › sends what step 3 chose` |
| 11 | Móvil | enrollment.test.ts | HU-04.12 | 4 | `a saved adult who is not a guardian yet › sends their saved data and only the missing phone` |
| 12 | Móvil | errors.test.ts | — | — | `error handling › assigns validation errors to the form fields` |
| 13 | Móvil | errors.test.ts | — | — | `error handling › calls the registered sign-out on a 401` |
| 14 | Móvil | errors.test.ts | — | — | `error handling › translates a known code and shows the trace id for an unknown one` |
| 15 | Móvil | formats.test.ts | HU-02.19 | 11 | `phones are grouped as typed and as read` |
| 16 | Móvil | formats.test.ts | HU-02.19 | 12 | `only numeric documents are read with dots` |
| 17 | Móvil | guardian-detail.test.ts | HU-02.14 | 7 | `a guardian row names the players by relationship` |
| 18 | Móvil | municipalities.test.ts | HU-01.11 | 7 | `municipality list › finds a municipality by name ignoring case` |
| 19 | Móvil | municipalities.test.ts | HU-01.11 | 7 | `municipality list › finds every municipality of a department` |
| 20 | Móvil | municipalities.test.ts | HU-01.11 | 7 | `municipality list › gives every municipality a unique 5-digit code` |
| 21 | Móvil | municipalities.test.ts | HU-01.11 | 7 | `municipality list › ignores accents in the text and in the data` |
| 22 | Móvil | municipalities.test.ts | HU-01.11 | 7 | `municipality list › returns nothing for a text that matches no municipality` |
| 23 | Móvil | root-layout.test.tsx | — | — | `renders the home screen inside the root layout providers` |
| 24 | Móvil | tenant-routing.test.tsx | — | — | `with a session and no active academy, a route in (app) shows select-tenant` |