# 6.3.1 Inventario de pruebas

Lista de cada prueba automatizada del repositorio, para ubicarla por historia y criterio. La estrategia y las marcas están en [6.3](testing.md).

**Cómo se mantiene:** quien crea, renombra o borra una prueba actualiza su fila aquí en el mismo commit, a mano. Una prueba con datos (`[Theory]`) lleva una fila por cada caso, con el nombre que muestra `dotnet test`. Aquí no van resultados: esos los dan cada corrida y el CI.

**Historia y criterio:** los que cita el comentario de la prueba (`// [Int] HU-01.10, criterion 2`); si no cita ninguno, los del comentario o `<summary>` de su clase (en el móvil, del archivo). «—» si no hay cita.

Estado: 663 pruebas al 2026-12-07 (rama de HU-02.18).

## Resumen

| Suite | Proyecto | Marca | Pruebas |
|---|---|---|---:|
| Unitarias | `apps/api/tests/AcademyPlatform.UnitTests` | `[Unit]` | 54 |
| Arquitectura | `apps/api/tests/AcademyPlatform.Architecture.Tests` | `[Arq]` | 66 |
| Integración | `apps/api/tests/AcademyPlatform.Integration.Tests` | `[Int]` | 524 |
| Punta a punta | `apps/api/tests/AcademyPlatform.E2E.Tests` | `[E2E]` | 6 |
| Móvil (Jest) | `apps/mobile/__tests__` | `[Unit]` | 13 |
| **Total** | | | **663** |

## Unitarias

| Área | Clase | Historias | Pruebas |
|---|---|---|---:|
| Conventions | PagedResultTests | — | 2 |
| Conventions | UpperSnakeEnumConverterTests | — | 5 |
| Conventions | ValidatedOptionsTests | — | 2 |
| People | ChangeGuardianLinkValidatorTests | HU-02.04 | 2 |
| People | ChangePlayerStatusValidatorTests | HU-02.12 | 1 |
| People | CorrectPersonValidatorTests | HU-02.10 | 1 |
| People | LinkGuardianValidatorTests | HU-02.03 | 3 |
| People | RegisterPlayerValidatorTests | HU-02.01 | 14 |
| Tenancy | InviteMemberValidatorTests | HU-01.03 | 4 |
| Tenancy | RenameTenantValidatorTests | HU-01.10 | 4 |
| Tenancy | SlugGeneratorTests | HU-01.01 | 5 |
| Tenancy | TaxIdCheckDigitTests | HU-01.07 | 4 |
| Tenancy | TenantSaveChangesInterceptorTests | — | 7 |

