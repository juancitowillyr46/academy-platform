# 6.3.1 Inventario de pruebas

Lista de cada prueba automatizada del repositorio, para ubicarla por historia y criterio. La estrategia y las marcas están en [6.3](testing.md).

**Cómo se mantiene:** quien crea, renombra o borra una prueba actualiza su fila aquí en el mismo commit, a mano. Una prueba con datos (`[Theory]`) lleva una fila por cada caso, con el nombre que muestra `dotnet test`. Aquí no van resultados: esos los dan cada corrida y el CI.

**Historia y criterio:** los que cita el comentario de la prueba (`// [Int] HU-01.10, criterion 2`); si no cita ninguno, los del comentario o `<summary>` de su clase (en el móvil, del archivo). «—» si no hay cita.

Estado: 763 pruebas al 2026-12-12 (rama de HU-02.17).

## Resumen

| Suite | Proyecto | Marca | Pruebas |
|---|---|---|---:|
| Unitarias | `apps/api/tests/AcademyPlatform.UnitTests` | `[Unit]` | 67 |
| Arquitectura | `apps/api/tests/AcademyPlatform.Architecture.Tests` | `[Arq]` | 66 |
| Integración | `apps/api/tests/AcademyPlatform.Integration.Tests` | `[Int]` | 628 |
| Punta a punta | `apps/api/tests/AcademyPlatform.E2E.Tests` | `[E2E]` | 6 |
| Móvil (Jest) | `apps/mobile/__tests__` | `[Unit]` | 19 |
| **Total** | | | **786** |

## Unitarias

| Área | Clase | Historias | Pruebas |
|---|---|---|---:|
| Billing | EnrollmentPlanTests | HU-04.03 | 5 |
| Billing | PackageItemPolicyTests | HU-04.02 | 1 |
| Conventions | PagedResultTests | — | 2 |
| Conventions | UpperSnakeEnumConverterTests | — | 5 |
| Conventions | ValidatedOptionsTests | — | 2 |
| People | ChangeGuardianLinkValidatorTests | HU-02.04 | 2 |
| People | CorrectPersonValidatorTests | HU-02.10, HU-02.13 | 2 |
| People | LinkGuardianValidatorTests | HU-02.03 | 3 |
| People | RegisterPlayerValidatorTests | HU-02.01, HU-02.23 | 19 |
| People | UpdatePlayerValidatorTests | HU-02.05, HU-02.12, HU-02.19 | 2 |
| Tenancy | InviteMemberValidatorTests | HU-01.03 | 4 |
| Tenancy | RenameTenantValidatorTests | HU-01.10 | 4 |
| Tenancy | SlugGeneratorTests | HU-01.01 | 5 |
| Tenancy | TaxIdCheckDigitTests | HU-01.07 | 4 |
| Tenancy | TenantSaveChangesInterceptorTests | — | 7 |