| # | Área | Clase | Historia | Criterio | Prueba |
|---:|---|---|---|---|---|
| 1 | Conventions | PagedResultTests | — | — | `Caps_page_size_at_100_and_computes_total_pages` |
| 2 | Conventions | PagedResultTests | — | — | `Empty_list_has_zero_pages` |
| 3 | Conventions | UpperSnakeEnumConverterTests | — | — | `ApplyUpperSnakeEnums_converts_required_and_optional_enums` |
| 4 | Conventions | UpperSnakeEnumConverterTests | — | — | `Converts_both_ways(value: Active, code: "ACTIVE")` |
| 5 | Conventions | UpperSnakeEnumConverterTests | — | — | `Converts_both_ways(value: NotApplicableYet, code: "NOT_APPLICABLE_YET")` |
| 6 | Conventions | UpperSnakeEnumConverterTests | — | — | `Converts_both_ways(value: PastDue, code: "PAST_DUE")` |
| 7 | Conventions | UpperSnakeEnumConverterTests | — | — | `Unknown_value_gives_a_clear_error` |
| 8 | Conventions | ValidatedOptionsTests | — | — | `Startup_fails_naming_the_missing_section` |
| 9 | Conventions | ValidatedOptionsTests | — | — | `Startup_succeeds_when_the_section_is_present` |
| 10 | People | ChangeGuardianLinkValidatorTests | — | — | `Self_is_not_allowed` |
| 11 | People | ChangeGuardianLinkValidatorTests | HU-02.04 | 7 | `Each_field_is_checked` |
| 12 | People | ChangePlayerStatusValidatorTests | HU-02.12 | 6 | `The_status_is_required` |
| 13 | People | CorrectPersonValidatorTests | HU-02.10 | 4 | `Each_field_is_checked` |
| 14 | People | LinkGuardianValidatorTests | — | — | `Each_field_is_checked` |
| 15 | People | LinkGuardianValidatorTests | — | — | `Self_is_not_allowed` |
| 16 | People | LinkGuardianValidatorTests | HU-02.03 | 7 | `Valid_requests` |
| 17 | People | RegisterPlayerValidatorTests | — | — | `Birth_date_range(date: "1899-12-31", valid: False)` |
| 18 | People | RegisterPlayerValidatorTests | — | — | `Birth_date_range(date: "2026-12-04", valid: True)` |
| 19 | People | RegisterPlayerValidatorTests | — | — | `Birth_date_range(date: "2026-12-05", valid: False)` |
| 20 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "12 345", valid: False)` |
| 21 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "12", valid: False)` |
| 22 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "12.345", valid: False)` |
| 23 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "123", valid: True)` |
| 24 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "AB12345678901234567X", valid: True)` |
| 25 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "AB12345678901234567XY", valid: False)` |
| 26 | People | RegisterPlayerValidatorTests | — | — | `Only_an_adult_is_their_own_guardian(birthDate: "2008-12-04", adult: True)` |
| 27 | People | RegisterPlayerValidatorTests | — | — | `Only_an_adult_is_their_own_guardian(birthDate: "2008-12-05", adult: False)` |
| 28 | People | RegisterPlayerValidatorTests | — | — | `Player_and_guardian_are_different_people(type: Cc, number: "ab1", valid: False)` |
| 29 | People | RegisterPlayerValidatorTests | — | — | `Player_and_guardian_are_different_people(type: Ce, number: "AB1", valid: True)` |
| 30 | People | RegisterPlayerValidatorTests | HU-02.01 | 3 | `Birth_date_is_required` |
| 31 | Tenancy | InviteMemberValidatorTests | HU-01.03 | 3 | `Only_the_owner_role_is_rejected(role: Admin, valid: True)` |
| 32 | Tenancy | InviteMemberValidatorTests | HU-01.03 | 3 | `Only_the_owner_role_is_rejected(role: Owner, valid: False)` |
| 33 | Tenancy | InviteMemberValidatorTests | HU-01.03 | 3 | `Only_the_owner_role_is_rejected(role: Staff, valid: True)` |
| 34 | Tenancy | InviteMemberValidatorTests | HU-01.03 | 3 | `Only_the_owner_role_is_rejected(role: Viewer, valid: True)` |
| 35 | Tenancy | RenameTenantValidatorTests | — | — | `The_name_has_at_most_100_characters_after_trimming` |
| 36 | Tenancy | RenameTenantValidatorTests | HU-01.10 | 2 | `An_empty_name_is_invalid(name: "   ")` |
| 37 | Tenancy | RenameTenantValidatorTests | HU-01.10 | 2 | `An_empty_name_is_invalid(name: "")` |
| 38 | Tenancy | RenameTenantValidatorTests | HU-01.10 | 2 | `An_empty_name_is_invalid(name: null)` |
| 39 | Tenancy | SlugGeneratorTests | HU-01.01 | 5 | `Generates_the_slug_and_the_next_one_when_taken` |
| 40 | Tenancy | SlugGeneratorTests | HU-01.01 | 5 | `Keeps_40_characters_with_the_suffix_and_cuts_at_a_hyphen` |
| 41 | Tenancy | SlugGeneratorTests | HU-01.01 | 5 | `Name_without_letters_or_numbers_has_no_candidates` |
| 42 | Tenancy | SlugGeneratorTests | HU-01.01 | 5 | `Removes_accents_and_joins_hyphens` |
| 43 | Tenancy | SlugGeneratorTests | HU-01.01 | 5 | `Skips_reserved_slugs` |
| 44 | Tenancy | TaxIdCheckDigitTests | HU-01.07 | 8 | `Check_digit_matches(taxId: "800197268", expected: '4')` |
| 45 | Tenancy | TaxIdCheckDigitTests | HU-01.07 | 8 | `Check_digit_matches(taxId: "900000001", expected: '2')` |
| 46 | Tenancy | TaxIdCheckDigitTests | HU-01.07 | 8 | `Check_digit_matches(taxId: "900000003", expected: '7')` |
| 47 | Tenancy | TaxIdCheckDigitTests | HU-01.07 | 8 | `Check_digit_matches(taxId: "901234567", expected: '7')` |
| 48 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Create_assigns_TenantId_from_context_and_overrides_any_value` |
| 49 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Create_without_tenant_throws` |
| 50 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Modifying_TenantId_throws` |
| 51 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Remove_of_entity_from_another_tenant_throws` |
| 52 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Update_and_remove_of_own_tenant_entity_work` |
| 53 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Update_and_remove_with_foreign_Id_and_own_TenantId_do_not_touch_the_foreign_row` |
| 54 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Update_of_unloaded_entity_from_another_tenant_throws` |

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
| Conventions | EnumCheckVerifierTests | — | 2 |
| Conventions | HostConventionsTests | — | 1 |
| Conventions | JsonConventionsTests | — | 1 |
| Conventions | ProblemDetailsTests | — | 6 |
| OpenApi | OpenApiContractTests | — | 1 |
| OpenApi | OpenApiDocsTests | HU-00.03, HU-00.07 | 4 |
| People | ChangeGuardianLinkTests | HU-02.04 | 18 |
| People | ChangePlayerStatusTests | HU-02.12 | 13 |
| People | ConsentTests | HU-02.02 | 26 |
| People | CorrectPersonTests | HU-02.10 | 20 |
| People | DeletePersonTests | HU-02.03, HU-02.11 | 20 |
| People | LinkGuardianTests | HU-02.03 | 26 |
| People | RegisterPlayerTests | HU-02.01, HU-02.18 | 36 |
| People | SearchPlayersTests | HU-02.08, HU-02.15, HU-02.16 | 32 |
| People | UnlinkGuardianTests | HU-02.09 | 14 |
| Plataforma | AppApiRoleTests | — | 1 |
| Plataforma | AuditAndSoftDeleteTests | HU-00.10, HU-04.05 | 19 |
| Plataforma | AuthenticationTests | — | 7 |
| Plataforma | ConnectionStringGuardTests | HU-00.05, HU-00.06 | 12 |
| Plataforma | CoreSchemaTests | — | 5 |
| Plataforma | DatabaseHealthTests | — | 2 |
| Plataforma | DatabasePrivilegesTests | HU-00.10, HU-01.10, HU-02.09 | 10 |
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
| 1 | Conventions | EnumCheckVerifierTests | — | — | `Differences_name_the_enum_column_and_value` |
| 2 | Conventions | EnumCheckVerifierTests | — | — | `Matching_enum_and_check_have_no_differences` |
| 3 | Conventions | HostConventionsTests | — | — | `The_real_host_answers_unknown_routes_with_problem_details` |
| 4 | Conventions | JsonConventionsTests | — | — | `Json_uses_camel_case_upper_snake_enums_iso_dates_and_string_ids` |
| 5 | Conventions | ProblemDetailsTests | — | — | `Business_error_is_translated_by_ToProblem` |
| 6 | Conventions | ProblemDetailsTests | — | — | `Exception_gives_500_without_stack_trace_or_sql` |
| 7 | Conventions | ProblemDetailsTests | — | — | `Invalid_data_gives_400_validation_error_with_errors_per_field` |
| 8 | Conventions | ProblemDetailsTests | — | — | `Malformed_json_gives_400_validation_error` |
| 9 | Conventions | ProblemDetailsTests | — | — | `Method_not_allowed_gives_405_problem` |
| 10 | Conventions | ProblemDetailsTests | — | — | `Unknown_route_gives_404_problem` |
| 11 | OpenApi | OpenApiContractTests | — | — | `Versioned_contract_matches_the_generated_document` |
| 12 | OpenApi | OpenApiDocsTests | — | — | `Document_declares_bearer_applies_it_to_protected_endpoints_and_documents_problem_details` |
| 13 | OpenApi | OpenApiDocsTests | — | — | `Documentation_is_not_exposed_in_production(path: "/openapi/v1.json")` |
| 14 | OpenApi | OpenApiDocsTests | — | — | `Documentation_is_not_exposed_in_production(path: "/scalar")` |
| 15 | OpenApi | OpenApiDocsTests | HU-00.03, HU-00.07 | 2 | `Dev_me_is_documented_as_protected_with_bearer_and_401_problem_details` |
| 16 | People | ChangeGuardianLinkTests | HU-02.04 | — | `A_failure_changes_nothing` |
| 17 | People | ChangeGuardianLinkTests | HU-02.04 | — | `A_known_minor_is_not_made_primary` |
| 18 | People | ChangeGuardianLinkTests | HU-02.04 | — | `A_session_is_required` |
| 19 | People | ChangeGuardianLinkTests | HU-02.04 | — | `An_unknown_link_is_not_found` |
| 20 | People | ChangeGuardianLinkTests | HU-02.04 | — | `An_unknown_relationship_is_rejected` |
| 21 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Another_academy_is_isolated` |
| 22 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Changes_only_the_data_sent` |
| 23 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Changes_the_primary(role: "ADMIN")` |
| 24 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Changes_the_primary(role: "OWNER")` |
| 25 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Invalid_data(json: "{\"isPrimary\":false}", field: "isPrimary")` |
| 26 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Invalid_data(json: "{\"relationship\":\"SELF\"}", field: "relationship")` |
| 27 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Invalid_data(json: "{}", field: "body")` |
| 28 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Other_roles_cannot_change(role: "STAFF")` |
| 29 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Other_roles_cannot_change(role: "VIEWER")` |
| 30 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Self_is_not_removed` |
| 31 | People | ChangeGuardianLinkTests | HU-02.04 | — | `The_audit_log_says_which_links_changed` |
| 32 | People | ChangeGuardianLinkTests | HU-02.04 | — | `The_current_primary_changes_nothing` |
| 33 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Two_changes_at_once_keep_one_primary` |
| 34 | People | ChangePlayerStatusTests | HU-02.12 | — | `A_failure_changes_nothing` |
| 35 | People | ChangePlayerStatusTests | HU-02.12 | — | `A_session_is_required` |
| 36 | People | ChangePlayerStatusTests | HU-02.12 | — | `Another_academy_is_isolated` |
| 37 | People | ChangePlayerStatusTests | HU-02.12 | — | `Changes_the_status(role: "ADMIN")` |
| 38 | People | ChangePlayerStatusTests | HU-02.12 | — | `Changes_the_status(role: "OWNER")` |
| 39 | People | ChangePlayerStatusTests | HU-02.12 | — | `Invalid_status(json: "{\"status\":\"RETIRED\"}", namesTheField: False)` |
| 40 | People | ChangePlayerStatusTests | HU-02.12 | — | `Invalid_status(json: "{\"status\":null}", namesTheField: True)` |
| 41 | People | ChangePlayerStatusTests | HU-02.12 | — | `Invalid_status(json: "{}", namesTheField: True)` |
| 42 | People | ChangePlayerStatusTests | HU-02.12 | — | `Only_players_are_found` |
| 43 | People | ChangePlayerStatusTests | HU-02.12 | — | `Other_roles_cannot_change_it(role: "STAFF")` |
| 44 | People | ChangePlayerStatusTests | HU-02.12 | — | `Other_roles_cannot_change_it(role: "VIEWER")` |
| 45 | People | ChangePlayerStatusTests | HU-02.12 | — | `The_audit_log_keeps_the_change` |
| 46 | People | ChangePlayerStatusTests | HU-02.12 | — | `The_same_status_changes_nothing` |
| 47 | People | ConsentTests | HU-02.02 | — | `A_session_is_required` |
| 48 | People | ConsentTests | HU-02.02 | — | `Adults_authorize_for_themselves_and_minors_never_do` |
| 49 | People | ConsentTests | HU-02.02 | — | `An_active_consent_is_not_repeated` |
| 50 | People | ConsentTests | HU-02.02 | — | `An_unlinked_guardian_cannot_authorize` |
| 51 | People | ConsentTests | HU-02.02 | — | `Another_academy_is_isolated` |
| 52 | People | ConsentTests | HU-02.02 | — | `Changes_are_audited` |
| 53 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "channel", value: null)` |
| 54 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "grantedByPersonId", value: null)` |
| 55 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "policyVersion", value: "1 0")` |
| 56 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "policyVersion", value: "123456789012345678901")` |
| 57 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "policyVersion", value: null)` |
| 58 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "purpose", value: "HEALTH")` |
| 59 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "purpose", value: null)` |
| 60 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "subjectPersonId", value: null)` |
| 61 | People | ConsentTests | HU-02.02 | — | `Permissions` |
| 62 | People | ConsentTests | HU-02.02 | — | `Registers_the_consent_of_a_linked_guardian(role: "ADMIN", purpose: "IMAGES", channel: "PAPER")` |
| 63 | People | ConsentTests | HU-02.02 | — | `Registers_the_consent_of_a_linked_guardian(role: "OWNER", purpose: "GENERAL", channel: "APP")` |
| 64 | People | ConsentTests | HU-02.02 | — | `Registers_the_consent_of_a_linked_guardian(role: "STAFF", purpose: "GENERAL", channel: "WHATSAPP")` |
| 65 | People | ConsentTests | HU-02.02 | — | `Revoked_consents_can_be_granted_again_and_the_list_shows_both` |
| 66 | People | ConsentTests | HU-02.02 | — | `Revokes_once_without_deleting(role: "ADMIN")` |
| 67 | People | ConsentTests | HU-02.02 | — | `Revokes_once_without_deleting(role: "OWNER")` |
| 68 | People | ConsentTests | HU-02.02 | — | `Saved_consents_are_immutable` |
| 69 | People | ConsentTests | HU-02.02 | — | `The_list_needs_a_person` |
| 70 | People | ConsentTests | HU-02.02 | — | `The_same_consent_at_once` |
| 71 | People | ConsentTests | HU-02.02 | — | `Two_revocations_at_once` |
| 72 | People | ConsentTests | HU-02.02 | — | `Unknown_people_and_consents_are_not_found` |
| 73 | People | CorrectPersonTests | HU-02.10 | — | `A_document_belongs_to_one_person` |
| 74 | People | CorrectPersonTests | HU-02.10 | — | `A_failure_changes_nothing` |
| 75 | People | CorrectPersonTests | HU-02.10 | — | `A_session_is_required` |
| 76 | People | CorrectPersonTests | HU-02.10 | — | `Another_academy_is_isolated` |
| 77 | People | CorrectPersonTests | HU-02.10 | — | `Corrects_the_data_sent(role: "ADMIN")` |
| 78 | People | CorrectPersonTests | HU-02.10 | — | `Corrects_the_data_sent(role: "OWNER")` |
| 79 | People | CorrectPersonTests | HU-02.10 | — | `Guardians_and_grantors_stay_adults` |
| 80 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"birthDate\":\"1899-12-31\"}", field: "birthDate")` |
| 81 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"birthDate\":\"2999-01-01\"}", field: "birthDate")` |
| 82 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"documentNumber\":\"1.088\"}", field: "documentNumber")` |
| 83 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"email\":\"correo\"}", field: "email")` |
| 84 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"firstName\":\"\"}", field: "firstName")` |
| 85 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"lastName\":\"Pérez\\u0000\"}", field: "lastName")` |
| 86 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"phone\":\"3101234567\"}", field: "phone")` |
| 87 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{}", field: "body")` |
| 88 | People | CorrectPersonTests | HU-02.10 | — | `Only_players_and_guardians_are_found` |
| 89 | People | CorrectPersonTests | HU-02.10 | — | `Other_roles_cannot_correct(role: "STAFF")` |
| 90 | People | CorrectPersonTests | HU-02.10 | — | `Other_roles_cannot_correct(role: "VIEWER")` |
| 91 | People | CorrectPersonTests | HU-02.10 | — | `The_audit_log_hides_personal_data` |
| 92 | People | CorrectPersonTests | HU-02.10 | — | `Two_corrections_at_once_keep_both_fields` |
| 93 | People | DeletePersonTests | HU-02.03 | 10 | `A_deleted_guardian_document_can_be_linked_again` |
| 94 | People | DeletePersonTests | HU-02.11 | — | `A_deleted_document_can_be_registered_again` |
| 95 | People | DeletePersonTests | HU-02.11 | — | `A_failure_changes_nothing` |
| 96 | People | DeletePersonTests | HU-02.11 | — | `A_guardian_in_use_is_not_deleted` |
| 97 | People | DeletePersonTests | HU-02.11 | — | `A_person_with_the_other_role_is_not_deleted` |
| 98 | People | DeletePersonTests | HU-02.11 | — | `A_session_is_required` |
| 99 | People | DeletePersonTests | HU-02.11 | — | `Active_consents_block_deleting_a_player` |
| 100 | People | DeletePersonTests | HU-02.11 | — | `Another_academy_is_isolated` |
| 101 | People | DeletePersonTests | HU-02.11 | — | `Deletes_a_guardian_without_players(role: "ADMIN")` |
| 102 | People | DeletePersonTests | HU-02.11 | — | `Deletes_a_guardian_without_players(role: "OWNER")` |
| 103 | People | DeletePersonTests | HU-02.11 | — | `Deletes_a_player(role: "ADMIN")` |
| 104 | People | DeletePersonTests | HU-02.11 | — | `Deletes_a_player(role: "OWNER")` |
| 105 | People | DeletePersonTests | HU-02.11 | — | `Deleting_and_consenting_at_once_leave_no_consent_of_a_deleted_player` |
| 106 | People | DeletePersonTests | HU-02.11 | — | `Deleting_and_linking_a_guardian_at_once_leave_no_link_to_a_deleted_person` |
| 107 | People | DeletePersonTests | HU-02.11 | — | `Deleting_and_linking_a_player_at_once_leave_no_link_to_a_deleted_person` |
| 108 | People | DeletePersonTests | HU-02.11 | — | `Guardians_left_without_players_are_deleted_with_the_player` |
| 109 | People | DeletePersonTests | HU-02.11 | — | `Missing_or_deleted_people_are_not_found` |
| 110 | People | DeletePersonTests | HU-02.11 | — | `Other_roles_cannot_delete(role: "STAFF")` |
| 111 | People | DeletePersonTests | HU-02.11 | — | `Other_roles_cannot_delete(role: "VIEWER")` |
| 112 | People | DeletePersonTests | HU-02.11 | — | `The_audit_log_keeps_who_and_when_without_personal_data` |
| 113 | People | LinkGuardianTests | HU-02.03 | — | `A_failure_leaves_nothing` |
| 114 | People | LinkGuardianTests | HU-02.03 | — | `A_guardian_is_linked_once` |
| 115 | People | LinkGuardianTests | HU-02.03 | — | `A_session_is_required` |
| 116 | People | LinkGuardianTests | HU-02.03 | — | `A_viewer_cannot_link` |
| 117 | People | LinkGuardianTests | HU-02.03 | — | `Another_academy_is_isolated` |
| 118 | People | LinkGuardianTests | HU-02.03 | — | `Existing_people_are_reused_without_changes` |
| 119 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "documentNumber", value: "1.088")` |
| 120 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "documentType", value: null)` |
| 121 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "email", value: "correo")` |
| 122 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "existingGuardianId", value: "0199aaaa-0000-7000-8000-000000000001")` |
| 123 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "firstName", value: null)` |
| 124 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "lastName", value: "Pérez\0")` |
| 125 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "phone", value: "3101234567")` |
| 126 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "relationship", value: null)` |
| 127 | People | LinkGuardianTests | HU-02.03 | — | `Links_a_new_guardian(role: "ADMIN")` |
| 128 | People | LinkGuardianTests | HU-02.03 | — | `Links_a_new_guardian(role: "OWNER")` |
| 129 | People | LinkGuardianTests | HU-02.03 | — | `Links_a_new_guardian(role: "STAFF")` |
| 130 | People | LinkGuardianTests | HU-02.03 | — | `Notifications_can_be_off` |
| 131 | People | LinkGuardianTests | HU-02.03 | — | `Players_of_any_status(status: "ACTIVE")` |
| 132 | People | LinkGuardianTests | HU-02.03 | — | `Players_of_any_status(status: "GRADUATED")` |
| 133 | People | LinkGuardianTests | HU-02.03 | — | `Players_of_any_status(status: "INACTIVE")` |
| 134 | People | LinkGuardianTests | HU-02.03 | — | `The_audit_log_hides_personal_data` |
| 135 | People | LinkGuardianTests | HU-02.03 | — | `The_guardian_is_another_adult` |
| 136 | People | LinkGuardianTests | HU-02.03 | — | `The_same_link_at_once(isNew: False)` |
| 137 | People | LinkGuardianTests | HU-02.03 | — | `The_same_link_at_once(isNew: True)` |
| 138 | People | LinkGuardianTests | HU-02.03 | — | `Unknown_player_or_guardian_is_not_found` |
| 139 | People | RegisterPlayerTests | HU-02.18 | 4 | `A_deadlock_is_retried` |
| 140 | People | RegisterPlayerTests | HU-02.01 | — | `A_failure_leaves_nothing` |
| 141 | People | RegisterPlayerTests | HU-02.01 | — | `A_player_is_registered_once` |
| 142 | People | RegisterPlayerTests | HU-02.18 | 4 | `A_repeated_deadlock_saves_nothing` |
| 143 | People | RegisterPlayerTests | HU-02.01 | — | `A_session_is_required` |
| 144 | People | RegisterPlayerTests | HU-02.01 | — | `A_viewer_cannot_register` |
| 145 | People | RegisterPlayerTests | HU-02.01 | — | `Ambiguous_guardian` |
| 146 | People | RegisterPlayerTests | HU-02.01 | — | `An_adult_is_their_own_guardian` |
| 147 | People | RegisterPlayerTests | HU-02.01 | — | `An_unknown_guardian_is_not_found` |
| 148 | People | RegisterPlayerTests | HU-02.01 | — | `Another_academy_is_isolated` |
| 149 | People | RegisterPlayerTests | HU-02.18 | 3 | `Another_database_error_is_not_hidden` |
| 150 | People | RegisterPlayerTests | HU-02.01 | — | `Existing_people_are_reused_without_changes` |
| 151 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "documentNumber", value: null)` |
| 152 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "documentType", value: null)` |
| 153 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "email", value: "correo")` |
| 154 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "firstName", value: null)` |
| 155 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "phone", value: "3101234567")` |
| 156 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "phone", value: null)` |
| 157 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "birthDate", value: "2999-01-01")` |
| 158 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "birthDate", value: null)` |
| 159 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "documentNumber", value: "1.088")` |
| 160 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "documentType", value: null)` |
| 161 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "firstName", value: null)` |
| 162 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "lastName", value: "Pérez\0")` |
| 163 | People | RegisterPlayerTests | HU-02.01 | — | `Join_date_uses_the_time_zone_of_the_academy(timezone: "Pacific/Kiritimati")` |
| 164 | People | RegisterPlayerTests | HU-02.01 | — | `Join_date_uses_the_time_zone_of_the_academy(timezone: "Pacific/Pago_Pago")` |
| 165 | People | RegisterPlayerTests | HU-02.01 | — | `Minors_need_another_adult` |
| 166 | People | RegisterPlayerTests | HU-02.01 | — | `Missing_parts(part: "guardian")` |
| 167 | People | RegisterPlayerTests | HU-02.01 | — | `Missing_parts(part: "player")` |
| 168 | People | RegisterPlayerTests | HU-02.01 | — | `Missing_parts(part: "relationship")` |
| 169 | People | RegisterPlayerTests | HU-02.01 | — | `Registers_a_player_with_a_new_guardian(role: "ADMIN")` |
| 170 | People | RegisterPlayerTests | HU-02.01 | — | `Registers_a_player_with_a_new_guardian(role: "OWNER")` |
| 171 | People | RegisterPlayerTests | HU-02.01 | — | `Registers_a_player_with_a_new_guardian(role: "STAFF")` |
| 172 | People | RegisterPlayerTests | HU-02.01 | — | `The_audit_log_hides_personal_data` |
| 173 | People | RegisterPlayerTests | HU-02.18 | 2 | `The_same_new_guardian_at_once` |
| 174 | People | RegisterPlayerTests | HU-02.18 | 1 | `The_same_player_at_once` |
| 175 | People | SearchPlayersTests | HU-02.08 | — | `A_session_is_required` |
| 176 | People | SearchPlayersTests | HU-02.08 | — | `Every_role_searches_by_part_of_the_name(role: "ADMIN")` |
| 177 | People | SearchPlayersTests | HU-02.08 | — | `Every_role_searches_by_part_of_the_name(role: "OWNER")` |
| 178 | People | SearchPlayersTests | HU-02.08 | — | `Every_role_searches_by_part_of_the_name(role: "STAFF")` |
| 179 | People | SearchPlayersTests | HU-02.08 | — | `Every_role_searches_by_part_of_the_name(role: "VIEWER")` |
| 180 | People | SearchPlayersTests | HU-02.08 | — | `Filters_by_status(query: "", expected: "A,G,I")` |
| 181 | People | SearchPlayersTests | HU-02.08 | — | `Filters_by_status(query: "status=", expected: "A,G,I")` |
| 182 | People | SearchPlayersTests | HU-02.08 | — | `Filters_by_status(query: "status=ACTIVE,GRADUATED", expected: "A,G")` |
| 183 | People | SearchPlayersTests | HU-02.08 | — | `Filters_by_status(query: "status=INACTIVE", expected: "I")` |
| 184 | People | SearchPlayersTests | HU-02.08 | — | `Invalid_parameters_are_rejected(query: "search=a%00b")` |
| 185 | People | SearchPlayersTests | HU-02.08 | — | `Invalid_parameters_are_rejected(query: "status=0")` |
| 186 | People | SearchPlayersTests | HU-02.08 | — | `Invalid_parameters_are_rejected(query: "status=ACTIVE,")` |
| 187 | People | SearchPlayersTests | HU-02.08 | — | `Invalid_parameters_are_rejected(query: "status=OTHER")` |
| 188 | People | SearchPlayersTests | HU-02.08 | — | `Only_players_are_listed` |
| 189 | People | SearchPlayersTests | HU-02.08 | — | `Order_is_stable_between_pages` |
| 190 | People | SearchPlayersTests | HU-02.08 | — | `Players_of_another_academy_are_not_visible` |
| 191 | People | SearchPlayersTests | HU-02.08 | — | `Search_has_a_maximum_length(length: 100, status: OK)` |
| 192 | People | SearchPlayersTests | HU-02.08 | — | `Search_has_a_maximum_length(length: 101, status: BadRequest)` |
| 193 | People | SearchPlayersTests | HU-02.08 | — | `Staff_search_by_the_complete_document(role: "ADMIN")` |
| 194 | People | SearchPlayersTests | HU-02.08 | — | `Staff_search_by_the_complete_document(role: "OWNER")` |
| 195 | People | SearchPlayersTests | HU-02.08 | — | `Staff_search_by_the_complete_document(role: "STAFF")` |
| 196 | People | SearchPlayersTests | HU-02.08 | — | `Unknown_player_is_not_found` |
| 197 | People | SearchPlayersTests | HU-02.08 | — | `Viewers_do_not_find_players_by_document` |
| 198 | People | SearchPlayersTests | HU-02.08 | — | `Wildcards_are_literal(search: "%", expected: "N Uno%")` |
| 199 | People | SearchPlayersTests | HU-02.08 | — | `Wildcards_are_literal(search: "\\", expected: "N Tres\\")` |
| 200 | People | SearchPlayersTests | HU-02.08 | — | `Wildcards_are_literal(search: "_", expected: "N Dos_")` |
| 201 | People | SearchPlayersTests | HU-02.08 | — | `Words_are_found_in_any_order` |
| 202 | People | SearchPlayersTests | HU-02.15 | 7 | `Search_has_age_and_consent_and_filters_players_without_consent` |
| 203 | People | SearchPlayersTests | HU-02.16 | 3, 4, 5 | `Profile_has_guardians_and_balance_and_hides_private_data_from_viewers(role: "ADMIN", seesPrivateData: True)` |
| 204 | People | SearchPlayersTests | HU-02.16 | 3, 4, 5 | `Profile_has_guardians_and_balance_and_hides_private_data_from_viewers(role: "OWNER", seesPrivateData: True)` |
| 205 | People | SearchPlayersTests | HU-02.16 | 3, 4, 5 | `Profile_has_guardians_and_balance_and_hides_private_data_from_viewers(role: "STAFF", seesPrivateData: True)` |
| 206 | People | SearchPlayersTests | HU-02.16 | 3, 4, 5 | `Profile_has_guardians_and_balance_and_hides_private_data_from_viewers(role: "VIEWER", seesPrivateData: False)` |
| 207 | People | UnlinkGuardianTests | HU-02.09 | — | `A_failure_changes_nothing` |
| 208 | People | UnlinkGuardianTests | HU-02.09 | — | `A_session_is_required` |
| 209 | People | UnlinkGuardianTests | HU-02.09 | — | `Active_consents_block_the_unlink` |
| 210 | People | UnlinkGuardianTests | HU-02.09 | — | `An_unknown_link_is_not_found` |
| 211 | People | UnlinkGuardianTests | HU-02.09 | — | `An_unlinked_guardian_can_be_linked_again` |
| 212 | People | UnlinkGuardianTests | HU-02.09 | — | `Another_academy_is_isolated` |
| 213 | People | UnlinkGuardianTests | HU-02.09 | — | `Other_roles_cannot_unlink(role: "STAFF")` |
| 214 | People | UnlinkGuardianTests | HU-02.09 | — | `Other_roles_cannot_unlink(role: "VIEWER")` |
| 215 | People | UnlinkGuardianTests | HU-02.09 | — | `The_audit_log_keeps_the_whole_link` |
| 216 | People | UnlinkGuardianTests | HU-02.09 | — | `The_primary_is_not_unlinked` |
| 217 | People | UnlinkGuardianTests | HU-02.09 | — | `Unlinking_and_consenting_at_once_leave_no_stray_consent` |
| 218 | People | UnlinkGuardianTests | HU-02.09 | — | `Unlinking_and_making_primary_at_once_keep_one_primary` |
| 219 | People | UnlinkGuardianTests | HU-02.09 | — | `Unlinks_a_guardian(role: "ADMIN")` |
| 220 | People | UnlinkGuardianTests | HU-02.09 | — | `Unlinks_a_guardian(role: "OWNER")` |
| 221 | Plataforma | AppApiRoleTests | — | — | `Api_connects_as_app_api_and_does_not_bypass_rls` |
| 222 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `App_api_cannot_update_or_delete_audit_logs(sql: "delete from public.audit_logs")` |
| 223 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `App_api_cannot_update_or_delete_audit_logs(sql: "update public.audit_logs set entity = 'x'")` |
| 224 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Audit_logs_are_isolated_per_academy` |
| 225 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Audit_logs_record_create_update_and_delete_with_before_and_after` |
| 226 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Columns_marked_AuditIgnore_are_redacted_in_audit_logs` |
| 227 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Create_and_update_fill_audit_columns_from_the_current_user` |
| 228 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `EF_rejects_modified_or_deleted_AuditLog(modify: False, sync: False)` |
| 229 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `EF_rejects_modified_or_deleted_AuditLog(modify: False, sync: True)` |
| 230 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `EF_rejects_modified_or_deleted_AuditLog(modify: True, sync: False)` |
| 231 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `EF_rejects_modified_or_deleted_AuditLog(modify: True, sync: True)` |
| 232 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Forged_remove_with_B_id_and_A_tenant_leaves_B_intact_and_writes_no_audit_row` |
| 233 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Ignoring_only_SoftDelete_shows_own_deleted_rows_and_never_other_academies` |
| 234 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Member_of_A_cannot_update_or_delete_a_row_of_B_by_id` |
| 235 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Physical_delete_is_rejected_for_app_api(table: "audit_logs")` |
| 236 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Physical_delete_is_rejected_for_app_api(table: "tenant_invitations")` |
| 237 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Physical_delete_is_rejected_for_app_api(table: "tenant_members")` |
| 238 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Physical_delete_is_rejected_for_app_api(table: "test_items")` |
| 239 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Remove_is_a_soft_delete_hidden_from_lists_and_by_id` |
| 240 | Plataforma | AuditAndSoftDeleteTests | HU-04.05 | 2 | `Worker_without_user_is_recorded_as_SYSTEM` |
| 241 | Plataforma | AuthenticationTests | — | — | `Dev_me_returns_404_in_Production` |
| 242 | Plataforma | AuthenticationTests | — | — | `Protected_endpoint_returns_401_UNAUTHENTICATED_for_invalid_token(caso: "expired", token: Func`1 { Method = System.String <get_InvalidTokens>b__4_1(), Target = <>c { } })` |
| 243 | Plataforma | AuthenticationTests | — | — | `Protected_endpoint_returns_401_UNAUTHENTICATED_for_invalid_token(caso: "no token", token: Func`1 { Method = System.String <get_InvalidTokens>b__4_0(), Target = <>c { } })` |
| 244 | Plataforma | AuthenticationTests | — | — | `Protected_endpoint_returns_401_UNAUTHENTICATED_for_invalid_token(caso: "other issuer", token: Func`1 { Method = System.String <get_InvalidTokens>b__4_2(), Target = <>c { } })` |
| 245 | Plataforma | AuthenticationTests | — | — | `Protected_endpoint_returns_401_UNAUTHENTICATED_for_invalid_token(caso: "signed with another key", token: Func`1 { Method = System.String <get_InvalidTokens>b__4_3(), Target = <>c { } })` |
| 246 | Plataforma | AuthenticationTests | — | — | `Protected_endpoint_returns_401_UNAUTHENTICATED_for_invalid_token(caso: "tampered", token: Func`1 { Method = System.String Tampered(), Target = null })` |
| 247 | Plataforma | AuthenticationTests | — | — | `Valid_token_returns_its_claims` |
| 248 | Plataforma | ConnectionStringGuardTests | — | — | `Accepts_default_or_explicit_false(connectionString: "Host=h;Username=app_api")` |
| 249 | Plataforma | ConnectionStringGuardTests | — | — | `Accepts_default_or_explicit_false(connectionString: "Host=h;Username=app_api;No Reset On Close=false")` |
| 250 | Plataforma | ConnectionStringGuardTests | — | — | `Api_refuses_to_start_with_no_reset_on_close` |
| 251 | Plataforma | ConnectionStringGuardTests | — | — | `Api_refuses_to_start_without_connection_string` |
| 252 | Plataforma | ConnectionStringGuardTests | — | — | `Startup_services_validate_the_connection_string(connectionString: "Host=h;Username=app_api", rejected: False)` |
| 253 | Plataforma | ConnectionStringGuardTests | — | — | `Startup_services_validate_the_connection_string(connectionString: "Host=h;Username=app_api;No Reset On Close=true", rejected: True)` |
| 254 | Plataforma | ConnectionStringGuardTests | HU-00.05 | — | `Rejects_no_reset_on_close(connectionString: "Host=h;Username=app_api;No Reset On Close=true")` |
| 255 | Plataforma | ConnectionStringGuardTests | HU-00.05 | — | `Rejects_no_reset_on_close(connectionString: "Host=h;Username=app_api;NoResetOnClose=True")` |
| 256 | Plataforma | ConnectionStringGuardTests | HU-00.05 | — | `Rejects_no_reset_on_close(connectionString: "Host=h;Username=app_api;no reset on close = TRUE")` |
| 257 | Plataforma | ConnectionStringGuardTests | HU-00.06 | 5 | `Startup_fails_naming_the_missing_connection_string(connectionString: "   ")` |
| 258 | Plataforma | ConnectionStringGuardTests | HU-00.06 | 5 | `Startup_fails_naming_the_missing_connection_string(connectionString: "")` |
| 259 | Plataforma | ConnectionStringGuardTests | HU-00.06 | 5 | `Startup_fails_naming_the_missing_connection_string(connectionString: null)` |
| 260 | Plataforma | CoreSchemaTests | — | — | `Check_constraints_use_uppercase_codes_and_reject_other_values` |
| 261 | Plataforma | CoreSchemaTests | — | — | `Every_registered_enum_matches_its_column_check` |
| 262 | Plataforma | CoreSchemaTests | — | — | `Initial_migration_creates_core_tables_with_conventions` |
| 263 | Plataforma | CoreSchemaTests | — | — | `Rls_is_enabled_on_every_core_table` |
| 264 | Plataforma | CoreSchemaTests | — | — | `Unique_indexes_exist` |
| 265 | Plataforma | DatabaseHealthTests | — | — | `Health_db_returns_200_healthy_when_database_is_available` |
| 266 | Plataforma | DatabaseHealthTests | — | — | `Health_db_returns_503_when_database_does_not_respond` |
| 267 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `A_table_created_later_by_the_migrator_gives_no_privileges_to_client_roles` |
| 268 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "delete from public.tenant_members")` |
| 269 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "insert into public.audit_logs (id, tenant_id, acto"···)` |
| 270 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "select count(*) from public.tenants")` |
| 271 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "truncate public.audit_logs")` |
| 272 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "truncate public.tenants cascade")` |
| 273 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "update public.tenants set name = name")` |
| 274 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `Supabase_client_roles_have_no_privileges_on_public_tables_or_sequences(role: "anon")` |
| 275 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `Supabase_client_roles_have_no_privileges_on_public_tables_or_sequences(role: "authenticated")` |
| 276 | Plataforma | DatabasePrivilegesTests | HU-01.10, HU-02.09 | — | `App_api_keeps_only_its_legitimate_privileges` |
| 277 | Plataforma | RlsPolicyTests | HU-00.04 | 3 | `Person_in_two_academies_cannot_write_to_the_other_from_the_route_of_the_first` |
| 278 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Admin_cannot_promote_to_owner` |
| 279 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Consecutive_requests_on_the_same_connection_do_not_share_user_or_tenant` |
| 280 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Every_public_table_has_rls_enabled` |
| 281 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Member_of_A_cannot_read_B_even_without_application_filters` |
| 282 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Resolve_tenant_access_uses_the_session_user_and_functions_are_hardened` |
| 283 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Session_without_user_or_tenant_sees_nothing` |
| 284 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Staff_cannot_delete_what_is_reserved_to_owner_or_admin` |
| 285 | Plataforma | SeedTests | — | — | `Seed_contains_development_cases_and_is_idempotent` |
| 286 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `Changing_the_TenantId_key_is_rejected_by_ef_and_by_the_database(table: "tenant_branding")` |
| 287 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `Changing_the_TenantId_key_is_rejected_by_ef_and_by_the_database(table: "tenant_legal_profiles")` |
| 288 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `Every_entity_with_a_TenantId_property_is_a_tenant_entity` |
| 289 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `Non_member_cannot_read_audit_logs_through_the_api_or_a_sql_session` |
| 290 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `TenantBranding_is_isolated_created_updated_and_audited` |
| 291 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `TenantInvitation_is_isolated_audited_and_never_exposes_token_hash` |
| 292 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `TenantLegalProfile_is_isolated_audited_and_never_exposes_credentials_ref` |
| 293 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `TenantMember_is_isolated_and_audited` |
| 294 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `A_session_is_required` |
| 295 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Accepting_is_audited_without_the_token` |
| 296 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Accepting_touches_nothing_else` |
| 297 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Another_email_is_rejected` |
| 298 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Existing_membership_is_not_changed(status: "ACTIVE", code: "ALREADY_MEMBER")` |
| 299 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Existing_membership_is_not_changed(status: "DISABLED", code: "MEMBER_DISABLED")` |
| 300 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Invited_user_accepts(role: "OWNER")` |
| 301 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Invited_user_accepts(role: "STAFF")` |
| 302 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Only_app_api_can_execute_the_function(role: "anon", allowed: False)` |
| 303 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Only_app_api_can_execute_the_function(role: "app_api", allowed: True)` |
| 304 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Only_app_api_can_execute_the_function(role: "authenticated", allowed: False)` |
| 305 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Only_app_api_can_execute_the_function(role: "service_role", allowed: False)` |
| 306 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Other_memberships_are_kept` |
| 307 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Simultaneous_accepts_create_one_membership` |
| 308 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Suspended_academy_is_rejected_and_hidden_from_other_emails` |
| 309 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Unconfirmed_email_is_rejected` |
| 310 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Unusable_tokens_are_rejected(change: "accepted_at = now()")` |
| 311 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Unusable_tokens_are_rejected(change: "expires_at = now() - interval '1 second'")` |
| 312 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Unusable_tokens_are_rejected(change: "revoked_at = now()")` |
| 313 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Unusable_tokens_are_rejected(change: "token_hash = 'renewed-' \|\| id::text")` |
| 314 | Tenancy | CreateTenantTests | HU-01.01 | — | `Concurrent_creations_get_different_slugs` |
| 315 | Tenancy | CreateTenantTests | HU-01.01 | — | `Creation_is_audited_with_the_admin_as_author(confirmed: False, ownerTable: "tenant_invitations")` |
| 316 | Tenancy | CreateTenantTests | HU-01.01 | — | `Creation_is_audited_with_the_admin_as_author(confirmed: True, ownerTable: "tenant_members")` |
| 317 | Tenancy | CreateTenantTests | HU-01.01 | — | `Database_rejects_creation_by_non_admins` |
| 318 | Tenancy | CreateTenantTests | HU-01.01 | — | `Existing_confirmed_owner_becomes_member` |
| 319 | Tenancy | CreateTenantTests | HU-01.01 | — | `Members_cannot_create_or_change_owner_invitations(role: "ADMIN")` |
| 320 | Tenancy | CreateTenantTests | HU-01.01 | — | `Members_cannot_create_or_change_owner_invitations(role: "OWNER")` |
| 321 | Tenancy | CreateTenantTests | HU-01.01 | — | `Missing_or_unconfirmed_owner_gets_an_invitation(hasUnconfirmedAccount: False)` |
| 322 | Tenancy | CreateTenantTests | HU-01.01 | — | `Missing_or_unconfirmed_owner_gets_an_invitation(hasUnconfirmedAccount: True)` |
| 323 | Tenancy | CreateTenantTests | HU-01.01 | — | `Name_without_letters_or_numbers_is_rejected` |
| 324 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "anon", signature: "public.create_platform_tenant(uuid, uuid, text, te"···, allowed: False)` |
| 325 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "anon", signature: "public.create_tenant(uuid, uuid, text, text, text,"···, allowed: False)` |
| 326 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "app_api", signature: "public.create_platform_tenant(uuid, uuid, text, te"···, allowed: True)` |
| 327 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "app_api", signature: "public.create_tenant(uuid, uuid, text, text, text,"···, allowed: False)` |
| 328 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "authenticated", signature: "public.create_platform_tenant(uuid, uuid, text, te"···, allowed: False)` |
| 329 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "authenticated", signature: "public.create_tenant(uuid, uuid, text, text, text,"···, allowed: False)` |
| 330 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "service_role", signature: "public.create_platform_tenant(uuid, uuid, text, te"···, allowed: False)` |
| 331 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "service_role", signature: "public.create_tenant(uuid, uuid, text, text, text,"···, allowed: False)` |
| 332 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_platform_admins_can_create(authenticated: False, status: Unauthorized, code: "UNAUTHENTICATED")` |
| 333 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_platform_admins_can_create(authenticated: True, status: Forbidden, code: "INSUFFICIENT_ROLE")` |
| 334 | Tenancy | CreateTenantTests | HU-01.01 | — | `Platform_admin_cannot_reach_any_academy` |
| 335 | Tenancy | CreateTenantTests | HU-01.01 | — | `Reserved_invalid_or_taken_slug_creates_nothing(slug: "", status: BadRequest, code: "VALIDATION_ERROR")` |
| 336 | Tenancy | CreateTenantTests | HU-01.01 | — | `Reserved_invalid_or_taken_slug_creates_nothing(slug: "Mala Forma", status: BadRequest, code: "VALIDATION_ERROR")` |
| 337 | Tenancy | CreateTenantTests | HU-01.01 | — | `Reserved_invalid_or_taken_slug_creates_nothing(slug: "admin", status: BadRequest, code: "VALIDATION_ERROR")` |
| 338 | Tenancy | CreateTenantTests | HU-01.01 | — | `Reserved_invalid_or_taken_slug_creates_nothing(slug: "los-pumas", status: Conflict, code: "SLUG_TAKEN")` |
| 339 | Tenancy | CreateTenantTests | HU-01.01 | — | `Reserved_invalid_or_taken_slug_creates_nothing(slug: "platform", status: BadRequest, code: "VALIDATION_ERROR")` |
| 340 | Tenancy | InvitationTests | HU-01.03 | — | `Academy_a_cannot_read_or_write_invitations_of_b` |
| 341 | Tenancy | InvitationTests | HU-01.03 | — | `Admin_invites_an_admin` |
| 342 | Tenancy | InvitationTests | HU-01.03 | — | `Existing_member_is_not_invited(status: "ACTIVE", code: "ALREADY_MEMBER")` |
| 343 | Tenancy | InvitationTests | HU-01.03 | — | `Existing_member_is_not_invited(status: "DISABLED", code: "MEMBER_DISABLED")` |
| 344 | Tenancy | InvitationTests | HU-01.03 | — | `Invalid_data_is_rejected(email: "a@test.com\r\nBcc: b@test.com", role: "STAFF")` |
| 345 | Tenancy | InvitationTests | HU-01.03 | — | `Invalid_data_is_rejected(email: "no-es-correo", role: "STAFF")` |
| 346 | Tenancy | InvitationTests | HU-01.03 | — | `Invalid_data_is_rejected(email: "nuevo@test.com", role: "COACH")` |
| 347 | Tenancy | InvitationTests | HU-01.03 | — | `Invalid_data_is_rejected(email: "nuevo@test.com", role: "OWNER")` |
| 348 | Tenancy | InvitationTests | HU-01.03 | — | `Inviting_again_renews_the_same_invitation` |
| 349 | Tenancy | InvitationTests | HU-01.03 | — | `Member_lookup_is_limited_to_the_session` |
| 350 | Tenancy | InvitationTests | HU-01.03 | — | `Nothing_is_saved_when_the_email_fails` |
| 351 | Tenancy | InvitationTests | HU-01.03 | — | `Only_app_api_can_execute_the_lookup(role: "anon", allowed: False)` |
| 352 | Tenancy | InvitationTests | HU-01.03 | — | `Only_app_api_can_execute_the_lookup(role: "app_api", allowed: True)` |
| 353 | Tenancy | InvitationTests | HU-01.03 | — | `Only_app_api_can_execute_the_lookup(role: "authenticated", allowed: False)` |
| 354 | Tenancy | InvitationTests | HU-01.03 | — | `Only_app_api_can_execute_the_lookup(role: "service_role", allowed: False)` |
| 355 | Tenancy | InvitationTests | HU-01.03 | — | `Other_roles_cannot_invite_or_list(role: "STAFF")` |
| 356 | Tenancy | InvitationTests | HU-01.03 | — | `Other_roles_cannot_invite_or_list(role: "VIEWER")` |
| 357 | Tenancy | InvitationTests | HU-01.03 | — | `Owner_and_admin_list_only_pending_invitations` |
| 358 | Tenancy | InvitationTests | HU-01.03 | — | `Owner_invites_a_staff_member` |
| 359 | Tenancy | InvitationTests | HU-01.03 | — | `Simultaneous_invitations_leave_only_one` |
| 360 | Tenancy | InvitationTests | HU-01.13 | 9 | `Email_link_opens_the_invitation_page` |
| 361 | Tenancy | InvitePageTests | HU-01.13 | — | `Config_has_only_public_values` |
| 362 | Tenancy | InvitePageTests | HU-01.13 | — | `Known_asset_is_served_with_its_type(file: "app.css", mediaType: "text/css")` |
| 363 | Tenancy | InvitePageTests | HU-01.13 | — | `Known_asset_is_served_with_its_type(file: "app.js", mediaType: "text/javascript")` |
| 364 | Tenancy | InvitePageTests | HU-01.13 | — | `Known_asset_is_served_with_its_type(file: "public-sans-400.ttf", mediaType: "font/ttf")` |
| 365 | Tenancy | InvitePageTests | HU-01.13 | — | `Known_asset_is_served_with_its_type(file: "public-sans-600.ttf", mediaType: "font/ttf")` |
| 366 | Tenancy | InvitePageTests | HU-01.13 | — | `Known_asset_is_served_with_its_type(file: "public-sans-700.ttf", mediaType: "font/ttf")` |
| 367 | Tenancy | InvitePageTests | HU-01.13 | — | `Page_is_the_same_for_any_token_and_has_the_security_headers` |
| 368 | Tenancy | InvitePageTests | HU-01.13 | — | `Unknown_asset_is_not_found(file: "..%2Fappsettings.json")` |
| 369 | Tenancy | InvitePageTests | HU-01.13 | — | `Unknown_asset_is_not_found(file: "index.html")` |
| 370 | Tenancy | InvitePageTests | HU-01.13 | — | `Unknown_asset_is_not_found(file: "other.js")` |
| 371 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Accepting_creates_the_profile(metadataPhone: "+573001112233", expectedPhone: "+570000000000", hasProfile: True)` |
| 372 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Accepting_creates_the_profile(metadataPhone: "+573001112233", expectedPhone: "+573001112233", hasProfile: False)` |
| 373 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Accepting_creates_the_profile(metadataPhone: "123", expectedPhone: null, hasProfile: False)` |
| 374 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Existing_account_is_rejected` |
| 375 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Invalid_input_is_rejected(fullName: "", phone: null, password: "Clave2026", field: "fullName")` |
| 376 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Invalid_input_is_rejected(fullName: "Ana Ruiz", phone: "3001112233", password: "Clave2026", field: "phone")` |
| 377 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Invalid_input_is_rejected(fullName: "Ana Ruiz", phone: null, password: "1234567", field: "password")` |
| 378 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Invited_user_without_an_account_joins` |
| 379 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Only_app_api_can_execute_the_function(role: "anon", allowed: False)` |
| 380 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Only_app_api_can_execute_the_function(role: "app_api", allowed: True)` |
| 381 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Only_app_api_can_execute_the_function(role: "authenticated", allowed: False)` |
| 382 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Only_app_api_can_execute_the_function(role: "service_role", allowed: False)` |
| 383 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Preview_and_join_do_not_cross_academies` |
| 384 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Unusable_invitations_are_rejected(change: "tenant_invitations set accepted_at = now()", status: Gone, code: "INVITATION_EXPIRED")` |
| 385 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Unusable_invitations_are_rejected(change: "tenant_invitations set expires_at = now() - interv"···, status: Gone, code: "INVITATION_EXPIRED")` |
| 386 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Unusable_invitations_are_rejected(change: "tenant_invitations set revoked_at = now()", status: Gone, code: "INVITATION_EXPIRED")` |
| 387 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Unusable_invitations_are_rejected(change: "tenant_invitations set token_hash = 'renewed-' \|\| "···, status: Gone, code: "INVITATION_EXPIRED")` |
| 388 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Unusable_invitations_are_rejected(change: "tenants set status = 'SUSPENDED'", status: Forbidden, code: "TENANT_SUSPENDED")` |
| 389 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Valid_invitation_is_previewed(hasAccount: False)` |
| 390 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Valid_invitation_is_previewed(hasAccount: True)` |
| 391 | Tenancy | LegalProfileTests | HU-01.07 | — | `A_citizen_id_has_no_check_digit` |
| 392 | Tenancy | LegalProfileTests | HU-01.07 | — | `A_session_is_required` |
| 393 | Tenancy | LegalProfileTests | HU-01.07 | — | `Another_academy_is_isolated` |
| 394 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "address", value: "Cra 1\nX")` |
| 395 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "cityCode", value: "6600")` |
| 396 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "cityCode", value: "6600a")` |
| 397 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "email", value: "a@b.test\n")` |
| 398 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "email", value: "correo")` |
| 399 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "legalName", value: "Club\0")` |
| 400 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "phone", value: "3101234567")` |
| 401 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "taxId", value: "12345678901")` |
| 402 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "taxId", value: "12a45")` |
| 403 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "taxIdDv", value: "22")` |
| 404 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "taxIdDv", value: "3")` |
| 405 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "taxIdDv", value: null)` |
| 406 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_and_admin_read(role: "ADMIN", allowed: True)` |
| 407 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_and_admin_read(role: "OWNER", allowed: True)` |
| 408 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_and_admin_read(role: "STAFF", allowed: False)` |
| 409 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_and_admin_read(role: "VIEWER", allowed: False)` |
| 410 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_saves(role: "ADMIN")` |
| 411 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_saves(role: "STAFF")` |
| 412 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_saves(role: "VIEWER")` |
| 413 | Tenancy | LegalProfileTests | HU-01.07 | — | `Owner_saves_and_replaces_the_legal_profile` |
| 414 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "address")` |
| 415 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "cityCode")` |
| 416 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "email")` |
| 417 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "legalName")` |
| 418 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "taxId")` |
| 419 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "taxIdType")` |
| 420 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "taxRegime")` |
| 421 | Tenancy | LegalProfileTests | HU-01.07 | — | `Saves_are_audited_once` |
| 422 | Tenancy | LegalProfileTests | HU-01.07 | — | `Saving_keeps_the_signed_agreement_and_the_invoicing_data` |
| 423 | Tenancy | LegalProfileTests | HU-01.07 | — | `The_database_rejects_the_signed_agreement_from_the_api(column: "dpa_accepted_at", value: "now()")` |
| 424 | Tenancy | LegalProfileTests | HU-01.07 | — | `The_database_rejects_the_signed_agreement_from_the_api(column: "dpa_accepted_version", value: "'9999'")` |
| 425 | Tenancy | LegalProfileTests | HU-01.07 | — | `Two_changes_at_once_do_not_mix` |
| 426 | Tenancy | LegalProfileTests | HU-01.07 | — | `Two_first_saves_at_once_keep_one_row` |
| 427 | Tenancy | LegalProfileTests | HU-01.07 | — | `Without_data_it_is_not_found` |
| 428 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Academy_without_branding_uses_its_name_and_the_list_is_sorted` |
| 429 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `App_api_acting_as_authenticated_is_rejected` |
| 430 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Database_returns_nothing_without_a_user` |
| 431 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Disabled_membership_and_suspended_academy_are_hidden` |
| 432 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Each_user_gets_only_their_academies` |
| 433 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Missing_session_is_rejected` |
| 434 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Only_app_api_can_execute_the_function(role: "anon", allowed: False)` |
| 435 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Only_app_api_can_execute_the_function(role: "app_api", allowed: True)` |
| 436 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Only_app_api_can_execute_the_function(role: "authenticated", allowed: False)` |
| 437 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Only_app_api_can_execute_the_function(role: "service_role", allowed: False)` |
| 438 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `User_gets_every_academy_with_its_role` |
| 439 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `User_without_memberships_gets_an_empty_list` |
| 440 | Tenancy | MemberTests | HU-01.05 | — | `A_membership_keeps_its_user_and_academy` |
| 441 | Tenancy | MemberTests | HU-01.05 | — | `A_session_is_required` |
| 442 | Tenancy | MemberTests | HU-01.05 | — | `Changes_are_audited_once` |
| 443 | Tenancy | MemberTests | HU-01.05 | — | `Invalid_status_is_rejected(json: "{ \"status\": \"DELETED\" }")` |
| 444 | Tenancy | MemberTests | HU-01.05 | — | `Invalid_status_is_rejected(json: "{ \"status\": null }")` |
| 445 | Tenancy | MemberTests | HU-01.05 | — | `Invalid_status_is_rejected(json: "{ }")` |
| 446 | Tenancy | MemberTests | HU-01.05 | — | `Members_are_isolated` |
| 447 | Tenancy | MemberTests | HU-01.05 | — | `Only_app_api_can_execute_the_function(role: "anon", allowed: False)` |
| 448 | Tenancy | MemberTests | HU-01.05 | — | `Only_app_api_can_execute_the_function(role: "app_api", allowed: True)` |
| 449 | Tenancy | MemberTests | HU-01.05 | — | `Only_app_api_can_execute_the_function(role: "authenticated", allowed: False)` |
| 450 | Tenancy | MemberTests | HU-01.05 | — | `Only_app_api_can_execute_the_function(role: "service_role", allowed: False)` |
| 451 | Tenancy | MemberTests | HU-01.05 | — | `Other_roles_cannot_change_the_status(role: "ADMIN")` |
| 452 | Tenancy | MemberTests | HU-01.05 | — | `Other_roles_cannot_change_the_status(role: "STAFF")` |
| 453 | Tenancy | MemberTests | HU-01.05 | — | `Other_roles_cannot_change_the_status(role: "VIEWER")` |
| 454 | Tenancy | MemberTests | HU-01.05 | — | `Other_roles_cannot_list(role: "STAFF")` |
| 455 | Tenancy | MemberTests | HU-01.05 | — | `Other_roles_cannot_list(role: "VIEWER")` |
| 456 | Tenancy | MemberTests | HU-01.05 | — | `Owner_and_admin_list_the_members(role: "ADMIN")` |
| 457 | Tenancy | MemberTests | HU-01.05 | — | `Owner_and_admin_list_the_members(role: "OWNER")` |
| 458 | Tenancy | MemberTests | HU-01.05 | — | `Owner_disables_a_member` |
| 459 | Tenancy | MemberTests | HU-01.05 | — | `Owner_reactivates_a_member` |
| 460 | Tenancy | MemberTests | HU-01.05 | — | `The_last_owner_cannot_be_disabled` |
| 461 | Tenancy | MemberTests | HU-01.05 | — | `Two_owners_cannot_disable_each_other_at_once` |
| 462 | Tenancy | MemberTests | HU-01.05 | — | `With_another_owner_an_owner_can_be_disabled(self: False)` |
| 463 | Tenancy | MemberTests | HU-01.05 | — | `With_another_owner_an_owner_can_be_disabled(self: True)` |
| 464 | Tenancy | RenameTenantTests | HU-01.10 | — | `A_session_is_required` |
| 465 | Tenancy | RenameTenantTests | HU-01.10 | — | `A_suspended_academy_is_not_renamed` |
| 466 | Tenancy | RenameTenantTests | HU-01.10 | — | `An_invalid_name_is_rejected(name: "   ")` |
| 467 | Tenancy | RenameTenantTests | HU-01.10 | — | `An_invalid_name_is_rejected(name: "")` |
| 468 | Tenancy | RenameTenantTests | HU-01.10 | — | `An_invalid_name_is_rejected(name: null)` |
| 469 | Tenancy | RenameTenantTests | HU-01.10 | — | `Another_academy_is_isolated` |
| 470 | Tenancy | RenameTenantTests | HU-01.10 | — | `Only_the_owner_renames(role: "ADMIN")` |
| 471 | Tenancy | RenameTenantTests | HU-01.10 | — | `Only_the_owner_renames(role: "STAFF")` |
| 472 | Tenancy | RenameTenantTests | HU-01.10 | — | `Only_the_owner_renames(role: "VIEWER")` |
| 473 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_and_admin_read_the_academy(role: "ADMIN", allowed: True)` |
| 474 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_and_admin_read_the_academy(role: "OWNER", allowed: True)` |
| 475 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_and_admin_read_the_academy(role: "STAFF", allowed: False)` |
| 476 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_and_admin_read_the_academy(role: "VIEWER", allowed: False)` |
| 477 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_renames_and_my_academies_show_the_new_name(withBrand: False)` |
| 478 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_renames_and_my_academies_show_the_new_name(withBrand: True)` |
| 479 | Tenancy | RenameTenantTests | HU-01.10 | — | `Renaming_is_audited_once` |
| 480 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "business_type = 'ACADEMY'")` |
| 481 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "currency = 'USD'")` |
| 482 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "settings = '{}'")` |
| 483 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "slug = 'otro'")` |
| 484 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "status = 'SUSPENDED'")` |
| 485 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "suspended_reason = 'x'")` |
| 486 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "timezone = 'UTC'")` |
| 487 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_owner_session_can_change_the_name_column` |
| 488 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `A_revoked_invitation_cannot_be_accepted` |
| 489 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `A_session_is_required` |
| 490 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Another_academys_invitation_is_not_found` |
| 491 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Only_pending_invitations_are_revoked(change: "accepted_at = now()")` |
| 492 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Only_pending_invitations_are_revoked(change: "revoked_at = now() - interval '1 day'")` |
| 493 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Owner_and_admin_revoke_a_pending_invitation(role: "ADMIN")` |
| 494 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Owner_and_admin_revoke_a_pending_invitation(role: "OWNER")` |
| 495 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Revoking_is_audited` |
| 496 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Staff_and_viewer_cannot_revoke(role: "STAFF")` |
| 497 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Staff_and_viewer_cannot_revoke(role: "VIEWER")` |
| 498 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `The_owner_invitation_cannot_be_revoked(role: "ADMIN")` |
| 499 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `The_owner_invitation_cannot_be_revoked(role: "OWNER")` |
| 500 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `The_same_email_can_be_invited_again` |
| 501 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Admin_sends_and_resends_the_invitation` |
| 502 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_is_saved_when_the_email_fails` |
| 503 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_to_send(setup: "MISSING", status: NotFound, code: "RESOURCE_NOT_FOUND")` |
| 504 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_to_send(setup: "update public.tenant_invitations set accepted_at ="···, status: Conflict, code: "NO_PENDING_INVITATION")` |
| 505 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_to_send(setup: "update public.tenant_invitations set revoked_at = "···, status: Conflict, code: "NO_PENDING_INVITATION")` |
| 506 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_to_send(setup: "update public.tenant_invitations set role = 'ADMIN"···, status: Conflict, code: "NO_PENDING_INVITATION")` |
| 507 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_to_send(setup: "update public.tenants set status = 'SUSPENDED' whe"···, status: Forbidden, code: "TENANT_SUSPENDED")` |
| 508 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Only_app_api_can_execute_the_function(role: "anon", allowed: False)` |
| 509 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Only_app_api_can_execute_the_function(role: "app_api", allowed: True)` |
| 510 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Only_app_api_can_execute_the_function(role: "authenticated", allowed: False)` |
| 511 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Only_app_api_can_execute_the_function(role: "service_role", allowed: False)` |
| 512 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Only_platform_admins_can_send` |
| 513 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Sending_gives_no_access_and_touches_nothing_else` |
| 514 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Sending_is_audited_without_the_token` |
| 515 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Simultaneous_sends_leave_one_valid_link` |
| 516 | Tenancy | TenantIsolationTests | — | — | `Active_member_of_active_tenant_continues` |
| 517 | Tenancy | TenantIsolationTests | — | — | `Create_ignores_tenantId_in_body_and_uses_the_route_tenant` |
| 518 | Tenancy | TenantIsolationTests | — | — | `Forged_update_and_delete_of_B_row_from_A_do_not_modify_it` |
| 519 | Tenancy | TenantIsolationTests | — | — | `Forged_update_and_delete_with_B_id_and_A_tenant_do_not_touch_B_and_leak_nothing` |
| 520 | Tenancy | TenantIsolationTests | — | — | `Member_of_A_cannot_write_B_rows` |
| 521 | Tenancy | TenantIsolationTests | — | — | `Member_of_A_lists_only_A_rows_and_gets_404_for_B_rows` |
| 522 | Tenancy | TenantIsolationTests | — | — | `Member_of_two_tenants_sees_only_the_route_tenant_rows` |
| 523 | Tenancy | TenantIsolationTests | — | — | `Non_member_disabled_member_and_unknown_tenant_are_indistinguishable_404` |
| 524 | Tenancy | TenantIsolationTests | — | — | `Suspended_tenant_returns_403_to_active_member_and_404_to_strangers` |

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
| Móvil | errors.test.ts | — | 3 |
| Móvil | municipalities.test.ts | HU-01.11 | 5 |
| Móvil | root-layout.test.tsx | — | 1 |
| Móvil | tenant-routing.test.tsx | — | 1 |

| # | Área | Clase | Historia | Criterio | Prueba |
|---:|---|---|---|---|---|
| 1 | Móvil | api-client.test.ts | — | — | `API client › sends the bearer token and the active academy in the tenant route` |
| 2 | Móvil | auth-routing.test.tsx | — | — | `a 401 from the API signs out and shows the login with the session-ended notice` |
| 3 | Móvil | auth-routing.test.tsx | — | — | `without a session, a route in (app) shows the login` |
| 4 | Móvil | errors.test.ts | — | — | `error handling › assigns validation errors to the form fields` |
| 5 | Móvil | errors.test.ts | — | — | `error handling › calls the registered sign-out on a 401` |
| 6 | Móvil | errors.test.ts | — | — | `error handling › translates a known code and shows the trace id for an unknown one` |
| 7 | Móvil | municipalities.test.ts | HU-01.11 | 7 | `municipality list › finds a municipality by name ignoring case` |
| 8 | Móvil | municipalities.test.ts | HU-01.11 | 7 | `municipality list › finds every municipality of a department` |
| 9 | Móvil | municipalities.test.ts | HU-01.11 | 7 | `municipality list › gives every municipality a unique 5-digit code` |
| 10 | Móvil | municipalities.test.ts | HU-01.11 | 7 | `municipality list › ignores accents in the text and in the data` |
| 11 | Móvil | municipalities.test.ts | HU-01.11 | 7 | `municipality list › returns nothing for a text that matches no municipality` |
| 12 | Móvil | root-layout.test.tsx | — | — | `renders the home screen inside the root layout providers` |
| 13 | Móvil | tenant-routing.test.tsx | — | — | `with a session and no active academy, a route in (app) shows select-tenant` |