| # | Área | Clase | Historia | Criterio | Prueba |
|---:|---|---|---|---|---|
| 1 | Billing | EnrollmentPlanTests | HU-04.03 | — | `An_amount_out_of_range_has_no_plan` |
| 2 | Billing | EnrollmentPlanTests | HU-04.03 | 1 | `Prices_are_copied_from_the_package` |
| 3 | Billing | EnrollmentPlanTests | HU-04.03 | 3 | `The_first_charge_is_due_on_the_start_date_or_today(start: "2027-01-01", period: "2027-01", due: "2027-01-10")` |
| 4 | Billing | EnrollmentPlanTests | HU-04.03 | 3 | `The_first_charge_is_due_on_the_start_date_or_today(start: "2027-01-10", period: "2027-01", due: "2027-01-10")` |
| 5 | Billing | EnrollmentPlanTests | HU-04.03 | 3 | `The_first_charge_is_due_on_the_start_date_or_today(start: "2027-02-20", period: "2027-02", due: "2027-02-20")` |
| 6 | Billing | PackageItemPolicyTests | HU-04.02 | 2 | `Promo_months_only_apply_to_monthly_concepts` |
| 7 | Conventions | PagedResultTests | — | — | `Caps_page_size_at_100_and_computes_total_pages` |
| 8 | Conventions | PagedResultTests | — | — | `Empty_list_has_zero_pages` |
| 9 | Conventions | UpperSnakeEnumConverterTests | — | — | `ApplyUpperSnakeEnums_converts_required_and_optional_enums` |
| 10 | Conventions | UpperSnakeEnumConverterTests | — | — | `Converts_both_ways(value: Active, code: "ACTIVE")` |
| 11 | Conventions | UpperSnakeEnumConverterTests | — | — | `Converts_both_ways(value: NotApplicableYet, code: "NOT_APPLICABLE_YET")` |
| 12 | Conventions | UpperSnakeEnumConverterTests | — | — | `Converts_both_ways(value: PastDue, code: "PAST_DUE")` |
| 13 | Conventions | UpperSnakeEnumConverterTests | — | — | `Unknown_value_gives_a_clear_error` |
| 14 | Conventions | ValidatedOptionsTests | — | — | `Startup_fails_naming_the_missing_section` |
| 15 | Conventions | ValidatedOptionsTests | — | — | `Startup_succeeds_when_the_section_is_present` |
| 16 | People | ChangeGuardianLinkValidatorTests | HU-02.04 | 7 | `Each_field_is_checked` |
| 17 | People | ChangeGuardianLinkValidatorTests | — | — | `Self_is_not_allowed` |
| 18 | People | CorrectPersonValidatorTests | HU-02.10 | 4 | `Each_field_is_checked` |
| 19 | People | CorrectPersonValidatorTests | HU-02.13 | 1 | `Every_document_type_is_accepted` |
| 20 | People | LinkGuardianValidatorTests | — | — | `Each_field_is_checked` |
| 21 | People | LinkGuardianValidatorTests | — | — | `Self_is_not_allowed` |
| 22 | People | LinkGuardianValidatorTests | HU-02.03 | 7 | `Valid_requests` |
| 23 | People | RegisterPlayerValidatorTests | HU-02.01 | 3 | `Birth_date_is_required` |
| 24 | People | RegisterPlayerValidatorTests | — | — | `Birth_date_range(date: "1899-12-31", valid: False)` |
| 25 | People | RegisterPlayerValidatorTests | — | — | `Birth_date_range(date: "2026-12-04", valid: True)` |
| 26 | People | RegisterPlayerValidatorTests | — | — | `Birth_date_range(date: "2026-12-05", valid: False)` |
| 27 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "12 345", valid: False)` |
| 28 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "12", valid: False)` |
| 29 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "12.345", valid: False)` |
| 30 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "123", valid: True)` |
| 31 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "AB12345678901234567X", valid: True)` |
| 32 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "AB12345678901234567XY", valid: False)` |
| 33 | People | RegisterPlayerValidatorTests | — | — | `Only_an_adult_is_their_own_guardian(birthDate: "2008-12-04", adult: True)` |
| 34 | People | RegisterPlayerValidatorTests | — | — | `Only_an_adult_is_their_own_guardian(birthDate: "2008-12-05", adult: False)` |
| 35 | People | RegisterPlayerValidatorTests | HU-02.23 | 2, 3 | `Optional_player_data_is_validated` |
| 36 | People | RegisterPlayerValidatorTests | — | — | `Player_and_guardian_are_different_people(type: Cc, number: "ab1", valid: False)` |
| 37 | People | RegisterPlayerValidatorTests | — | — | `Player_and_guardian_are_different_people(type: Ce, number: "AB1", valid: True)` |
| 38 | People | RegisterPlayerValidatorTests | HU-02.23 | 2 | `Positions_at_registration(primary: Forward, others: [Defender, Defender], field: "Player.OtherPositions")` |
| 39 | People | RegisterPlayerValidatorTests | HU-02.23 | 2 | `Positions_at_registration(primary: Forward, others: [Forward], field: "Player.OtherPositions")` |
| 40 | People | RegisterPlayerValidatorTests | HU-02.23 | 2 | `Positions_at_registration(primary: Forward, others: null, field: null)` |
| 41 | People | RegisterPlayerValidatorTests | HU-02.23 | 2 | `Positions_at_registration(primary: null, others: [Forward], field: "Player.PrimaryPosition")` |
| 42 | People | UpdatePlayerValidatorTests | HU-02.05 | 2 | `Positions_and_foot_are_checked` |
| 43 | People | UpdatePlayerValidatorTests | HU-02.12 | 6 | `The_status_is_required` |
| 44 | Tenancy | InviteMemberValidatorTests | HU-01.03 | 3 | `Only_the_owner_role_is_rejected(role: Admin, valid: True)` |
| 45 | Tenancy | InviteMemberValidatorTests | HU-01.03 | 3 | `Only_the_owner_role_is_rejected(role: Owner, valid: False)` |
| 46 | Tenancy | InviteMemberValidatorTests | HU-01.03 | 3 | `Only_the_owner_role_is_rejected(role: Staff, valid: True)` |
| 47 | Tenancy | InviteMemberValidatorTests | HU-01.03 | 3 | `Only_the_owner_role_is_rejected(role: Viewer, valid: True)` |
| 48 | Tenancy | RenameTenantValidatorTests | — | — | `The_name_has_at_most_100_characters_after_trimming` |
| 49 | Tenancy | RenameTenantValidatorTests | HU-01.10 | 2 | `An_empty_name_is_invalid(name: "   ")` |
| 50 | Tenancy | RenameTenantValidatorTests | HU-01.10 | 2 | `An_empty_name_is_invalid(name: "")` |
| 51 | Tenancy | RenameTenantValidatorTests | HU-01.10 | 2 | `An_empty_name_is_invalid(name: null)` |
| 52 | Tenancy | SlugGeneratorTests | HU-01.01 | 5 | `Generates_the_slug_and_the_next_one_when_taken` |
| 53 | Tenancy | SlugGeneratorTests | HU-01.01 | 5 | `Keeps_40_characters_with_the_suffix_and_cuts_at_a_hyphen` |
| 54 | Tenancy | SlugGeneratorTests | HU-01.01 | 5 | `Name_without_letters_or_numbers_has_no_candidates` |
| 55 | Tenancy | SlugGeneratorTests | HU-01.01 | 5 | `Removes_accents_and_joins_hyphens` |
| 56 | Tenancy | SlugGeneratorTests | HU-01.01 | 5 | `Skips_reserved_slugs` |
| 57 | Tenancy | TaxIdCheckDigitTests | HU-01.07 | 8 | `Check_digit_matches(taxId: "800197268", expected: '4')` |
| 58 | Tenancy | TaxIdCheckDigitTests | HU-01.07 | 8 | `Check_digit_matches(taxId: "900000001", expected: '2')` |
| 59 | Tenancy | TaxIdCheckDigitTests | HU-01.07 | 8 | `Check_digit_matches(taxId: "900000003", expected: '7')` |
| 60 | Tenancy | TaxIdCheckDigitTests | HU-01.07 | 8 | `Check_digit_matches(taxId: "901234567", expected: '7')` |
| 61 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Create_assigns_TenantId_from_context_and_overrides_any_value` |
| 62 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Create_without_tenant_throws` |
| 63 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Modifying_TenantId_throws` |
| 64 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Remove_of_entity_from_another_tenant_throws` |
| 65 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Update_and_remove_of_own_tenant_entity_work` |
| 66 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Update_and_remove_with_foreign_Id_and_own_TenantId_do_not_touch_the_foreign_row` |
| 67 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Update_of_unloaded_entity_from_another_tenant_throws` |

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
| Billing | EnrollmentPackageTests | HU-04.01, HU-04.02 | 22 |
| Billing | EnrollmentTests | HU-04.03 | 18 |
| Conventions | EnumCheckVerifierTests | — | 2 |
| Conventions | HostConventionsTests | — | 1 |
| Conventions | JsonConventionsTests | — | 1 |
| Conventions | ProblemDetailsTests | — | 6 |
| OpenApi | OpenApiContractTests | — | 1 |
| OpenApi | OpenApiDocsTests | HU-00.03, HU-00.07 | 4 |
| People | ChangeGuardianLinkTests | HU-02.04, HU-02.13 | 19 |
| People | ConsentTests | HU-02.02 | 26 |
| People | CorrectPersonTests | HU-02.10, HU-02.13 | 21 |
| People | DeletePersonTests | HU-02.03, HU-02.11 | 20 |
| People | GenderAndLeagueCardTests | HU-02.20 | 5 |
| People | LinkGuardianTests | HU-02.03, HU-02.13 | 28 |
| People | RegisterPlayerTests | HU-02.01, HU-02.18, HU-02.23 | 43 |
| People | PlayerPositionsTests | HU-02.05 | 14 |
| People | SearchGuardiansTests | HU-02.14 | 20 |
| People | SearchPlayersTests | HU-02.08, HU-02.13, HU-02.14, HU-02.15, HU-02.16, HU-02.19, HU-02.21 | 33 |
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
| Plataforma | TenantEntitiesAuditTests | HU-00.10 | 8 |
| Tenancy | AcceptInvitationTests | HU-01.04 | 20 |
| Tenancy | CreateTenantTests | HU-01.01 | 26 |
| Tenancy | InvitationTests | HU-01.03, HU-01.13 | 21 |
| Tenancy | InvitePageTests | HU-01.13 | 10 |
| Tenancy | JoinWithInvitationTests | HU-01.12 | 20 |
| Tenancy | LegalProfileTests | HU-01.07 | 37 |
| Tenancy | ListMyTenantsTests | HU-01.02 | 12 |
| Tenancy | MemberTests | HU-01.05 | 24 |
| Tenancy | RenameTenantTests | HU-01.10 | 24 |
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
| 13 | Billing | EnrollmentPackageTests | HU-04.01 | 3, 4 | `A_concept_in_a_package_is_protected` |
| 14 | Billing | EnrollmentPackageTests | HU-04.02 | 4 | `A_deactivated_package_is_not_available` |
| 15 | Billing | EnrollmentPackageTests | HU-04.02 | — | `A_package_is_replaced_and_deleted` |
| 16 | Billing | EnrollmentPackageTests | HU-04.02 | 6 | `A_package_with_a_deactivated_concept_is_not_available` |
| 17 | Billing | EnrollmentPackageTests | HU-04.02 | 9 | `A_price_with_cents_is_rejected` |
| 18 | Billing | EnrollmentPackageTests | HU-04.02 | — | `Another_academy_is_isolated` |
| 19 | Billing | EnrollmentPackageTests | HU-04.02 | 1 | `Creates_an_active_package(role: "ADMIN")` |
| 20 | Billing | EnrollmentPackageTests | HU-04.02 | 1 | `Creates_an_active_package(role: "OWNER")` |
| 21 | Billing | EnrollmentPackageTests | HU-04.02 | — | `Invalid_data_is_rejected(json: "{\"name\":\" \",\"items\":[{\"conceptId\":\"MONTHL"···, field: "name")` |
| 22 | Billing | EnrollmentPackageTests | HU-04.02 | — | `Invalid_data_is_rejected(json: "{\"name\":\"P\",\"items\":[]}", field: "items")` |
| 23 | Billing | EnrollmentPackageTests | HU-04.02 | — | `Invalid_data_is_rejected(json: "{\"name\":\"P\",\"items\":[{\"conceptId\":\"019200"···, field: "items[0].conceptId")` |
| 24 | Billing | EnrollmentPackageTests | HU-04.02 | — | `Invalid_data_is_rejected(json: "{\"name\":\"P\",\"items\":[{\"conceptId\":\"MONTHL"···, field: "items")` |
| 25 | Billing | EnrollmentPackageTests | HU-04.02 | — | `Invalid_data_is_rejected(json: "{\"name\":\"P\",\"items\":[{\"conceptId\":\"MONTHL"···, field: "items[0].price")` |
| 26 | Billing | EnrollmentPackageTests | HU-04.02 | — | `Invalid_data_is_rejected(json: "{\"name\":\"P\",\"items\":[{\"conceptId\":\"MONTHL"···, field: "items[0].price")` |
| 27 | Billing | EnrollmentPackageTests | HU-04.02 | — | `Invalid_data_is_rejected(json: "{\"name\":\"P\",\"items\":[{\"conceptId\":\"MONTHL"···, field: "items[0].promoMonths")` |
| 28 | Billing | EnrollmentPackageTests | HU-04.02 | — | `Invalid_data_is_rejected(json: "{\"name\":\"P\",\"items\":[{\"conceptId\":\"MONTHL"···, field: "items[0].quantity")` |
| 29 | Billing | EnrollmentPackageTests | HU-04.02 | — | `Invalid_data_is_rejected(json: "{\"name\":\"P\",\"items\":[{\"conceptId\":\"ONCE\""···, field: "items[0].promoMonths")` |
| 30 | Billing | EnrollmentPackageTests | HU-04.02 | — | `Invalid_data_is_rejected(json: "{\"name\":\"P\",\"validFrom\":\"2027-02-01\",\"val"···, field: "validTo")` |
| 31 | Billing | EnrollmentPackageTests | HU-04.02 | 3 | `Only_packages_in_their_dates_are_available` |
| 32 | Billing | EnrollmentPackageTests | HU-04.02 | 7 | `Other_roles_cannot_manage_them(role: "STAFF", list: OK, visible: 1)` |
| 33 | Billing | EnrollmentPackageTests | HU-04.02 | 7 | `Other_roles_cannot_manage_them(role: "VIEWER", list: Forbidden, visible: 0)` |
| 34 | Billing | EnrollmentPackageTests | HU-04.02 | 5 | `The_list_brings_the_items` |
| 35 | Billing | EnrollmentTests | HU-04.03 | — | `A_charge_is_not_rewritten_nor_deleted` |
| 36 | Billing | EnrollmentTests | HU-04.03 | 12 | `A_charged_concept_is_protected` |
| 37 | Billing | EnrollmentTests | HU-04.03 | 8 | `A_player_has_one_enrollment` |
| 38 | Billing | EnrollmentTests | HU-04.03 | 7 | `A_player_who_is_not_active_is_rejected(status: "GRADUATED")` |
| 39 | Billing | EnrollmentTests | HU-04.03 | 7 | `A_player_who_is_not_active_is_rejected(status: "INACTIVE")` |
| 40 | Billing | EnrollmentTests | HU-04.03 | 11 | `A_responsible_guardian_is_kept_when_their_last_player_is_deleted` |
| 41 | Billing | EnrollmentTests | HU-04.03 | 3 | `A_wrong_date_or_day_is_rejected(days: -1, billingDay: 5, field: "startDate")` |
| 42 | Billing | EnrollmentTests | HU-04.03 | 3 | `A_wrong_date_or_day_is_rejected(days: 0, billingDay: 0, field: "billingDay")` |
| 43 | Billing | EnrollmentTests | HU-04.03 | 3 | `A_wrong_date_or_day_is_rejected(days: 0, billingDay: 29, field: "billingDay")` |
| 44 | Billing | EnrollmentTests | HU-04.03 | 3 | `A_wrong_date_or_day_is_rejected(days: 90, billingDay: 5, field: "startDate")` |
| 45 | Billing | EnrollmentTests | HU-04.03 | 9 | `An_unavailable_choice_is_rejected` |
| 46 | Billing | EnrollmentTests | HU-04.03 | 14 | `Another_academy_is_isolated` |
| 47 | Billing | EnrollmentTests | HU-04.03 | 6 | `Charges_can_be_assigned_later` |
| 48 | Billing | EnrollmentTests | HU-04.03 | 4, 10 | `Charges_keep_their_prices_and_responsible` |
| 49 | Billing | EnrollmentTests | HU-04.03 | 1, 13 | `Enrolls_with_a_package` |
| 50 | Billing | EnrollmentTests | HU-04.03 | 2, 3, 5 | `Enrolls_with_loose_concepts` |
| 51 | Billing | EnrollmentTests | HU-04.03 | 11 | `Players_and_guardians_with_charges_are_not_deleted` |
| 52 | Billing | EnrollmentTests | HU-04.03 | 13 | `Viewers_see_no_enrollment` |
| 53 | Conventions | EnumCheckVerifierTests | — | — | `Differences_name_the_enum_column_and_value` |
| 54 | Conventions | EnumCheckVerifierTests | — | — | `Matching_enum_and_check_have_no_differences` |
| 55 | Conventions | HostConventionsTests | — | — | `The_real_host_answers_unknown_routes_with_problem_details` |
| 56 | Conventions | JsonConventionsTests | — | — | `Json_uses_camel_case_upper_snake_enums_iso_dates_and_string_ids` |
| 57 | Conventions | ProblemDetailsTests | — | — | `Business_error_is_translated_by_ToProblem` |
| 58 | Conventions | ProblemDetailsTests | — | — | `Exception_gives_500_without_stack_trace_or_sql` |
| 59 | Conventions | ProblemDetailsTests | — | — | `Invalid_data_gives_400_validation_error_with_errors_per_field` |
| 60 | Conventions | ProblemDetailsTests | — | — | `Malformed_json_gives_400_validation_error` |
| 61 | Conventions | ProblemDetailsTests | — | — | `Method_not_allowed_gives_405_problem` |
| 62 | Conventions | ProblemDetailsTests | — | — | `Unknown_route_gives_404_problem` |
| 63 | OpenApi | OpenApiContractTests | — | — | `Versioned_contract_matches_the_generated_document` |
| 64 | OpenApi | OpenApiDocsTests | — | — | `Document_declares_bearer_applies_it_to_protected_endpoints_and_documents_problem_details` |
| 65 | OpenApi | OpenApiDocsTests | — | — | `Documentation_is_not_exposed_in_production(path: "/openapi/v1.json")` |
| 66 | OpenApi | OpenApiDocsTests | — | — | `Documentation_is_not_exposed_in_production(path: "/scalar")` |
| 67 | OpenApi | OpenApiDocsTests | HU-00.03, HU-00.07 | 2 | `Dev_me_is_documented_as_protected_with_bearer_and_401_problem_details` |
| 68 | People | ChangeGuardianLinkTests | HU-02.04 | — | `A_failure_changes_nothing` |
| 69 | People | ChangeGuardianLinkTests | HU-02.04 | — | `A_known_minor_is_not_made_primary` |
| 70 | People | ChangeGuardianLinkTests | HU-02.04 | — | `A_session_is_required` |
| 71 | People | ChangeGuardianLinkTests | HU-02.04 | — | `An_unknown_link_is_not_found` |
| 72 | People | ChangeGuardianLinkTests | HU-02.04 | — | `An_unknown_relationship_is_rejected` |
| 73 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Another_academy_is_isolated` |
| 74 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Changes_only_the_data_sent` |
| 75 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Changes_the_primary(role: "ADMIN")` |
| 76 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Changes_the_primary(role: "OWNER")` |
| 77 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Invalid_data(json: "{\"isPrimary\":false}", field: "isPrimary")` |
| 78 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Invalid_data(json: "{\"relationship\":\"SELF\"}", field: "relationship")` |
| 79 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Invalid_data(json: "{}", field: "body")` |
| 80 | People | ChangeGuardianLinkTests | HU-02.13 | 4 | `Notifications_need_the_guardian_phone` |
| 81 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Other_roles_cannot_change(role: "STAFF")` |
| 82 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Other_roles_cannot_change(role: "VIEWER")` |
| 83 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Self_is_not_removed` |
| 84 | People | ChangeGuardianLinkTests | HU-02.04 | — | `The_audit_log_says_which_links_changed` |
| 85 | People | ChangeGuardianLinkTests | HU-02.04 | — | `The_current_primary_changes_nothing` |
| 86 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Two_changes_at_once_keep_one_primary` |
| 87 | People | ConsentTests | HU-02.02 | — | `A_session_is_required` |
| 88 | People | ConsentTests | HU-02.02 | — | `Adults_authorize_for_themselves_and_minors_never_do` |
| 89 | People | ConsentTests | HU-02.02 | — | `An_active_consent_is_not_repeated` |
| 90 | People | ConsentTests | HU-02.02 | — | `An_unlinked_guardian_cannot_authorize` |
| 91 | People | ConsentTests | HU-02.02 | — | `Another_academy_is_isolated` |
| 92 | People | ConsentTests | HU-02.02 | — | `Changes_are_audited` |
| 93 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "channel", value: null)` |
| 94 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "grantedByPersonId", value: null)` |
| 95 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "policyVersion", value: "1 0")` |
| 96 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "policyVersion", value: "123456789012345678901")` |
| 97 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "policyVersion", value: null)` |
| 98 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "purpose", value: "HEALTH")` |
| 99 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "purpose", value: null)` |
| 100 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "subjectPersonId", value: null)` |
| 101 | People | ConsentTests | HU-02.02 | — | `Permissions` |
| 102 | People | ConsentTests | HU-02.02 | — | `Registers_the_consent_of_a_linked_guardian(role: "ADMIN", purpose: "IMAGES", channel: "PAPER")` |
| 103 | People | ConsentTests | HU-02.02 | — | `Registers_the_consent_of_a_linked_guardian(role: "OWNER", purpose: "GENERAL", channel: "APP")` |
| 104 | People | ConsentTests | HU-02.02 | — | `Registers_the_consent_of_a_linked_guardian(role: "STAFF", purpose: "GENERAL", channel: "WHATSAPP")` |
| 105 | People | ConsentTests | HU-02.02 | — | `Revoked_consents_can_be_granted_again_and_the_list_shows_both` |
| 106 | People | ConsentTests | HU-02.02 | — | `Revokes_once_without_deleting(role: "ADMIN")` |
| 107 | People | ConsentTests | HU-02.02 | — | `Revokes_once_without_deleting(role: "OWNER")` |
| 108 | People | ConsentTests | HU-02.02 | — | `Saved_consents_are_immutable` |
| 109 | People | ConsentTests | HU-02.02 | — | `The_list_needs_a_person` |
| 110 | People | ConsentTests | HU-02.02 | — | `The_same_consent_at_once` |
| 111 | People | ConsentTests | HU-02.02 | — | `Two_revocations_at_once` |
| 112 | People | ConsentTests | HU-02.02 | — | `Unknown_people_and_consents_are_not_found` |
| 113 | People | CorrectPersonTests | HU-02.10 | — | `A_document_belongs_to_one_person` |
| 114 | People | CorrectPersonTests | HU-02.10 | — | `A_failure_changes_nothing` |
| 115 | People | CorrectPersonTests | HU-02.10 | — | `A_session_is_required` |
| 116 | People | CorrectPersonTests | HU-02.10 | — | `Another_academy_is_isolated` |
| 117 | People | CorrectPersonTests | HU-02.10 | — | `Corrects_the_data_sent(role: "ADMIN")` |
| 118 | People | CorrectPersonTests | HU-02.10 | — | `Corrects_the_data_sent(role: "OWNER")` |
| 119 | People | CorrectPersonTests | HU-02.10 | — | `Guardians_and_grantors_stay_adults` |
| 120 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"birthDate\":\"1899-12-31\"}", field: "birthDate")` |
| 121 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"birthDate\":\"2999-01-01\"}", field: "birthDate")` |
| 122 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"documentNumber\":\"1.088\"}", field: "documentNumber")` |
| 123 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"email\":\"correo\"}", field: "email")` |
| 124 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"firstName\":\"\"}", field: "firstName")` |
| 125 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"lastName\":\"Pérez\\u0000\"}", field: "lastName")` |
| 126 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"phone\":\"3101234567\"}", field: "phone")` |
| 127 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{}", field: "body")` |
| 128 | People | CorrectPersonTests | HU-02.13 | 1 | `Migrant_documents_are_accepted` |
| 129 | People | CorrectPersonTests | HU-02.10 | — | `Only_players_and_guardians_are_found` |
| 130 | People | CorrectPersonTests | HU-02.10 | — | `Other_roles_cannot_correct(role: "STAFF")` |
| 131 | People | CorrectPersonTests | HU-02.10 | — | `Other_roles_cannot_correct(role: "VIEWER")` |
| 132 | People | CorrectPersonTests | HU-02.10 | — | `The_audit_log_hides_personal_data` |
| 133 | People | CorrectPersonTests | HU-02.10 | — | `Two_corrections_at_once_keep_both_fields` |
| 134 | People | DeletePersonTests | HU-02.11 | — | `A_deleted_document_can_be_registered_again` |
| 135 | People | DeletePersonTests | HU-02.03 | 10 | `A_deleted_guardian_document_can_be_linked_again` |
| 136 | People | DeletePersonTests | HU-02.11 | — | `A_failure_changes_nothing` |
| 137 | People | DeletePersonTests | HU-02.11 | — | `A_guardian_in_use_is_not_deleted` |
| 138 | People | DeletePersonTests | HU-02.11 | — | `A_person_with_the_other_role_is_not_deleted` |
| 139 | People | DeletePersonTests | HU-02.11 | — | `A_session_is_required` |
| 140 | People | DeletePersonTests | HU-02.11 | — | `Active_consents_block_deleting_a_player` |
| 141 | People | DeletePersonTests | HU-02.11 | — | `Another_academy_is_isolated` |
| 142 | People | DeletePersonTests | HU-02.11 | — | `Deletes_a_guardian_without_players(role: "ADMIN")` |
| 143 | People | DeletePersonTests | HU-02.11 | — | `Deletes_a_guardian_without_players(role: "OWNER")` |
| 144 | People | DeletePersonTests | HU-02.11 | — | `Deletes_a_player(role: "ADMIN")` |
| 145 | People | DeletePersonTests | HU-02.11 | — | `Deletes_a_player(role: "OWNER")` |
| 146 | People | DeletePersonTests | HU-02.11 | — | `Deleting_and_consenting_at_once_leave_no_consent_of_a_deleted_player` |
| 147 | People | DeletePersonTests | HU-02.11 | — | `Deleting_and_linking_a_guardian_at_once_leave_no_link_to_a_deleted_person` |
| 148 | People | DeletePersonTests | HU-02.11 | — | `Deleting_and_linking_a_player_at_once_leave_no_link_to_a_deleted_person` |
| 149 | People | DeletePersonTests | HU-02.11 | — | `Guardians_left_without_players_are_deleted_with_the_player` |
| 150 | People | DeletePersonTests | HU-02.11 | — | `Missing_or_deleted_people_are_not_found` |
| 151 | People | DeletePersonTests | HU-02.11 | — | `Other_roles_cannot_delete(role: "STAFF")` |
| 152 | People | DeletePersonTests | HU-02.11 | — | `Other_roles_cannot_delete(role: "VIEWER")` |
| 153 | People | DeletePersonTests | HU-02.11 | — | `The_audit_log_keeps_who_and_when_without_personal_data` |
| 154 | People | GenderAndLeagueCardTests | HU-02.20 | 4 | `Another_academy_is_isolated` |
| 155 | People | GenderAndLeagueCardTests | HU-02.20 | 1 | `Saves_the_gender(role: "ADMIN")` |
| 156 | People | GenderAndLeagueCardTests | HU-02.20 | 1 | `Saves_the_gender(role: "OWNER")` |
| 157 | People | GenderAndLeagueCardTests | HU-02.20 | 2 | `Saves_the_league_card` |
| 158 | People | GenderAndLeagueCardTests | HU-02.20 | 3 | `The_file_shows_them_except_to_viewers` |
| 159 | People | LinkGuardianTests | HU-02.03 | — | `A_failure_leaves_nothing` |
| 160 | People | LinkGuardianTests | HU-02.03 | — | `A_guardian_is_linked_once` |
| 161 | People | LinkGuardianTests | HU-02.13 | 3 | `A_new_guardian_without_notifications_needs_no_phone` |
| 162 | People | LinkGuardianTests | HU-02.03 | — | `A_session_is_required` |
| 163 | People | LinkGuardianTests | HU-02.03 | — | `A_viewer_cannot_link` |
| 164 | People | LinkGuardianTests | HU-02.03 | — | `Another_academy_is_isolated` |
| 165 | People | LinkGuardianTests | HU-02.03 | — | `Existing_people_are_reused_without_changes` |
| 166 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "documentNumber", value: "1.088")` |
| 167 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "documentType", value: null)` |
| 168 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "email", value: "correo")` |
| 169 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "existingGuardianId", value: "0199aaaa-0000-7000-8000-000000000001")` |
| 170 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "firstName", value: null)` |
| 171 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "lastName", value: "Pérez\0")` |
| 172 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "phone", value: "3101234567")` |
| 173 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "relationship", value: null)` |
| 174 | People | LinkGuardianTests | HU-02.03 | — | `Links_a_new_guardian(role: "ADMIN")` |
| 175 | People | LinkGuardianTests | HU-02.03 | — | `Links_a_new_guardian(role: "OWNER")` |
| 176 | People | LinkGuardianTests | HU-02.03 | — | `Links_a_new_guardian(role: "STAFF")` |
| 177 | People | LinkGuardianTests | HU-02.03 | — | `Notifications_can_be_off` |
| 178 | People | LinkGuardianTests | HU-02.13 | 4 | `Notifications_need_the_guardian_phone` |
| 179 | People | LinkGuardianTests | HU-02.03 | — | `Players_of_any_status(status: "ACTIVE")` |
| 180 | People | LinkGuardianTests | HU-02.03 | — | `Players_of_any_status(status: "GRADUATED")` |
| 181 | People | LinkGuardianTests | HU-02.03 | — | `Players_of_any_status(status: "INACTIVE")` |
| 182 | People | LinkGuardianTests | HU-02.03 | — | `The_audit_log_hides_personal_data` |
| 183 | People | LinkGuardianTests | HU-02.03 | — | `The_guardian_is_another_adult` |
| 184 | People | LinkGuardianTests | HU-02.03 | — | `The_same_link_at_once(isNew: False)` |
| 185 | People | LinkGuardianTests | HU-02.03 | — | `The_same_link_at_once(isNew: True)` |
| 186 | People | LinkGuardianTests | HU-02.03 | — | `Unknown_player_or_guardian_is_not_found` |
| 187 | People | PlayerPositionsTests | — | — | `A_session_is_required` |
| 188 | People | PlayerPositionsTests | HU-02.05 | 5, 6 | `Another_academy_is_isolated` |
| 189 | People | PlayerPositionsTests | HU-02.05 | 2 | `Invalid_positions_change_nothing(reason: "others without primary", json: "{\"primaryPosition\":null,\"otherPositions\":[\"FO"···, field: "primaryPosition")` |
| 190 | People | PlayerPositionsTests | HU-02.05 | 2 | `Invalid_positions_change_nothing(reason: "out of the list", json: "{\"primaryPosition\":\"LIBERO\",\"otherPositions\""···, field: null)` |
| 191 | People | PlayerPositionsTests | HU-02.05 | 2 | `Invalid_positions_change_nothing(reason: "primary alone", json: "{\"primaryPosition\":\"DEFENDER\"}", field: "otherPositions")` |
| 192 | People | PlayerPositionsTests | HU-02.05 | 2 | `Invalid_positions_change_nothing(reason: "primary among others", json: "{\"primaryPosition\":\"DEFENDER\",\"otherPositions"···, field: "otherPositions")` |
| 193 | People | PlayerPositionsTests | HU-02.05 | 2 | `Invalid_positions_change_nothing(reason: "repeated", json: "{\"primaryPosition\":\"DEFENDER\",\"otherPositions"···, field: "otherPositions")` |
| 194 | People | PlayerPositionsTests | HU-02.05 | 5 | `Other_roles_cannot_change_them(role: "STAFF")` |
| 195 | People | PlayerPositionsTests | HU-02.05 | 5 | `Other_roles_cannot_change_them(role: "VIEWER")` |
| 196 | People | PlayerPositionsTests | HU-02.05 | 1 | `Saves_replaces_and_removes_the_positions(role: "ADMIN")` |
| 197 | People | PlayerPositionsTests | HU-02.05 | 1 | `Saves_replaces_and_removes_the_positions(role: "OWNER")` |
| 198 | People | PlayerPositionsTests | HU-02.05 | 3 | `The_dominant_foot_is_saved_and_kept` |
| 199 | People | PlayerPositionsTests | HU-02.05 | 4 | `The_file_has_the_positions_and_the_foot(role: "OWNER")` |
| 200 | People | PlayerPositionsTests | HU-02.05 | 4 | `The_file_has_the_positions_and_the_foot(role: "VIEWER")` |
| 201 | People | RegisterPlayerTests | HU-02.18 | 4 | `A_deadlock_is_retried` |
| 202 | People | RegisterPlayerTests | HU-02.01 | — | `A_failure_leaves_nothing` |
| 203 | People | RegisterPlayerTests | HU-02.01 | — | `A_player_is_registered_once` |
| 204 | People | RegisterPlayerTests | HU-02.23 | 4 | `A_registered_guardian_needs_a_phone(byId: False)` |
| 205 | People | RegisterPlayerTests | HU-02.23 | 4 | `A_registered_guardian_needs_a_phone(byId: True)` |
| 206 | People | RegisterPlayerTests | HU-02.18 | 4 | `A_repeated_deadlock_saves_nothing` |
| 207 | People | RegisterPlayerTests | HU-02.23 | 3 | `A_self_guardian_needs_a_phone` |
| 208 | People | RegisterPlayerTests | HU-02.01 | — | `A_session_is_required` |
| 209 | People | RegisterPlayerTests | HU-02.01 | — | `A_viewer_cannot_register` |
| 210 | People | RegisterPlayerTests | HU-02.01 | — | `Ambiguous_guardian` |
| 211 | People | RegisterPlayerTests | HU-02.01 | — | `An_adult_is_their_own_guardian` |
| 212 | People | RegisterPlayerTests | HU-02.01 | — | `An_unknown_guardian_is_not_found` |
| 213 | People | RegisterPlayerTests | HU-02.01 | — | `Another_academy_is_isolated` |
| 214 | People | RegisterPlayerTests | HU-02.18 | 3 | `Another_database_error_is_not_hidden` |
| 215 | People | RegisterPlayerTests | HU-02.01 | — | `Existing_people_are_reused_without_changes` |
| 216 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "documentNumber", value: null)` |
| 217 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "documentType", value: null)` |
| 218 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "email", value: "correo")` |
| 219 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "firstName", value: null)` |
| 220 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "phone", value: "3101234567")` |
| 221 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "phone", value: null)` |
| 222 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "birthDate", value: "2999-01-01")` |
| 223 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "birthDate", value: null)` |
| 224 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "documentNumber", value: "1.088")` |
| 225 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "documentType", value: null)` |
| 226 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "firstName", value: null)` |
| 227 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "lastName", value: "Pérez\0")` |
| 228 | People | RegisterPlayerTests | HU-02.23 | 2 | `Invalid_data(part: "player", field: "phone", value: "3101234567")` |
| 229 | People | RegisterPlayerTests | HU-02.01 | — | `Join_date_uses_the_time_zone_of_the_academy(timezone: "Pacific/Kiritimati")` |
| 230 | People | RegisterPlayerTests | HU-02.01 | — | `Join_date_uses_the_time_zone_of_the_academy(timezone: "Pacific/Pago_Pago")` |
| 231 | People | RegisterPlayerTests | HU-02.01 | — | `Minors_need_another_adult` |
| 232 | People | RegisterPlayerTests | HU-02.01 | — | `Missing_parts(part: "guardian")` |
| 233 | People | RegisterPlayerTests | HU-02.01 | — | `Missing_parts(part: "player")` |
| 234 | People | RegisterPlayerTests | HU-02.01 | — | `Missing_parts(part: "relationship")` |
| 235 | People | RegisterPlayerTests | HU-02.01 | — | `Registers_a_player_with_a_new_guardian(role: "ADMIN")` |
| 236 | People | RegisterPlayerTests | HU-02.01 | — | `Registers_a_player_with_a_new_guardian(role: "OWNER")` |
| 237 | People | RegisterPlayerTests | HU-02.01 | — | `Registers_a_player_with_a_new_guardian(role: "STAFF")` |
| 238 | People | RegisterPlayerTests | HU-02.23 | 1, 6 | `Registers_every_enrollment_field` |
| 239 | People | RegisterPlayerTests | HU-02.23 | 5 | `Saved_data_is_only_completed` |
| 240 | People | RegisterPlayerTests | HU-02.01 | — | `The_audit_log_hides_personal_data` |
| 241 | People | RegisterPlayerTests | HU-02.23 | 2 | `The_join_date_is_not_before_the_birth_date` |
| 242 | People | RegisterPlayerTests | HU-02.18 | 2 | `The_same_new_guardian_at_once` |
| 243 | People | RegisterPlayerTests | HU-02.18 | 1 | `The_same_player_at_once` |
| 244 | People | SearchGuardiansTests | — | — | `A_session_is_required` |
| 245 | People | SearchGuardiansTests | HU-02.14 | 6 | `Deleted_unknown_and_other_academy_guardians_are_not_found` |
| 246 | People | SearchGuardiansTests | HU-02.14 | 1 | `Every_role_searches_guardians_by_name(role: "ADMIN")` |
| 247 | People | SearchGuardiansTests | HU-02.14 | 1 | `Every_role_searches_guardians_by_name(role: "OWNER")` |
| 248 | People | SearchGuardiansTests | HU-02.14 | 1 | `Every_role_searches_guardians_by_name(role: "STAFF")` |
| 249 | People | SearchGuardiansTests | HU-02.14 | 1 | `Every_role_searches_guardians_by_name(role: "VIEWER")` |
| 250 | People | SearchGuardiansTests | HU-02.14 | 2 | `Invalid_or_forbidden_searches(role: "STAFF", query: "documentNumber=42123456", status: BadRequest, code: "VALIDATION_ERROR")` |
| 251 | People | SearchGuardiansTests | HU-02.14 | 2 | `Invalid_or_forbidden_searches(role: "STAFF", query: "documentType=CC", status: BadRequest, code: "VALIDATION_ERROR")` |
| 252 | People | SearchGuardiansTests | HU-02.14 | 2 | `Invalid_or_forbidden_searches(role: "STAFF", query: "documentType=XX&documentNumber=42123456", status: BadRequest, code: "VALIDATION_ERROR")` |
| 253 | People | SearchGuardiansTests | HU-02.14 | 2 | `Invalid_or_forbidden_searches(role: "STAFF", query: "search=%00", status: BadRequest, code: "VALIDATION_ERROR")` |
| 254 | People | SearchGuardiansTests | HU-02.14 | 2 | `Invalid_or_forbidden_searches(role: "VIEWER", query: "documentType=CC&documentNumber=42123456", status: Forbidden, code: "INSUFFICIENT_ROLE")` |
| 255 | People | SearchGuardiansTests | HU-02.14 | 3, 5 | `Profile_has_contact_and_players(role: "ADMIN", seesPrivateData: True)` |
| 256 | People | SearchGuardiansTests | HU-02.14 | 3, 5 | `Profile_has_contact_and_players(role: "OWNER", seesPrivateData: True)` |
| 257 | People | SearchGuardiansTests | HU-02.14 | 3, 5 | `Profile_has_contact_and_players(role: "STAFF", seesPrivateData: True)` |
| 258 | People | SearchGuardiansTests | HU-02.14 | 3, 5 | `Profile_has_contact_and_players(role: "VIEWER", seesPrivateData: False)` |
| 259 | People | SearchGuardiansTests | HU-02.14 | 2 | `The_exact_document_finds_the_guardian(role: "ADMIN")` |
| 260 | People | SearchGuardiansTests | HU-02.14 | 2 | `The_exact_document_finds_the_guardian(role: "OWNER")` |
| 261 | People | SearchGuardiansTests | HU-02.14 | 2 | `The_exact_document_finds_the_guardian(role: "STAFF")` |
| 262 | People | SearchGuardiansTests | HU-02.14 | 1 | `The_search_finds_the_complete_document(role: "STAFF", found: 1)` |
| 263 | People | SearchGuardiansTests | HU-02.14 | 1 | `The_search_finds_the_complete_document(role: "VIEWER", found: 0)` |
| 264 | People | SearchPlayersTests | HU-02.08 | — | `A_session_is_required` |
| 265 | People | SearchPlayersTests | HU-02.08 | — | `Every_role_searches_by_part_of_the_name(role: "ADMIN")` |
| 266 | People | SearchPlayersTests | HU-02.08 | — | `Every_role_searches_by_part_of_the_name(role: "OWNER")` |
| 267 | People | SearchPlayersTests | HU-02.08 | — | `Every_role_searches_by_part_of_the_name(role: "STAFF")` |
| 268 | People | SearchPlayersTests | HU-02.08 | — | `Every_role_searches_by_part_of_the_name(role: "VIEWER")` |
| 269 | People | SearchPlayersTests | HU-02.08 | — | `Filters_by_status(query: "", expected: "A,G,I")` |
| 270 | People | SearchPlayersTests | HU-02.08 | — | `Filters_by_status(query: "status=", expected: "A,G,I")` |
| 271 | People | SearchPlayersTests | HU-02.08 | — | `Filters_by_status(query: "status=ACTIVE,GRADUATED", expected: "A,G")` |
| 272 | People | SearchPlayersTests | HU-02.08 | — | `Filters_by_status(query: "status=INACTIVE", expected: "I")` |
| 273 | People | SearchPlayersTests | HU-02.08 | — | `Invalid_parameters_are_rejected(query: "search=a%00b")` |
| 274 | People | SearchPlayersTests | HU-02.08 | — | `Invalid_parameters_are_rejected(query: "status=0")` |
| 275 | People | SearchPlayersTests | HU-02.08 | — | `Invalid_parameters_are_rejected(query: "status=ACTIVE,")` |
| 276 | People | SearchPlayersTests | HU-02.08 | — | `Invalid_parameters_are_rejected(query: "status=OTHER")` |
| 277 | People | SearchPlayersTests | HU-02.08 | — | `Only_players_are_listed` |
| 278 | People | SearchPlayersTests | HU-02.08 | — | `Order_is_stable_between_pages` |
| 279 | People | SearchPlayersTests | HU-02.08 | — | `Players_of_another_academy_are_not_visible` |
| 280 | People | SearchPlayersTests | HU-02.16, HU-02.13, HU-02.14 | 3, 4, 5 (HU-02.16); 2 (HU-02.13); 4 (HU-02.14) | `Profile_has_guardians_and_balance_and_hides_private_data_from_viewers(role: "ADMIN", seesPrivateData: True)` |
| 281 | People | SearchPlayersTests | HU-02.16, HU-02.13, HU-02.14 | 3, 4, 5 (HU-02.16); 2 (HU-02.13); 4 (HU-02.14) | `Profile_has_guardians_and_balance_and_hides_private_data_from_viewers(role: "OWNER", seesPrivateData: True)` |
| 282 | People | SearchPlayersTests | HU-02.16, HU-02.13, HU-02.14 | 3, 4, 5 (HU-02.16); 2 (HU-02.13); 4 (HU-02.14) | `Profile_has_guardians_and_balance_and_hides_private_data_from_viewers(role: "STAFF", seesPrivateData: True)` |
| 283 | People | SearchPlayersTests | HU-02.16, HU-02.13, HU-02.14 | 3, 4, 5 (HU-02.16); 2 (HU-02.13); 4 (HU-02.14) | `Profile_has_guardians_and_balance_and_hides_private_data_from_viewers(role: "VIEWER", seesPrivateData: False)` |
| 284 | People | SearchPlayersTests | HU-02.21 | 1 | `Profile_has_the_active_consent` |
| 285 | People | SearchPlayersTests | HU-02.08 | — | `Search_has_a_maximum_length(length: 100, status: OK)` |
| 286 | People | SearchPlayersTests | HU-02.08 | — | `Search_has_a_maximum_length(length: 101, status: BadRequest)` |
| 287 | People | SearchPlayersTests | HU-02.15 | 7 | `Search_has_age_and_consent_and_filters_players_without_consent` |
| 288 | People | SearchPlayersTests | HU-02.08 | — | `Staff_search_by_the_complete_document(role: "ADMIN")` |
| 289 | People | SearchPlayersTests | HU-02.08 | — | `Staff_search_by_the_complete_document(role: "OWNER")` |
| 290 | People | SearchPlayersTests | HU-02.08 | — | `Staff_search_by_the_complete_document(role: "STAFF")` |
| 291 | People | SearchPlayersTests | HU-02.08 | — | `Unknown_player_is_not_found` |
| 292 | People | SearchPlayersTests | HU-02.08 | — | `Viewers_do_not_find_players_by_document` |
| 293 | People | SearchPlayersTests | HU-02.08 | — | `Wildcards_are_literal(search: "%", expected: "N Uno%")` |
| 294 | People | SearchPlayersTests | HU-02.08 | — | `Wildcards_are_literal(search: "\\", expected: "N Tres\\")` |
| 295 | People | SearchPlayersTests | HU-02.08 | — | `Wildcards_are_literal(search: "_", expected: "N Dos_")` |
| 296 | People | SearchPlayersTests | HU-02.08 | — | `Words_are_found_in_any_order` |
| 297 | People | UnlinkGuardianTests | HU-02.09 | — | `A_failure_changes_nothing` |
| 298 | People | UnlinkGuardianTests | HU-02.09 | — | `A_session_is_required` |
| 299 | People | UnlinkGuardianTests | HU-02.09 | — | `Active_consents_block_the_unlink` |
| 300 | People | UnlinkGuardianTests | HU-02.09 | — | `An_unknown_link_is_not_found` |
| 301 | People | UnlinkGuardianTests | HU-02.09 | — | `An_unlinked_guardian_can_be_linked_again` |
| 302 | People | UnlinkGuardianTests | HU-02.09 | — | `Another_academy_is_isolated` |
| 303 | People | UnlinkGuardianTests | HU-02.09 | — | `Other_roles_cannot_unlink(role: "STAFF")` |
| 304 | People | UnlinkGuardianTests | HU-02.09 | — | `Other_roles_cannot_unlink(role: "VIEWER")` |
| 305 | People | UnlinkGuardianTests | HU-02.09 | — | `The_audit_log_keeps_the_whole_link` |
| 306 | People | UnlinkGuardianTests | HU-02.09 | — | `The_primary_is_not_unlinked` |
| 307 | People | UnlinkGuardianTests | HU-02.09 | — | `Unlinking_and_consenting_at_once_leave_no_stray_consent` |
| 308 | People | UnlinkGuardianTests | HU-02.09 | — | `Unlinking_and_making_primary_at_once_keep_one_primary` |
| 309 | People | UnlinkGuardianTests | HU-02.09 | — | `Unlinks_a_guardian(role: "ADMIN")` |
| 310 | People | UnlinkGuardianTests | HU-02.09 | — | `Unlinks_a_guardian(role: "OWNER")` |
| 311 | People | UpdatePlayerTests | HU-02.12 | — | `A_failure_changes_nothing` |
| 312 | People | UpdatePlayerTests | HU-02.12 | — | `A_session_is_required` |
| 313 | People | UpdatePlayerTests | HU-02.12 | — | `Another_academy_is_isolated` |
| 314 | People | UpdatePlayerTests | HU-02.12 | — | `Changes_the_status(role: "ADMIN")` |
| 315 | People | UpdatePlayerTests | HU-02.12 | — | `Changes_the_status(role: "OWNER")` |
| 316 | People | UpdatePlayerTests | HU-02.19 | 5 | `Corrects_the_date_the_player_joined` |
| 317 | People | UpdatePlayerTests | HU-02.12 | — | `Invalid_status(json: "{\"status\":\"RETIRED\"}", namesTheField: False)` |
| 318 | People | UpdatePlayerTests | HU-02.12 | — | `Invalid_status(json: "{\"status\":null}", namesTheField: True)` |
| 319 | People | UpdatePlayerTests | HU-02.12 | — | `Invalid_status(json: "{}", namesTheField: True)` |
| 320 | People | UpdatePlayerTests | HU-02.12 | — | `Only_players_are_found` |
| 321 | People | UpdatePlayerTests | HU-02.12 | — | `Other_roles_cannot_change_it(role: "STAFF")` |
| 322 | People | UpdatePlayerTests | HU-02.12 | — | `Other_roles_cannot_change_it(role: "VIEWER")` |
| 323 | People | UpdatePlayerTests | HU-02.12 | — | `The_audit_log_keeps_the_change` |
| 324 | People | UpdatePlayerTests | HU-02.12 | — | `The_same_status_changes_nothing` |
| 325 | Plataforma | AppApiRoleTests | — | — | `Api_connects_as_app_api_and_does_not_bypass_rls` |
| 326 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `App_api_cannot_update_or_delete_audit_logs(sql: "delete from public.audit_logs")` |
| 327 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `App_api_cannot_update_or_delete_audit_logs(sql: "update public.audit_logs set entity = 'x'")` |
| 328 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Audit_logs_are_isolated_per_academy` |
| 329 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Audit_logs_record_create_update_and_delete_with_before_and_after` |
| 330 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Columns_marked_AuditIgnore_are_redacted_in_audit_logs` |
| 331 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Create_and_update_fill_audit_columns_from_the_current_user` |
| 332 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `EF_rejects_modified_or_deleted_AuditLog(modify: False, sync: False)` |
| 333 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `EF_rejects_modified_or_deleted_AuditLog(modify: False, sync: True)` |
| 334 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `EF_rejects_modified_or_deleted_AuditLog(modify: True, sync: False)` |
| 335 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `EF_rejects_modified_or_deleted_AuditLog(modify: True, sync: True)` |
| 336 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Forged_remove_with_B_id_and_A_tenant_leaves_B_intact_and_writes_no_audit_row` |
| 337 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Ignoring_only_SoftDelete_shows_own_deleted_rows_and_never_other_academies` |
| 338 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Member_of_A_cannot_update_or_delete_a_row_of_B_by_id` |
| 339 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Physical_delete_is_rejected_for_app_api(table: "audit_logs")` |
| 340 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Physical_delete_is_rejected_for_app_api(table: "tenant_invitations")` |
| 341 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Physical_delete_is_rejected_for_app_api(table: "tenant_members")` |
| 342 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Physical_delete_is_rejected_for_app_api(table: "test_items")` |
| 343 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Remove_is_a_soft_delete_hidden_from_lists_and_by_id` |
| 344 | Plataforma | AuditAndSoftDeleteTests | HU-04.05 | 2 | `Worker_without_user_is_recorded_as_SYSTEM` |
| 345 | Plataforma | AuthenticationTests | — | — | `Dev_me_returns_404_in_Production` |
| 346 | Plataforma | AuthenticationTests | — | — | `Protected_endpoint_returns_401_UNAUTHENTICATED_for_invalid_token(caso: "expired", token: Func`1 { Method = System.String <get_InvalidTokens>b__4_1(), Target = <>c { } })` |
| 347 | Plataforma | AuthenticationTests | — | — | `Protected_endpoint_returns_401_UNAUTHENTICATED_for_invalid_token(caso: "no token", token: Func`1 { Method = System.String <get_InvalidTokens>b__4_0(), Target = <>c { } })` |
| 348 | Plataforma | AuthenticationTests | — | — | `Protected_endpoint_returns_401_UNAUTHENTICATED_for_invalid_token(caso: "other issuer", token: Func`1 { Method = System.String <get_InvalidTokens>b__4_2(), Target = <>c { } })` |
| 349 | Plataforma | AuthenticationTests | — | — | `Protected_endpoint_returns_401_UNAUTHENTICATED_for_invalid_token(caso: "signed with another key", token: Func`1 { Method = System.String <get_InvalidTokens>b__4_3(), Target = <>c { } })` |
| 350 | Plataforma | AuthenticationTests | — | — | `Protected_endpoint_returns_401_UNAUTHENTICATED_for_invalid_token(caso: "tampered", token: Func`1 { Method = System.String Tampered(), Target = null })` |
| 351 | Plataforma | AuthenticationTests | — | — | `Valid_token_returns_its_claims` |
| 352 | Plataforma | ConnectionStringGuardTests | — | — | `Accepts_default_or_explicit_false(connectionString: "Host=h;Username=app_api")` |
| 353 | Plataforma | ConnectionStringGuardTests | — | — | `Accepts_default_or_explicit_false(connectionString: "Host=h;Username=app_api;No Reset On Close=false")` |
| 354 | Plataforma | ConnectionStringGuardTests | — | — | `Api_refuses_to_start_with_no_reset_on_close` |
| 355 | Plataforma | ConnectionStringGuardTests | — | — | `Api_refuses_to_start_without_connection_string` |
| 356 | Plataforma | ConnectionStringGuardTests | — | — | `Startup_services_validate_the_connection_string(connectionString: "Host=h;Username=app_api", rejected: False)` |
| 357 | Plataforma | ConnectionStringGuardTests | — | — | `Startup_services_validate_the_connection_string(connectionString: "Host=h;Username=app_api;No Reset On Close=true", rejected: True)` |
| 358 | Plataforma | ConnectionStringGuardTests | HU-00.05 | — | `Rejects_no_reset_on_close(connectionString: "Host=h;Username=app_api;No Reset On Close=true")` |
| 359 | Plataforma | ConnectionStringGuardTests | HU-00.05 | — | `Rejects_no_reset_on_close(connectionString: "Host=h;Username=app_api;NoResetOnClose=True")` |
| 360 | Plataforma | ConnectionStringGuardTests | HU-00.05 | — | `Rejects_no_reset_on_close(connectionString: "Host=h;Username=app_api;no reset on close = TRUE")` |
| 361 | Plataforma | ConnectionStringGuardTests | HU-00.06 | 5 | `Startup_fails_naming_the_missing_connection_string(connectionString: "   ")` |
| 362 | Plataforma | ConnectionStringGuardTests | HU-00.06 | 5 | `Startup_fails_naming_the_missing_connection_string(connectionString: "")` |
| 363 | Plataforma | ConnectionStringGuardTests | HU-00.06 | 5 | `Startup_fails_naming_the_missing_connection_string(connectionString: null)` |
| 364 | Plataforma | CoreSchemaTests | — | — | `Check_constraints_use_uppercase_codes_and_reject_other_values` |
| 365 | Plataforma | CoreSchemaTests | — | — | `Every_registered_enum_matches_its_column_check` |
| 366 | Plataforma | CoreSchemaTests | — | — | `Initial_migration_creates_core_tables_with_conventions` |
| 367 | Plataforma | CoreSchemaTests | — | — | `Rls_is_enabled_on_every_core_table` |
| 368 | Plataforma | CoreSchemaTests | — | — | `Unique_indexes_exist` |
| 369 | Plataforma | DatabaseHealthTests | — | — | `Health_db_returns_200_healthy_when_database_is_available` |
| 370 | Plataforma | DatabaseHealthTests | — | — | `Health_db_returns_503_when_database_does_not_respond` |
| 371 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `A_table_created_later_by_the_migrator_gives_no_privileges_to_client_roles` |
| 372 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "delete from public.tenant_members")` |
| 373 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "insert into public.audit_logs (id, tenant_id, acto"···)` |
| 374 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "select count(*) from public.tenants")` |
| 375 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "truncate public.audit_logs")` |
| 376 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "truncate public.tenants cascade")` |
| 377 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "update public.tenants set name = name")` |
| 378 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `Supabase_client_roles_have_no_privileges_on_public_tables_or_sequences(role: "anon")` |
| 379 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `Supabase_client_roles_have_no_privileges_on_public_tables_or_sequences(role: "authenticated")` |
| 380 | Plataforma | DatabasePrivilegesTests | HU-01.10, HU-02.05, HU-02.09 | — | `App_api_keeps_only_its_legitimate_privileges` |
| 381 | Plataforma | RlsPolicyTests | HU-00.04 | 3 | `Person_in_two_academies_cannot_write_to_the_other_from_the_route_of_the_first` |
| 382 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Admin_cannot_promote_to_owner` |
| 383 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Consecutive_requests_on_the_same_connection_do_not_share_user_or_tenant` |
| 384 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Every_public_table_has_rls_enabled` |
| 385 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Member_of_A_cannot_read_B_even_without_application_filters` |
| 386 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Resolve_tenant_access_uses_the_session_user_and_functions_are_hardened` |
| 387 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Session_without_user_or_tenant_sees_nothing` |
| 388 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Staff_cannot_delete_what_is_reserved_to_owner_or_admin` |
| 389 | Plataforma | SeedTests | — | — | `Seed_contains_development_cases_and_is_idempotent` |
| 390 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `Changing_the_TenantId_key_is_rejected_by_ef_and_by_the_database(table: "tenant_branding")` |
| 391 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `Changing_the_TenantId_key_is_rejected_by_ef_and_by_the_database(table: "tenant_legal_profiles")` |
| 392 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `Every_entity_with_a_TenantId_property_is_a_tenant_entity` |
| 393 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `Non_member_cannot_read_audit_logs_through_the_api_or_a_sql_session` |
| 394 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `TenantBranding_is_isolated_created_updated_and_audited` |
| 395 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `TenantInvitation_is_isolated_audited_and_never_exposes_token_hash` |
| 396 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `TenantLegalProfile_is_isolated_audited_and_never_exposes_credentials_ref` |
| 397 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `TenantMember_is_isolated_and_audited` |
| 398 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `A_session_is_required` |
| 399 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Accepting_is_audited_without_the_token` |
| 400 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Accepting_touches_nothing_else` |
| 401 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Another_email_is_rejected` |
| 402 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Existing_membership_is_not_changed(status: "ACTIVE", code: "ALREADY_MEMBER")` |
| 403 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Existing_membership_is_not_changed(status: "DISABLED", code: "MEMBER_DISABLED")` |
| 404 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Invited_user_accepts(role: "OWNER")` |
| 405 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Invited_user_accepts(role: "STAFF")` |
| 406 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Only_app_api_can_execute_the_function(role: "anon", allowed: False)` |
| 407 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Only_app_api_can_execute_the_function(role: "app_api", allowed: True)` |
| 408 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Only_app_api_can_execute_the_function(role: "authenticated", allowed: False)` |
| 409 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Only_app_api_can_execute_the_function(role: "service_role", allowed: False)` |
| 410 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Other_memberships_are_kept` |
| 411 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Simultaneous_accepts_create_one_membership` |
| 412 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Suspended_academy_is_rejected_and_hidden_from_other_emails` |
| 413 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Unconfirmed_email_is_rejected` |
| 414 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Unusable_tokens_are_rejected(change: "accepted_at = now()")` |
| 415 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Unusable_tokens_are_rejected(change: "expires_at = now() - interval '1 second'")` |
| 416 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Unusable_tokens_are_rejected(change: "revoked_at = now()")` |
| 417 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Unusable_tokens_are_rejected(change: "token_hash = 'renewed-' \|\| id::text")` |
| 418 | Tenancy | CreateTenantTests | HU-01.01 | — | `Concurrent_creations_get_different_slugs` |
| 419 | Tenancy | CreateTenantTests | HU-01.01 | — | `Creation_is_audited_with_the_admin_as_author(confirmed: False, ownerTable: "tenant_invitations")` |
| 420 | Tenancy | CreateTenantTests | HU-01.01 | — | `Creation_is_audited_with_the_admin_as_author(confirmed: True, ownerTable: "tenant_members")` |
| 421 | Tenancy | CreateTenantTests | HU-01.01 | — | `Database_rejects_creation_by_non_admins` |
| 422 | Tenancy | CreateTenantTests | HU-01.01 | — | `Existing_confirmed_owner_becomes_member` |
| 423 | Tenancy | CreateTenantTests | HU-01.01 | — | `Members_cannot_create_or_change_owner_invitations(role: "ADMIN")` |
| 424 | Tenancy | CreateTenantTests | HU-01.01 | — | `Members_cannot_create_or_change_owner_invitations(role: "OWNER")` |
| 425 | Tenancy | CreateTenantTests | HU-01.01 | — | `Missing_or_unconfirmed_owner_gets_an_invitation(hasUnconfirmedAccount: False)` |
| 426 | Tenancy | CreateTenantTests | HU-01.01 | — | `Missing_or_unconfirmed_owner_gets_an_invitation(hasUnconfirmedAccount: True)` |
| 427 | Tenancy | CreateTenantTests | HU-01.01 | — | `Name_without_letters_or_numbers_is_rejected` |
| 428 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "anon", signature: "public.create_platform_tenant(uuid, uuid, text, te"···, allowed: False)` |
| 429 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "anon", signature: "public.create_tenant(uuid, uuid, text, text, text,"···, allowed: False)` |
| 430 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "app_api", signature: "public.create_platform_tenant(uuid, uuid, text, te"···, allowed: True)` |
| 431 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "app_api", signature: "public.create_tenant(uuid, uuid, text, text, text,"···, allowed: False)` |
| 432 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "authenticated", signature: "public.create_platform_tenant(uuid, uuid, text, te"···, allowed: False)` |
| 433 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "authenticated", signature: "public.create_tenant(uuid, uuid, text, text, text,"···, allowed: False)` |
| 434 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "service_role", signature: "public.create_platform_tenant(uuid, uuid, text, te"···, allowed: False)` |
| 435 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "service_role", signature: "public.create_tenant(uuid, uuid, text, text, text,"···, allowed: False)` |
| 436 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_platform_admins_can_create(authenticated: False, status: Unauthorized, code: "UNAUTHENTICATED")` |
| 437 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_platform_admins_can_create(authenticated: True, status: Forbidden, code: "INSUFFICIENT_ROLE")` |
| 438 | Tenancy | CreateTenantTests | HU-01.01 | — | `Platform_admin_cannot_reach_any_academy` |
| 439 | Tenancy | CreateTenantTests | HU-01.01 | — | `Reserved_invalid_or_taken_slug_creates_nothing(slug: "", status: BadRequest, code: "VALIDATION_ERROR")` |
| 440 | Tenancy | CreateTenantTests | HU-01.01 | — | `Reserved_invalid_or_taken_slug_creates_nothing(slug: "Mala Forma", status: BadRequest, code: "VALIDATION_ERROR")` |
| 441 | Tenancy | CreateTenantTests | HU-01.01 | — | `Reserved_invalid_or_taken_slug_creates_nothing(slug: "admin", status: BadRequest, code: "VALIDATION_ERROR")` |
| 442 | Tenancy | CreateTenantTests | HU-01.01 | — | `Reserved_invalid_or_taken_slug_creates_nothing(slug: "los-pumas", status: Conflict, code: "SLUG_TAKEN")` |
| 443 | Tenancy | CreateTenantTests | HU-01.01 | — | `Reserved_invalid_or_taken_slug_creates_nothing(slug: "platform", status: BadRequest, code: "VALIDATION_ERROR")` |
| 444 | Tenancy | InvitationTests | HU-01.03 | — | `Academy_a_cannot_read_or_write_invitations_of_b` |
| 445 | Tenancy | InvitationTests | HU-01.03 | — | `Admin_invites_an_admin` |
| 446 | Tenancy | InvitationTests | HU-01.03 | — | `Existing_member_is_not_invited(status: "ACTIVE", code: "ALREADY_MEMBER")` |
| 447 | Tenancy | InvitationTests | HU-01.03 | — | `Existing_member_is_not_invited(status: "DISABLED", code: "MEMBER_DISABLED")` |
| 448 | Tenancy | InvitationTests | HU-01.03 | — | `Invalid_data_is_rejected(email: "a@test.com\r\nBcc: b@test.com", role: "STAFF")` |
| 449 | Tenancy | InvitationTests | HU-01.03 | — | `Invalid_data_is_rejected(email: "no-es-correo", role: "STAFF")` |
| 450 | Tenancy | InvitationTests | HU-01.03 | — | `Invalid_data_is_rejected(email: "nuevo@test.com", role: "COACH")` |
| 451 | Tenancy | InvitationTests | HU-01.03 | — | `Invalid_data_is_rejected(email: "nuevo@test.com", role: "OWNER")` |
| 452 | Tenancy | InvitationTests | HU-01.03 | — | `Inviting_again_renews_the_same_invitation` |
| 453 | Tenancy | InvitationTests | HU-01.03 | — | `Member_lookup_is_limited_to_the_session` |
| 454 | Tenancy | InvitationTests | HU-01.03 | — | `Nothing_is_saved_when_the_email_fails` |
| 455 | Tenancy | InvitationTests | HU-01.03 | — | `Only_app_api_can_execute_the_lookup(role: "anon", allowed: False)` |
| 456 | Tenancy | InvitationTests | HU-01.03 | — | `Only_app_api_can_execute_the_lookup(role: "app_api", allowed: True)` |
| 457 | Tenancy | InvitationTests | HU-01.03 | — | `Only_app_api_can_execute_the_lookup(role: "authenticated", allowed: False)` |
| 458 | Tenancy | InvitationTests | HU-01.03 | — | `Only_app_api_can_execute_the_lookup(role: "service_role", allowed: False)` |
| 459 | Tenancy | InvitationTests | HU-01.03 | — | `Other_roles_cannot_invite_or_list(role: "STAFF")` |
| 460 | Tenancy | InvitationTests | HU-01.03 | — | `Other_roles_cannot_invite_or_list(role: "VIEWER")` |
| 461 | Tenancy | InvitationTests | HU-01.03 | — | `Owner_and_admin_list_only_pending_invitations` |
| 462 | Tenancy | InvitationTests | HU-01.03 | — | `Owner_invites_a_staff_member` |
| 463 | Tenancy | InvitationTests | HU-01.03 | — | `Simultaneous_invitations_leave_only_one` |
| 464 | Tenancy | InvitationTests | HU-01.13 | 9 | `Email_link_opens_the_invitation_page` |
| 465 | Tenancy | InvitePageTests | HU-01.13 | — | `Config_has_only_public_values` |
| 466 | Tenancy | InvitePageTests | HU-01.13 | — | `Known_asset_is_served_with_its_type(file: "app.css", mediaType: "text/css")` |
| 467 | Tenancy | InvitePageTests | HU-01.13 | — | `Known_asset_is_served_with_its_type(file: "app.js", mediaType: "text/javascript")` |
| 468 | Tenancy | InvitePageTests | HU-01.13 | — | `Known_asset_is_served_with_its_type(file: "public-sans-400.ttf", mediaType: "font/ttf")` |
| 469 | Tenancy | InvitePageTests | HU-01.13 | — | `Known_asset_is_served_with_its_type(file: "public-sans-600.ttf", mediaType: "font/ttf")` |
| 470 | Tenancy | InvitePageTests | HU-01.13 | — | `Known_asset_is_served_with_its_type(file: "public-sans-700.ttf", mediaType: "font/ttf")` |
| 471 | Tenancy | InvitePageTests | HU-01.13 | — | `Page_is_the_same_for_any_token_and_has_the_security_headers` |
| 472 | Tenancy | InvitePageTests | HU-01.13 | — | `Unknown_asset_is_not_found(file: "..%2Fappsettings.json")` |
| 473 | Tenancy | InvitePageTests | HU-01.13 | — | `Unknown_asset_is_not_found(file: "index.html")` |
| 474 | Tenancy | InvitePageTests | HU-01.13 | — | `Unknown_asset_is_not_found(file: "other.js")` |
| 475 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Accepting_creates_the_profile(metadataPhone: "+573001112233", expectedPhone: "+570000000000", hasProfile: True)` |
| 476 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Accepting_creates_the_profile(metadataPhone: "+573001112233", expectedPhone: "+573001112233", hasProfile: False)` |
| 477 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Accepting_creates_the_profile(metadataPhone: "123", expectedPhone: null, hasProfile: False)` |
| 478 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Existing_account_is_rejected` |
| 479 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Invalid_input_is_rejected(fullName: "", phone: null, password: "Clave2026", field: "fullName")` |
| 480 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Invalid_input_is_rejected(fullName: "Ana Ruiz", phone: "3001112233", password: "Clave2026", field: "phone")` |
| 481 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Invalid_input_is_rejected(fullName: "Ana Ruiz", phone: null, password: "1234567", field: "password")` |
| 482 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Invited_user_without_an_account_joins` |
| 483 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Only_app_api_can_execute_the_function(role: "anon", allowed: False)` |
| 484 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Only_app_api_can_execute_the_function(role: "app_api", allowed: True)` |
| 485 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Only_app_api_can_execute_the_function(role: "authenticated", allowed: False)` |
| 486 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Only_app_api_can_execute_the_function(role: "service_role", allowed: False)` |
| 487 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Preview_and_join_do_not_cross_academies` |
| 488 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Unusable_invitations_are_rejected(change: "tenant_invitations set accepted_at = now()", status: Gone, code: "INVITATION_EXPIRED")` |
| 489 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Unusable_invitations_are_rejected(change: "tenant_invitations set expires_at = now() - interv"···, status: Gone, code: "INVITATION_EXPIRED")` |
| 490 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Unusable_invitations_are_rejected(change: "tenant_invitations set revoked_at = now()", status: Gone, code: "INVITATION_EXPIRED")` |
| 491 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Unusable_invitations_are_rejected(change: "tenant_invitations set token_hash = 'renewed-' \|\| "···, status: Gone, code: "INVITATION_EXPIRED")` |
| 492 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Unusable_invitations_are_rejected(change: "tenants set status = 'SUSPENDED'", status: Forbidden, code: "TENANT_SUSPENDED")` |
| 493 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Valid_invitation_is_previewed(hasAccount: False)` |
| 494 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Valid_invitation_is_previewed(hasAccount: True)` |
| 495 | Tenancy | LegalProfileTests | HU-01.07 | — | `A_citizen_id_has_no_check_digit` |
| 496 | Tenancy | LegalProfileTests | HU-01.07 | — | `A_session_is_required` |
| 497 | Tenancy | LegalProfileTests | HU-01.07 | — | `Another_academy_is_isolated` |
| 498 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "address", value: "Cra 1\nX")` |
| 499 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "cityCode", value: "6600")` |
| 500 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "cityCode", value: "6600a")` |
| 501 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "email", value: "a@b.test\n")` |
| 502 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "email", value: "correo")` |
| 503 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "legalName", value: "Club\0")` |
| 504 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "phone", value: "3101234567")` |
| 505 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "taxId", value: "12345678901")` |
| 506 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "taxId", value: "12a45")` |
| 507 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "taxIdDv", value: "22")` |
| 508 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "taxIdDv", value: "3")` |
| 509 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "taxIdDv", value: null)` |
| 510 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_and_admin_read(role: "ADMIN", allowed: True)` |
| 511 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_and_admin_read(role: "OWNER", allowed: True)` |
| 512 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_and_admin_read(role: "STAFF", allowed: False)` |
| 513 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_and_admin_read(role: "VIEWER", allowed: False)` |
| 514 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_saves(role: "ADMIN")` |
| 515 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_saves(role: "STAFF")` |
| 516 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_saves(role: "VIEWER")` |
| 517 | Tenancy | LegalProfileTests | HU-01.07 | — | `Owner_saves_and_replaces_the_legal_profile` |
| 518 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "address")` |
| 519 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "cityCode")` |
| 520 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "email")` |
| 521 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "legalName")` |
| 522 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "taxId")` |
| 523 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "taxIdType")` |
| 524 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "taxRegime")` |
| 525 | Tenancy | LegalProfileTests | HU-01.07 | — | `Saves_are_audited_once` |
| 526 | Tenancy | LegalProfileTests | HU-01.07 | — | `Saving_keeps_the_signed_agreement_and_the_invoicing_data` |
| 527 | Tenancy | LegalProfileTests | HU-01.07 | — | `The_database_rejects_the_signed_agreement_from_the_api(column: "dpa_accepted_at", value: "now()")` |
| 528 | Tenancy | LegalProfileTests | HU-01.07 | — | `The_database_rejects_the_signed_agreement_from_the_api(column: "dpa_accepted_version", value: "'9999'")` |
| 529 | Tenancy | LegalProfileTests | HU-01.07 | — | `Two_changes_at_once_do_not_mix` |
| 530 | Tenancy | LegalProfileTests | HU-01.07 | — | `Two_first_saves_at_once_keep_one_row` |
| 531 | Tenancy | LegalProfileTests | HU-01.07 | — | `Without_data_it_is_not_found` |
| 532 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Academy_without_branding_uses_its_name_and_the_list_is_sorted` |
| 533 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `App_api_acting_as_authenticated_is_rejected` |
| 534 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Database_returns_nothing_without_a_user` |
| 535 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Disabled_membership_and_suspended_academy_are_hidden` |
| 536 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Each_user_gets_only_their_academies` |
| 537 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Missing_session_is_rejected` |
| 538 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Only_app_api_can_execute_the_function(role: "anon", allowed: False)` |
| 539 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Only_app_api_can_execute_the_function(role: "app_api", allowed: True)` |
| 540 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Only_app_api_can_execute_the_function(role: "authenticated", allowed: False)` |
| 541 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Only_app_api_can_execute_the_function(role: "service_role", allowed: False)` |
| 542 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `User_gets_every_academy_with_its_role` |
| 543 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `User_without_memberships_gets_an_empty_list` |
| 544 | Tenancy | MemberTests | HU-01.05 | — | `A_membership_keeps_its_user_and_academy` |
| 545 | Tenancy | MemberTests | HU-01.05 | — | `A_session_is_required` |
| 546 | Tenancy | MemberTests | HU-01.05 | — | `Changes_are_audited_once` |
| 547 | Tenancy | MemberTests | HU-01.05 | — | `Invalid_status_is_rejected(json: "{ \"status\": \"DELETED\" }")` |
| 548 | Tenancy | MemberTests | HU-01.05 | — | `Invalid_status_is_rejected(json: "{ \"status\": null }")` |
| 549 | Tenancy | MemberTests | HU-01.05 | — | `Invalid_status_is_rejected(json: "{ }")` |
| 550 | Tenancy | MemberTests | HU-01.05 | — | `Members_are_isolated` |
| 551 | Tenancy | MemberTests | HU-01.05 | — | `Only_app_api_can_execute_the_function(role: "anon", allowed: False)` |
| 552 | Tenancy | MemberTests | HU-01.05 | — | `Only_app_api_can_execute_the_function(role: "app_api", allowed: True)` |
| 553 | Tenancy | MemberTests | HU-01.05 | — | `Only_app_api_can_execute_the_function(role: "authenticated", allowed: False)` |
| 554 | Tenancy | MemberTests | HU-01.05 | — | `Only_app_api_can_execute_the_function(role: "service_role", allowed: False)` |
| 555 | Tenancy | MemberTests | HU-01.05 | — | `Other_roles_cannot_change_the_status(role: "ADMIN")` |
| 556 | Tenancy | MemberTests | HU-01.05 | — | `Other_roles_cannot_change_the_status(role: "STAFF")` |
| 557 | Tenancy | MemberTests | HU-01.05 | — | `Other_roles_cannot_change_the_status(role: "VIEWER")` |
| 558 | Tenancy | MemberTests | HU-01.05 | — | `Other_roles_cannot_list(role: "STAFF")` |
| 559 | Tenancy | MemberTests | HU-01.05 | — | `Other_roles_cannot_list(role: "VIEWER")` |
| 560 | Tenancy | MemberTests | HU-01.05 | — | `Owner_and_admin_list_the_members(role: "ADMIN")` |
| 561 | Tenancy | MemberTests | HU-01.05 | — | `Owner_and_admin_list_the_members(role: "OWNER")` |
| 562 | Tenancy | MemberTests | HU-01.05 | — | `Owner_disables_a_member` |
| 563 | Tenancy | MemberTests | HU-01.05 | — | `Owner_reactivates_a_member` |
| 564 | Tenancy | MemberTests | HU-01.05 | — | `The_last_owner_cannot_be_disabled` |
| 565 | Tenancy | MemberTests | HU-01.05 | — | `Two_owners_cannot_disable_each_other_at_once` |
| 566 | Tenancy | MemberTests | HU-01.05 | — | `With_another_owner_an_owner_can_be_disabled(self: False)` |
| 567 | Tenancy | MemberTests | HU-01.05 | — | `With_another_owner_an_owner_can_be_disabled(self: True)` |
| 568 | Tenancy | RenameTenantTests | HU-01.10 | — | `A_session_is_required` |
| 569 | Tenancy | RenameTenantTests | HU-01.10 | — | `A_suspended_academy_is_not_renamed` |
| 570 | Tenancy | RenameTenantTests | HU-01.10 | — | `An_invalid_name_is_rejected(name: "   ")` |
| 571 | Tenancy | RenameTenantTests | HU-01.10 | — | `An_invalid_name_is_rejected(name: "")` |
| 572 | Tenancy | RenameTenantTests | HU-01.10 | — | `An_invalid_name_is_rejected(name: null)` |
| 573 | Tenancy | RenameTenantTests | HU-01.10 | — | `Another_academy_is_isolated` |
| 574 | Tenancy | RenameTenantTests | HU-01.10 | — | `Only_the_owner_renames(role: "ADMIN")` |
| 575 | Tenancy | RenameTenantTests | HU-01.10 | — | `Only_the_owner_renames(role: "STAFF")` |
| 576 | Tenancy | RenameTenantTests | HU-01.10 | — | `Only_the_owner_renames(role: "VIEWER")` |
| 577 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_and_admin_read_the_academy(role: "ADMIN", allowed: True)` |
| 578 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_and_admin_read_the_academy(role: "OWNER", allowed: True)` |
| 579 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_and_admin_read_the_academy(role: "STAFF", allowed: False)` |
| 580 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_and_admin_read_the_academy(role: "VIEWER", allowed: False)` |
| 581 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_renames_and_my_academies_show_the_new_name(withBrand: False)` |
| 582 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_renames_and_my_academies_show_the_new_name(withBrand: True)` |
| 583 | Tenancy | RenameTenantTests | HU-01.10 | — | `Renaming_is_audited_once` |
| 584 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "business_type = 'ACADEMY'")` |
| 585 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "currency = 'USD'")` |
| 586 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "settings = '{}'")` |
| 587 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "slug = 'otro'")` |
| 588 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "status = 'SUSPENDED'")` |
| 589 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "suspended_reason = 'x'")` |
| 590 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "timezone = 'UTC'")` |
| 591 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_owner_session_can_change_the_name_column` |
| 592 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `A_revoked_invitation_cannot_be_accepted` |
| 593 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `A_session_is_required` |
| 594 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Another_academys_invitation_is_not_found` |
| 595 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Only_pending_invitations_are_revoked(change: "accepted_at = now()")` |
| 596 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Only_pending_invitations_are_revoked(change: "revoked_at = now() - interval '1 day'")` |
| 597 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Owner_and_admin_revoke_a_pending_invitation(role: "ADMIN")` |
| 598 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Owner_and_admin_revoke_a_pending_invitation(role: "OWNER")` |
| 599 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Revoking_is_audited` |
| 600 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Staff_and_viewer_cannot_revoke(role: "STAFF")` |
| 601 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Staff_and_viewer_cannot_revoke(role: "VIEWER")` |
| 602 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `The_owner_invitation_cannot_be_revoked(role: "ADMIN")` |
| 603 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `The_owner_invitation_cannot_be_revoked(role: "OWNER")` |
| 604 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `The_same_email_can_be_invited_again` |
| 605 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Admin_sends_and_resends_the_invitation` |
| 606 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_is_saved_when_the_email_fails` |
| 607 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_to_send(setup: "MISSING", status: NotFound, code: "RESOURCE_NOT_FOUND")` |
| 608 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_to_send(setup: "update public.tenant_invitations set accepted_at ="···, status: Conflict, code: "NO_PENDING_INVITATION")` |
| 609 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_to_send(setup: "update public.tenant_invitations set revoked_at = "···, status: Conflict, code: "NO_PENDING_INVITATION")` |
| 610 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_to_send(setup: "update public.tenant_invitations set role = 'ADMIN"···, status: Conflict, code: "NO_PENDING_INVITATION")` |
| 611 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_to_send(setup: "update public.tenants set status = 'SUSPENDED' whe"···, status: Forbidden, code: "TENANT_SUSPENDED")` |
| 612 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Only_app_api_can_execute_the_function(role: "anon", allowed: False)` |
| 613 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Only_app_api_can_execute_the_function(role: "app_api", allowed: True)` |
| 614 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Only_app_api_can_execute_the_function(role: "authenticated", allowed: False)` |
| 615 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Only_app_api_can_execute_the_function(role: "service_role", allowed: False)` |
| 616 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Only_platform_admins_can_send` |
| 617 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Sending_gives_no_access_and_touches_nothing_else` |
| 618 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Sending_is_audited_without_the_token` |
| 619 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Simultaneous_sends_leave_one_valid_link` |
| 620 | Tenancy | TenantIsolationTests | — | — | `Active_member_of_active_tenant_continues` |
| 621 | Tenancy | TenantIsolationTests | — | — | `Create_ignores_tenantId_in_body_and_uses_the_route_tenant` |
| 622 | Tenancy | TenantIsolationTests | — | — | `Forged_update_and_delete_of_B_row_from_A_do_not_modify_it` |
| 623 | Tenancy | TenantIsolationTests | — | — | `Forged_update_and_delete_with_B_id_and_A_tenant_do_not_touch_B_and_leak_nothing` |
| 624 | Tenancy | TenantIsolationTests | — | — | `Member_of_A_cannot_write_B_rows` |
| 625 | Tenancy | TenantIsolationTests | — | — | `Member_of_A_lists_only_A_rows_and_gets_404_for_B_rows` |
| 626 | Tenancy | TenantIsolationTests | — | — | `Member_of_two_tenants_sees_only_the_route_tenant_rows` |
| 627 | Tenancy | TenantIsolationTests | — | — | `Non_member_disabled_member_and_unknown_tenant_are_indistinguishable_404` |
| 628 | Tenancy | TenantIsolationTests | — | — | `Suspended_tenant_returns_403_to_active_member_and_404_to_strangers` |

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
| Móvil | consent.test.ts | HU-02.21 | 1 |
| Móvil | enrollment.test.ts | HU-02.17 | 2 |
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
| 4 | Móvil | consent.test.ts | HU-02.21 | 5 | `consent from the player file › sends the fixed policy version, the chosen channel and the chosen guardian` |
| 5 | Móvil | enrollment.test.ts | HU-02.17 | 3 | `enrollment requests › sends no consent for Aún no` |
| 6 | Móvil | enrollment.test.ts | HU-02.17 | 7 | `enrollment requests › lets an adult give the consent, alone or with a guardian` |
| 7 | Móvil | errors.test.ts | — | — | `error handling › assigns validation errors to the form fields` |
| 8 | Móvil | errors.test.ts | — | — | `error handling › calls the registered sign-out on a 401` |
| 9 | Móvil | errors.test.ts | — | — | `error handling › translates a known code and shows the trace id for an unknown one` |
| 10 | Móvil | formats.test.ts | HU-02.19 | 11 | `phones are grouped as typed and as read` |
| 11 | Móvil | formats.test.ts | HU-02.19 | 12 | `only numeric documents are read with dots` |
| 12 | Móvil | guardian-detail.test.ts | HU-02.14 | 7 | `a guardian row names the players by relationship` |
| 13 | Móvil | municipalities.test.ts | HU-01.11 | 7 | `municipality list › finds a municipality by name ignoring case` |
| 14 | Móvil | municipalities.test.ts | HU-01.11 | 7 | `municipality list › finds every municipality of a department` |
| 15 | Móvil | municipalities.test.ts | HU-01.11 | 7 | `municipality list › gives every municipality a unique 5-digit code` |
| 16 | Móvil | municipalities.test.ts | HU-01.11 | 7 | `municipality list › ignores accents in the text and in the data` |
| 17 | Móvil | municipalities.test.ts | HU-01.11 | 7 | `municipality list › returns nothing for a text that matches no municipality` |
| 18 | Móvil | root-layout.test.tsx | — | — | `renders the home screen inside the root layout providers` |
| 19 | Móvil | tenant-routing.test.tsx | — | — | `with a session and no active academy, a route in (app) shows select-tenant` |
