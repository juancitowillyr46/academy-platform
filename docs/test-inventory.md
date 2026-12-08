# 6.3.1 Inventario de pruebas

Lista de cada prueba automatizada del repositorio, para ubicarla por historia y criterio. La estrategia y las marcas están en [6.3](testing.md).

**Cómo se mantiene:** quien crea, renombra o borra una prueba actualiza su fila aquí en el mismo commit, a mano. Una prueba con datos (`[Theory]`) lleva una fila por cada caso, con el nombre que muestra `dotnet test`. Aquí no van resultados: esos los dan cada corrida y el CI.

**Historia y criterio:** los que cita el comentario de la prueba (`// [Int] HU-01.10, criterion 2`); si no cita ninguno, los del comentario o `<summary>` de su clase (en el móvil, del archivo). «—» si no hay cita.

Estado: 690 pruebas al 2026-12-07 (rama de HU-02.14).

## Resumen

| Suite | Proyecto | Marca | Pruebas |
|---|---|---|---:|
| Unitarias | `apps/api/tests/AcademyPlatform.UnitTests` | `[Unit]` | 55 |
| Arquitectura | `apps/api/tests/AcademyPlatform.Architecture.Tests` | `[Arq]` | 66 |
| Integración | `apps/api/tests/AcademyPlatform.Integration.Tests` | `[Int]` | 547 |
| Punta a punta | `apps/api/tests/AcademyPlatform.E2E.Tests` | `[E2E]` | 6 |
| Móvil (Jest) | `apps/mobile/__tests__` | `[Unit]` | 16 |
| **Total** | | | **690** |

## Unitarias

| Área | Clase | Historias | Pruebas |
|---|---|---|---:|
| Conventions | PagedResultTests | — | 2 |
| Conventions | UpperSnakeEnumConverterTests | — | 5 |
| Conventions | ValidatedOptionsTests | — | 2 |
| People | ChangeGuardianLinkValidatorTests | HU-02.04 | 2 |
| People | CorrectPersonValidatorTests | HU-02.10, HU-02.13 | 2 |
| People | LinkGuardianValidatorTests | HU-02.03 | 3 |
| People | RegisterPlayerValidatorTests | HU-02.01 | 14 |
| People | UpdatePlayerValidatorTests | HU-02.12, HU-02.19 | 1 |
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
| 10 | People | ChangeGuardianLinkValidatorTests | HU-02.04 | 7 | `Each_field_is_checked` |
| 11 | People | ChangeGuardianLinkValidatorTests | — | — | `Self_is_not_allowed` |
| 12 | People | CorrectPersonValidatorTests | HU-02.10 | 4 | `Each_field_is_checked` |
| 13 | People | CorrectPersonValidatorTests | HU-02.13 | 1 | `Every_document_type_is_accepted` |
| 14 | People | LinkGuardianValidatorTests | — | — | `Each_field_is_checked` |
| 15 | People | LinkGuardianValidatorTests | — | — | `Self_is_not_allowed` |
| 16 | People | LinkGuardianValidatorTests | HU-02.03 | 7 | `Valid_requests` |
| 17 | People | RegisterPlayerValidatorTests | HU-02.01 | 3 | `Birth_date_is_required` |
| 18 | People | RegisterPlayerValidatorTests | — | — | `Birth_date_range(date: "1899-12-31", valid: False)` |
| 19 | People | RegisterPlayerValidatorTests | — | — | `Birth_date_range(date: "2026-12-04", valid: True)` |
| 20 | People | RegisterPlayerValidatorTests | — | — | `Birth_date_range(date: "2026-12-05", valid: False)` |
| 21 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "12 345", valid: False)` |
| 22 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "12", valid: False)` |
| 23 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "12.345", valid: False)` |
| 24 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "123", valid: True)` |
| 25 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "AB12345678901234567X", valid: True)` |
| 26 | People | RegisterPlayerValidatorTests | — | — | `Document_format(number: "AB12345678901234567XY", valid: False)` |
| 27 | People | RegisterPlayerValidatorTests | — | — | `Only_an_adult_is_their_own_guardian(birthDate: "2008-12-04", adult: True)` |
| 28 | People | RegisterPlayerValidatorTests | — | — | `Only_an_adult_is_their_own_guardian(birthDate: "2008-12-05", adult: False)` |
| 29 | People | RegisterPlayerValidatorTests | — | — | `Player_and_guardian_are_different_people(type: Cc, number: "ab1", valid: False)` |
| 30 | People | RegisterPlayerValidatorTests | — | — | `Player_and_guardian_are_different_people(type: Ce, number: "AB1", valid: True)` |
| 31 | People | UpdatePlayerValidatorTests | HU-02.12 | 6 | `The_status_is_required` |
| 32 | Tenancy | InviteMemberValidatorTests | HU-01.03 | 3 | `Only_the_owner_role_is_rejected(role: Admin, valid: True)` |
| 33 | Tenancy | InviteMemberValidatorTests | HU-01.03 | 3 | `Only_the_owner_role_is_rejected(role: Owner, valid: False)` |
| 34 | Tenancy | InviteMemberValidatorTests | HU-01.03 | 3 | `Only_the_owner_role_is_rejected(role: Staff, valid: True)` |
| 35 | Tenancy | InviteMemberValidatorTests | HU-01.03 | 3 | `Only_the_owner_role_is_rejected(role: Viewer, valid: True)` |
| 36 | Tenancy | RenameTenantValidatorTests | — | — | `The_name_has_at_most_100_characters_after_trimming` |
| 37 | Tenancy | RenameTenantValidatorTests | HU-01.10 | 2 | `An_empty_name_is_invalid(name: "   ")` |
| 38 | Tenancy | RenameTenantValidatorTests | HU-01.10 | 2 | `An_empty_name_is_invalid(name: "")` |
| 39 | Tenancy | RenameTenantValidatorTests | HU-01.10 | 2 | `An_empty_name_is_invalid(name: null)` |
| 40 | Tenancy | SlugGeneratorTests | HU-01.01 | 5 | `Generates_the_slug_and_the_next_one_when_taken` |
| 41 | Tenancy | SlugGeneratorTests | HU-01.01 | 5 | `Keeps_40_characters_with_the_suffix_and_cuts_at_a_hyphen` |
| 42 | Tenancy | SlugGeneratorTests | HU-01.01 | 5 | `Name_without_letters_or_numbers_has_no_candidates` |
| 43 | Tenancy | SlugGeneratorTests | HU-01.01 | 5 | `Removes_accents_and_joins_hyphens` |
| 44 | Tenancy | SlugGeneratorTests | HU-01.01 | 5 | `Skips_reserved_slugs` |
| 45 | Tenancy | TaxIdCheckDigitTests | HU-01.07 | 8 | `Check_digit_matches(taxId: "800197268", expected: '4')` |
| 46 | Tenancy | TaxIdCheckDigitTests | HU-01.07 | 8 | `Check_digit_matches(taxId: "900000001", expected: '2')` |
| 47 | Tenancy | TaxIdCheckDigitTests | HU-01.07 | 8 | `Check_digit_matches(taxId: "900000003", expected: '7')` |
| 48 | Tenancy | TaxIdCheckDigitTests | HU-01.07 | 8 | `Check_digit_matches(taxId: "901234567", expected: '7')` |
| 49 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Create_assigns_TenantId_from_context_and_overrides_any_value` |
| 50 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Create_without_tenant_throws` |
| 51 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Modifying_TenantId_throws` |
| 52 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Remove_of_entity_from_another_tenant_throws` |
| 53 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Update_and_remove_of_own_tenant_entity_work` |
| 54 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Update_and_remove_with_foreign_Id_and_own_TenantId_do_not_touch_the_foreign_row` |
| 55 | Tenancy | TenantSaveChangesInterceptorTests | — | — | `Update_of_unloaded_entity_from_another_tenant_throws` |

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
| People | ChangeGuardianLinkTests | HU-02.04, HU-02.13 | 19 |
| People | ConsentTests | HU-02.02 | 26 |
| People | CorrectPersonTests | HU-02.10, HU-02.13 | 21 |
| People | DeletePersonTests | HU-02.03, HU-02.11 | 20 |
| People | LinkGuardianTests | HU-02.03, HU-02.13 | 28 |
| People | RegisterPlayerTests | HU-02.01, HU-02.18 | 34 |
| People | SearchGuardiansTests | HU-02.14 | 20 |
| People | SearchPlayersTests | HU-02.08, HU-02.13, HU-02.14, HU-02.15, HU-02.16, HU-02.19 | 32 |
| People | UnlinkGuardianTests | HU-02.09 | 14 |
| People | UpdatePlayerTests | HU-02.12, HU-02.19 | 14 |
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
| 28 | People | ChangeGuardianLinkTests | HU-02.13 | 4 | `Notifications_need_the_guardian_phone` |
| 29 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Other_roles_cannot_change(role: "STAFF")` |
| 30 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Other_roles_cannot_change(role: "VIEWER")` |
| 31 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Self_is_not_removed` |
| 32 | People | ChangeGuardianLinkTests | HU-02.04 | — | `The_audit_log_says_which_links_changed` |
| 33 | People | ChangeGuardianLinkTests | HU-02.04 | — | `The_current_primary_changes_nothing` |
| 34 | People | ChangeGuardianLinkTests | HU-02.04 | — | `Two_changes_at_once_keep_one_primary` |
| 35 | People | ConsentTests | HU-02.02 | — | `A_session_is_required` |
| 36 | People | ConsentTests | HU-02.02 | — | `Adults_authorize_for_themselves_and_minors_never_do` |
| 37 | People | ConsentTests | HU-02.02 | — | `An_active_consent_is_not_repeated` |
| 38 | People | ConsentTests | HU-02.02 | — | `An_unlinked_guardian_cannot_authorize` |
| 39 | People | ConsentTests | HU-02.02 | — | `Another_academy_is_isolated` |
| 40 | People | ConsentTests | HU-02.02 | — | `Changes_are_audited` |
| 41 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "channel", value: null)` |
| 42 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "grantedByPersonId", value: null)` |
| 43 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "policyVersion", value: "1 0")` |
| 44 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "policyVersion", value: "123456789012345678901")` |
| 45 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "policyVersion", value: null)` |
| 46 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "purpose", value: "HEALTH")` |
| 47 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "purpose", value: null)` |
| 48 | People | ConsentTests | HU-02.02 | — | `Invalid_data(field: "subjectPersonId", value: null)` |
| 49 | People | ConsentTests | HU-02.02 | — | `Permissions` |
| 50 | People | ConsentTests | HU-02.02 | — | `Registers_the_consent_of_a_linked_guardian(role: "ADMIN", purpose: "IMAGES", channel: "PAPER")` |
| 51 | People | ConsentTests | HU-02.02 | — | `Registers_the_consent_of_a_linked_guardian(role: "OWNER", purpose: "GENERAL", channel: "APP")` |
| 52 | People | ConsentTests | HU-02.02 | — | `Registers_the_consent_of_a_linked_guardian(role: "STAFF", purpose: "GENERAL", channel: "WHATSAPP")` |
| 53 | People | ConsentTests | HU-02.02 | — | `Revoked_consents_can_be_granted_again_and_the_list_shows_both` |
| 54 | People | ConsentTests | HU-02.02 | — | `Revokes_once_without_deleting(role: "ADMIN")` |
| 55 | People | ConsentTests | HU-02.02 | — | `Revokes_once_without_deleting(role: "OWNER")` |
| 56 | People | ConsentTests | HU-02.02 | — | `Saved_consents_are_immutable` |
| 57 | People | ConsentTests | HU-02.02 | — | `The_list_needs_a_person` |
| 58 | People | ConsentTests | HU-02.02 | — | `The_same_consent_at_once` |
| 59 | People | ConsentTests | HU-02.02 | — | `Two_revocations_at_once` |
| 60 | People | ConsentTests | HU-02.02 | — | `Unknown_people_and_consents_are_not_found` |
| 61 | People | CorrectPersonTests | HU-02.10 | — | `A_document_belongs_to_one_person` |
| 62 | People | CorrectPersonTests | HU-02.10 | — | `A_failure_changes_nothing` |
| 63 | People | CorrectPersonTests | HU-02.10 | — | `A_session_is_required` |
| 64 | People | CorrectPersonTests | HU-02.10 | — | `Another_academy_is_isolated` |
| 65 | People | CorrectPersonTests | HU-02.10 | — | `Corrects_the_data_sent(role: "ADMIN")` |
| 66 | People | CorrectPersonTests | HU-02.10 | — | `Corrects_the_data_sent(role: "OWNER")` |
| 67 | People | CorrectPersonTests | HU-02.10 | — | `Guardians_and_grantors_stay_adults` |
| 68 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"birthDate\":\"1899-12-31\"}", field: "birthDate")` |
| 69 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"birthDate\":\"2999-01-01\"}", field: "birthDate")` |
| 70 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"documentNumber\":\"1.088\"}", field: "documentNumber")` |
| 71 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"email\":\"correo\"}", field: "email")` |
| 72 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"firstName\":\"\"}", field: "firstName")` |
| 73 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"lastName\":\"Pérez\\u0000\"}", field: "lastName")` |
| 74 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{\"phone\":\"3101234567\"}", field: "phone")` |
| 75 | People | CorrectPersonTests | HU-02.10 | — | `Invalid_data(json: "{}", field: "body")` |
| 76 | People | CorrectPersonTests | HU-02.13 | 1 | `Migrant_documents_are_accepted` |
| 77 | People | CorrectPersonTests | HU-02.10 | — | `Only_players_and_guardians_are_found` |
| 78 | People | CorrectPersonTests | HU-02.10 | — | `Other_roles_cannot_correct(role: "STAFF")` |
| 79 | People | CorrectPersonTests | HU-02.10 | — | `Other_roles_cannot_correct(role: "VIEWER")` |
| 80 | People | CorrectPersonTests | HU-02.10 | — | `The_audit_log_hides_personal_data` |
| 81 | People | CorrectPersonTests | HU-02.10 | — | `Two_corrections_at_once_keep_both_fields` |
| 82 | People | DeletePersonTests | HU-02.11 | — | `A_deleted_document_can_be_registered_again` |
| 83 | People | DeletePersonTests | HU-02.03 | 10 | `A_deleted_guardian_document_can_be_linked_again` |
| 84 | People | DeletePersonTests | HU-02.11 | — | `A_failure_changes_nothing` |
| 85 | People | DeletePersonTests | HU-02.11 | — | `A_guardian_in_use_is_not_deleted` |
| 86 | People | DeletePersonTests | HU-02.11 | — | `A_person_with_the_other_role_is_not_deleted` |
| 87 | People | DeletePersonTests | HU-02.11 | — | `A_session_is_required` |
| 88 | People | DeletePersonTests | HU-02.11 | — | `Active_consents_block_deleting_a_player` |
| 89 | People | DeletePersonTests | HU-02.11 | — | `Another_academy_is_isolated` |
| 90 | People | DeletePersonTests | HU-02.11 | — | `Deletes_a_guardian_without_players(role: "ADMIN")` |
| 91 | People | DeletePersonTests | HU-02.11 | — | `Deletes_a_guardian_without_players(role: "OWNER")` |
| 92 | People | DeletePersonTests | HU-02.11 | — | `Deletes_a_player(role: "ADMIN")` |
| 93 | People | DeletePersonTests | HU-02.11 | — | `Deletes_a_player(role: "OWNER")` |
| 94 | People | DeletePersonTests | HU-02.11 | — | `Deleting_and_consenting_at_once_leave_no_consent_of_a_deleted_player` |
| 95 | People | DeletePersonTests | HU-02.11 | — | `Deleting_and_linking_a_guardian_at_once_leave_no_link_to_a_deleted_person` |
| 96 | People | DeletePersonTests | HU-02.11 | — | `Deleting_and_linking_a_player_at_once_leave_no_link_to_a_deleted_person` |
| 97 | People | DeletePersonTests | HU-02.11 | — | `Guardians_left_without_players_are_deleted_with_the_player` |
| 98 | People | DeletePersonTests | HU-02.11 | — | `Missing_or_deleted_people_are_not_found` |
| 99 | People | DeletePersonTests | HU-02.11 | — | `Other_roles_cannot_delete(role: "STAFF")` |
| 100 | People | DeletePersonTests | HU-02.11 | — | `Other_roles_cannot_delete(role: "VIEWER")` |
| 101 | People | DeletePersonTests | HU-02.11 | — | `The_audit_log_keeps_who_and_when_without_personal_data` |
| 102 | People | LinkGuardianTests | HU-02.03 | — | `A_failure_leaves_nothing` |
| 103 | People | LinkGuardianTests | HU-02.03 | — | `A_guardian_is_linked_once` |
| 104 | People | LinkGuardianTests | HU-02.13 | 3 | `A_new_guardian_without_notifications_needs_no_phone` |
| 105 | People | LinkGuardianTests | HU-02.03 | — | `A_session_is_required` |
| 106 | People | LinkGuardianTests | HU-02.03 | — | `A_viewer_cannot_link` |
| 107 | People | LinkGuardianTests | HU-02.03 | — | `Another_academy_is_isolated` |
| 108 | People | LinkGuardianTests | HU-02.03 | — | `Existing_people_are_reused_without_changes` |
| 109 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "documentNumber", value: "1.088")` |
| 110 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "documentType", value: null)` |
| 111 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "email", value: "correo")` |
| 112 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "existingGuardianId", value: "0199aaaa-0000-7000-8000-000000000001")` |
| 113 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "firstName", value: null)` |
| 114 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "lastName", value: "Pérez\0")` |
| 115 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "phone", value: "3101234567")` |
| 116 | People | LinkGuardianTests | HU-02.03 | — | `Invalid_data(field: "relationship", value: null)` |
| 117 | People | LinkGuardianTests | HU-02.03 | — | `Links_a_new_guardian(role: "ADMIN")` |
| 118 | People | LinkGuardianTests | HU-02.03 | — | `Links_a_new_guardian(role: "OWNER")` |
| 119 | People | LinkGuardianTests | HU-02.03 | — | `Links_a_new_guardian(role: "STAFF")` |
| 120 | People | LinkGuardianTests | HU-02.03 | — | `Notifications_can_be_off` |
| 121 | People | LinkGuardianTests | HU-02.13 | 4 | `Notifications_need_the_guardian_phone` |
| 122 | People | LinkGuardianTests | HU-02.03 | — | `Players_of_any_status(status: "ACTIVE")` |
| 123 | People | LinkGuardianTests | HU-02.03 | — | `Players_of_any_status(status: "GRADUATED")` |
| 124 | People | LinkGuardianTests | HU-02.03 | — | `Players_of_any_status(status: "INACTIVE")` |
| 125 | People | LinkGuardianTests | HU-02.03 | — | `The_audit_log_hides_personal_data` |
| 126 | People | LinkGuardianTests | HU-02.03 | — | `The_guardian_is_another_adult` |
| 127 | People | LinkGuardianTests | HU-02.03 | — | `The_same_link_at_once(isNew: False)` |
| 128 | People | LinkGuardianTests | HU-02.03 | — | `The_same_link_at_once(isNew: True)` |
| 129 | People | LinkGuardianTests | HU-02.03 | — | `Unknown_player_or_guardian_is_not_found` |
| 130 | People | RegisterPlayerTests | HU-02.01 | — | `A_failure_leaves_nothing` |
| 131 | People | RegisterPlayerTests | HU-02.01 | — | `A_player_is_registered_once` |
| 132 | People | RegisterPlayerTests | HU-02.01 | — | `A_session_is_required` |
| 133 | People | RegisterPlayerTests | HU-02.01 | — | `A_viewer_cannot_register` |
| 134 | People | RegisterPlayerTests | HU-02.01 | — | `Ambiguous_guardian` |
| 135 | People | RegisterPlayerTests | HU-02.01 | — | `An_adult_is_their_own_guardian` |
| 136 | People | RegisterPlayerTests | HU-02.01 | — | `An_unknown_guardian_is_not_found` |
| 137 | People | RegisterPlayerTests | HU-02.01 | — | `Another_academy_is_isolated` |
| 138 | People | RegisterPlayerTests | HU-02.18 | 3 | `Another_database_error_is_not_hidden` |
| 139 | People | RegisterPlayerTests | HU-02.01 | — | `Existing_people_are_reused_without_changes` |
| 140 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "documentNumber", value: null)` |
| 141 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "documentType", value: null)` |
| 142 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "email", value: "correo")` |
| 143 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "firstName", value: null)` |
| 144 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "phone", value: "3101234567")` |
| 145 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "guardian", field: "phone", value: null)` |
| 146 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "birthDate", value: "2999-01-01")` |
| 147 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "birthDate", value: null)` |
| 148 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "documentNumber", value: "1.088")` |
| 149 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "documentType", value: null)` |
| 150 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "firstName", value: null)` |
| 151 | People | RegisterPlayerTests | HU-02.01 | — | `Invalid_data(part: "player", field: "lastName", value: "Pérez\0")` |
| 152 | People | RegisterPlayerTests | HU-02.01 | — | `Join_date_uses_the_time_zone_of_the_academy(timezone: "Pacific/Kiritimati")` |
| 153 | People | RegisterPlayerTests | HU-02.01 | — | `Join_date_uses_the_time_zone_of_the_academy(timezone: "Pacific/Pago_Pago")` |
| 154 | People | RegisterPlayerTests | HU-02.01 | — | `Minors_need_another_adult` |
| 155 | People | RegisterPlayerTests | HU-02.01 | — | `Missing_parts(part: "guardian")` |
| 156 | People | RegisterPlayerTests | HU-02.01 | — | `Missing_parts(part: "player")` |
| 157 | People | RegisterPlayerTests | HU-02.01 | — | `Missing_parts(part: "relationship")` |
| 158 | People | RegisterPlayerTests | HU-02.01 | — | `Registers_a_player_with_a_new_guardian(role: "ADMIN")` |
| 159 | People | RegisterPlayerTests | HU-02.01 | — | `Registers_a_player_with_a_new_guardian(role: "OWNER")` |
| 160 | People | RegisterPlayerTests | HU-02.01 | — | `Registers_a_player_with_a_new_guardian(role: "STAFF")` |
| 161 | People | RegisterPlayerTests | HU-02.01 | — | `The_audit_log_hides_personal_data` |
| 162 | People | RegisterPlayerTests | HU-02.18 | 2 | `The_same_new_guardian_at_once` |
| 163 | People | RegisterPlayerTests | HU-02.18 | 1 | `The_same_player_at_once` |
| 164 | People | SearchGuardiansTests | — | — | `A_session_is_required` |
| 165 | People | SearchGuardiansTests | HU-02.14 | 6 | `Deleted_unknown_and_other_academy_guardians_are_not_found` |
| 166 | People | SearchGuardiansTests | HU-02.14 | 1 | `Every_role_searches_guardians_by_name(role: "ADMIN")` |
| 167 | People | SearchGuardiansTests | HU-02.14 | 1 | `Every_role_searches_guardians_by_name(role: "OWNER")` |
| 168 | People | SearchGuardiansTests | HU-02.14 | 1 | `Every_role_searches_guardians_by_name(role: "STAFF")` |
| 169 | People | SearchGuardiansTests | HU-02.14 | 1 | `Every_role_searches_guardians_by_name(role: "VIEWER")` |
| 170 | People | SearchGuardiansTests | HU-02.14 | 2 | `Invalid_or_forbidden_searches(role: "STAFF", query: "documentNumber=42123456", status: BadRequest, code: "VALIDATION_ERROR")` |
| 171 | People | SearchGuardiansTests | HU-02.14 | 2 | `Invalid_or_forbidden_searches(role: "STAFF", query: "documentType=CC", status: BadRequest, code: "VALIDATION_ERROR")` |
| 172 | People | SearchGuardiansTests | HU-02.14 | 2 | `Invalid_or_forbidden_searches(role: "STAFF", query: "documentType=XX&documentNumber=42123456", status: BadRequest, code: "VALIDATION_ERROR")` |
| 173 | People | SearchGuardiansTests | HU-02.14 | 2 | `Invalid_or_forbidden_searches(role: "STAFF", query: "search=%00", status: BadRequest, code: "VALIDATION_ERROR")` |
| 174 | People | SearchGuardiansTests | HU-02.14 | 2 | `Invalid_or_forbidden_searches(role: "VIEWER", query: "documentType=CC&documentNumber=42123456", status: Forbidden, code: "INSUFFICIENT_ROLE")` |
| 175 | People | SearchGuardiansTests | HU-02.14 | 3, 5 | `Profile_has_contact_and_players(role: "ADMIN", seesPrivateData: True)` |
| 176 | People | SearchGuardiansTests | HU-02.14 | 3, 5 | `Profile_has_contact_and_players(role: "OWNER", seesPrivateData: True)` |
| 177 | People | SearchGuardiansTests | HU-02.14 | 3, 5 | `Profile_has_contact_and_players(role: "STAFF", seesPrivateData: True)` |
| 178 | People | SearchGuardiansTests | HU-02.14 | 3, 5 | `Profile_has_contact_and_players(role: "VIEWER", seesPrivateData: False)` |
| 179 | People | SearchGuardiansTests | HU-02.14 | 2 | `The_exact_document_finds_the_guardian(role: "ADMIN")` |
| 180 | People | SearchGuardiansTests | HU-02.14 | 2 | `The_exact_document_finds_the_guardian(role: "OWNER")` |
| 181 | People | SearchGuardiansTests | HU-02.14 | 2 | `The_exact_document_finds_the_guardian(role: "STAFF")` |
| 182 | People | SearchGuardiansTests | HU-02.14 | 1 | `The_search_finds_the_complete_document(role: "STAFF", found: 1)` |
| 183 | People | SearchGuardiansTests | HU-02.14 | 1 | `The_search_finds_the_complete_document(role: "VIEWER", found: 0)` |
| 184 | People | SearchPlayersTests | HU-02.08 | — | `A_session_is_required` |
| 185 | People | SearchPlayersTests | HU-02.08 | — | `Every_role_searches_by_part_of_the_name(role: "ADMIN")` |
| 186 | People | SearchPlayersTests | HU-02.08 | — | `Every_role_searches_by_part_of_the_name(role: "OWNER")` |
| 187 | People | SearchPlayersTests | HU-02.08 | — | `Every_role_searches_by_part_of_the_name(role: "STAFF")` |
| 188 | People | SearchPlayersTests | HU-02.08 | — | `Every_role_searches_by_part_of_the_name(role: "VIEWER")` |
| 189 | People | SearchPlayersTests | HU-02.08 | — | `Filters_by_status(query: "", expected: "A,G,I")` |
| 190 | People | SearchPlayersTests | HU-02.08 | — | `Filters_by_status(query: "status=", expected: "A,G,I")` |
| 191 | People | SearchPlayersTests | HU-02.08 | — | `Filters_by_status(query: "status=ACTIVE,GRADUATED", expected: "A,G")` |
| 192 | People | SearchPlayersTests | HU-02.08 | — | `Filters_by_status(query: "status=INACTIVE", expected: "I")` |
| 193 | People | SearchPlayersTests | HU-02.08 | — | `Invalid_parameters_are_rejected(query: "search=a%00b")` |
| 194 | People | SearchPlayersTests | HU-02.08 | — | `Invalid_parameters_are_rejected(query: "status=0")` |
| 195 | People | SearchPlayersTests | HU-02.08 | — | `Invalid_parameters_are_rejected(query: "status=ACTIVE,")` |
| 196 | People | SearchPlayersTests | HU-02.08 | — | `Invalid_parameters_are_rejected(query: "status=OTHER")` |
| 197 | People | SearchPlayersTests | HU-02.08 | — | `Only_players_are_listed` |
| 198 | People | SearchPlayersTests | HU-02.08 | — | `Order_is_stable_between_pages` |
| 199 | People | SearchPlayersTests | HU-02.08 | — | `Players_of_another_academy_are_not_visible` |
| 200 | People | SearchPlayersTests | HU-02.16, HU-02.13, HU-02.14 | 3, 4, 5 (HU-02.16); 2 (HU-02.13); 4 (HU-02.14) | `Profile_has_guardians_and_balance_and_hides_private_data_from_viewers(role: "ADMIN", seesPrivateData: True)` |
| 201 | People | SearchPlayersTests | HU-02.16, HU-02.13, HU-02.14 | 3, 4, 5 (HU-02.16); 2 (HU-02.13); 4 (HU-02.14) | `Profile_has_guardians_and_balance_and_hides_private_data_from_viewers(role: "OWNER", seesPrivateData: True)` |
| 202 | People | SearchPlayersTests | HU-02.16, HU-02.13, HU-02.14 | 3, 4, 5 (HU-02.16); 2 (HU-02.13); 4 (HU-02.14) | `Profile_has_guardians_and_balance_and_hides_private_data_from_viewers(role: "STAFF", seesPrivateData: True)` |
| 203 | People | SearchPlayersTests | HU-02.16, HU-02.13, HU-02.14 | 3, 4, 5 (HU-02.16); 2 (HU-02.13); 4 (HU-02.14) | `Profile_has_guardians_and_balance_and_hides_private_data_from_viewers(role: "VIEWER", seesPrivateData: False)` |
| 204 | People | SearchPlayersTests | HU-02.08 | — | `Search_has_a_maximum_length(length: 100, status: OK)` |
| 205 | People | SearchPlayersTests | HU-02.08 | — | `Search_has_a_maximum_length(length: 101, status: BadRequest)` |
| 206 | People | SearchPlayersTests | HU-02.15 | 7 | `Search_has_age_and_consent_and_filters_players_without_consent` |
| 207 | People | SearchPlayersTests | HU-02.08 | — | `Staff_search_by_the_complete_document(role: "ADMIN")` |
| 208 | People | SearchPlayersTests | HU-02.08 | — | `Staff_search_by_the_complete_document(role: "OWNER")` |
| 209 | People | SearchPlayersTests | HU-02.08 | — | `Staff_search_by_the_complete_document(role: "STAFF")` |
| 210 | People | SearchPlayersTests | HU-02.08 | — | `Unknown_player_is_not_found` |
| 211 | People | SearchPlayersTests | HU-02.08 | — | `Viewers_do_not_find_players_by_document` |
| 212 | People | SearchPlayersTests | HU-02.08 | — | `Wildcards_are_literal(search: "%", expected: "N Uno%")` |
| 213 | People | SearchPlayersTests | HU-02.08 | — | `Wildcards_are_literal(search: "\\", expected: "N Tres\\")` |
| 214 | People | SearchPlayersTests | HU-02.08 | — | `Wildcards_are_literal(search: "_", expected: "N Dos_")` |
| 215 | People | SearchPlayersTests | HU-02.08 | — | `Words_are_found_in_any_order` |
| 216 | People | UnlinkGuardianTests | HU-02.09 | — | `A_failure_changes_nothing` |
| 217 | People | UnlinkGuardianTests | HU-02.09 | — | `A_session_is_required` |
| 218 | People | UnlinkGuardianTests | HU-02.09 | — | `Active_consents_block_the_unlink` |
| 219 | People | UnlinkGuardianTests | HU-02.09 | — | `An_unknown_link_is_not_found` |
| 220 | People | UnlinkGuardianTests | HU-02.09 | — | `An_unlinked_guardian_can_be_linked_again` |
| 221 | People | UnlinkGuardianTests | HU-02.09 | — | `Another_academy_is_isolated` |
| 222 | People | UnlinkGuardianTests | HU-02.09 | — | `Other_roles_cannot_unlink(role: "STAFF")` |
| 223 | People | UnlinkGuardianTests | HU-02.09 | — | `Other_roles_cannot_unlink(role: "VIEWER")` |
| 224 | People | UnlinkGuardianTests | HU-02.09 | — | `The_audit_log_keeps_the_whole_link` |
| 225 | People | UnlinkGuardianTests | HU-02.09 | — | `The_primary_is_not_unlinked` |
| 226 | People | UnlinkGuardianTests | HU-02.09 | — | `Unlinking_and_consenting_at_once_leave_no_stray_consent` |
| 227 | People | UnlinkGuardianTests | HU-02.09 | — | `Unlinking_and_making_primary_at_once_keep_one_primary` |
| 228 | People | UnlinkGuardianTests | HU-02.09 | — | `Unlinks_a_guardian(role: "ADMIN")` |
| 229 | People | UnlinkGuardianTests | HU-02.09 | — | `Unlinks_a_guardian(role: "OWNER")` |
| 230 | People | UpdatePlayerTests | HU-02.12 | — | `A_failure_changes_nothing` |
| 231 | People | UpdatePlayerTests | HU-02.12 | — | `A_session_is_required` |
| 232 | People | UpdatePlayerTests | HU-02.12 | — | `Another_academy_is_isolated` |
| 233 | People | UpdatePlayerTests | HU-02.12 | — | `Changes_the_status(role: "ADMIN")` |
| 234 | People | UpdatePlayerTests | HU-02.12 | — | `Changes_the_status(role: "OWNER")` |
| 235 | People | UpdatePlayerTests | HU-02.19 | 5 | `Corrects_the_date_the_player_joined` |
| 236 | People | UpdatePlayerTests | HU-02.12 | — | `Invalid_status(json: "{\"status\":\"RETIRED\"}", namesTheField: False)` |
| 237 | People | UpdatePlayerTests | HU-02.12 | — | `Invalid_status(json: "{\"status\":null}", namesTheField: True)` |
| 238 | People | UpdatePlayerTests | HU-02.12 | — | `Invalid_status(json: "{}", namesTheField: True)` |
| 239 | People | UpdatePlayerTests | HU-02.12 | — | `Only_players_are_found` |
| 240 | People | UpdatePlayerTests | HU-02.12 | — | `Other_roles_cannot_change_it(role: "STAFF")` |
| 241 | People | UpdatePlayerTests | HU-02.12 | — | `Other_roles_cannot_change_it(role: "VIEWER")` |
| 242 | People | UpdatePlayerTests | HU-02.12 | — | `The_audit_log_keeps_the_change` |
| 243 | People | UpdatePlayerTests | HU-02.12 | — | `The_same_status_changes_nothing` |
| 244 | Plataforma | AppApiRoleTests | — | — | `Api_connects_as_app_api_and_does_not_bypass_rls` |
| 245 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `App_api_cannot_update_or_delete_audit_logs(sql: "delete from public.audit_logs")` |
| 246 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `App_api_cannot_update_or_delete_audit_logs(sql: "update public.audit_logs set entity = 'x'")` |
| 247 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Audit_logs_are_isolated_per_academy` |
| 248 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Audit_logs_record_create_update_and_delete_with_before_and_after` |
| 249 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Columns_marked_AuditIgnore_are_redacted_in_audit_logs` |
| 250 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Create_and_update_fill_audit_columns_from_the_current_user` |
| 251 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `EF_rejects_modified_or_deleted_AuditLog(modify: False, sync: False)` |
| 252 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `EF_rejects_modified_or_deleted_AuditLog(modify: False, sync: True)` |
| 253 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `EF_rejects_modified_or_deleted_AuditLog(modify: True, sync: False)` |
| 254 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `EF_rejects_modified_or_deleted_AuditLog(modify: True, sync: True)` |
| 255 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Forged_remove_with_B_id_and_A_tenant_leaves_B_intact_and_writes_no_audit_row` |
| 256 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Ignoring_only_SoftDelete_shows_own_deleted_rows_and_never_other_academies` |
| 257 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Member_of_A_cannot_update_or_delete_a_row_of_B_by_id` |
| 258 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Physical_delete_is_rejected_for_app_api(table: "audit_logs")` |
| 259 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Physical_delete_is_rejected_for_app_api(table: "tenant_invitations")` |
| 260 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Physical_delete_is_rejected_for_app_api(table: "tenant_members")` |
| 261 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Physical_delete_is_rejected_for_app_api(table: "test_items")` |
| 262 | Plataforma | AuditAndSoftDeleteTests | HU-00.10 | — | `Remove_is_a_soft_delete_hidden_from_lists_and_by_id` |
| 263 | Plataforma | AuditAndSoftDeleteTests | HU-04.05 | 2 | `Worker_without_user_is_recorded_as_SYSTEM` |
| 264 | Plataforma | AuthenticationTests | — | — | `Dev_me_returns_404_in_Production` |
| 265 | Plataforma | AuthenticationTests | — | — | `Protected_endpoint_returns_401_UNAUTHENTICATED_for_invalid_token(caso: "expired", token: Func`1 { Method = System.String <get_InvalidTokens>b__4_1(), Target = <>c { } })` |
| 266 | Plataforma | AuthenticationTests | — | — | `Protected_endpoint_returns_401_UNAUTHENTICATED_for_invalid_token(caso: "no token", token: Func`1 { Method = System.String <get_InvalidTokens>b__4_0(), Target = <>c { } })` |
| 267 | Plataforma | AuthenticationTests | — | — | `Protected_endpoint_returns_401_UNAUTHENTICATED_for_invalid_token(caso: "other issuer", token: Func`1 { Method = System.String <get_InvalidTokens>b__4_2(), Target = <>c { } })` |
| 268 | Plataforma | AuthenticationTests | — | — | `Protected_endpoint_returns_401_UNAUTHENTICATED_for_invalid_token(caso: "signed with another key", token: Func`1 { Method = System.String <get_InvalidTokens>b__4_3(), Target = <>c { } })` |
| 269 | Plataforma | AuthenticationTests | — | — | `Protected_endpoint_returns_401_UNAUTHENTICATED_for_invalid_token(caso: "tampered", token: Func`1 { Method = System.String Tampered(), Target = null })` |
| 270 | Plataforma | AuthenticationTests | — | — | `Valid_token_returns_its_claims` |
| 271 | Plataforma | ConnectionStringGuardTests | — | — | `Accepts_default_or_explicit_false(connectionString: "Host=h;Username=app_api")` |
| 272 | Plataforma | ConnectionStringGuardTests | — | — | `Accepts_default_or_explicit_false(connectionString: "Host=h;Username=app_api;No Reset On Close=false")` |
| 273 | Plataforma | ConnectionStringGuardTests | — | — | `Api_refuses_to_start_with_no_reset_on_close` |
| 274 | Plataforma | ConnectionStringGuardTests | — | — | `Api_refuses_to_start_without_connection_string` |
| 275 | Plataforma | ConnectionStringGuardTests | — | — | `Startup_services_validate_the_connection_string(connectionString: "Host=h;Username=app_api", rejected: False)` |
| 276 | Plataforma | ConnectionStringGuardTests | — | — | `Startup_services_validate_the_connection_string(connectionString: "Host=h;Username=app_api;No Reset On Close=true", rejected: True)` |
| 277 | Plataforma | ConnectionStringGuardTests | HU-00.05 | — | `Rejects_no_reset_on_close(connectionString: "Host=h;Username=app_api;No Reset On Close=true")` |
| 278 | Plataforma | ConnectionStringGuardTests | HU-00.05 | — | `Rejects_no_reset_on_close(connectionString: "Host=h;Username=app_api;NoResetOnClose=True")` |
| 279 | Plataforma | ConnectionStringGuardTests | HU-00.05 | — | `Rejects_no_reset_on_close(connectionString: "Host=h;Username=app_api;no reset on close = TRUE")` |
| 280 | Plataforma | ConnectionStringGuardTests | HU-00.06 | 5 | `Startup_fails_naming_the_missing_connection_string(connectionString: "   ")` |
| 281 | Plataforma | ConnectionStringGuardTests | HU-00.06 | 5 | `Startup_fails_naming_the_missing_connection_string(connectionString: "")` |
| 282 | Plataforma | ConnectionStringGuardTests | HU-00.06 | 5 | `Startup_fails_naming_the_missing_connection_string(connectionString: null)` |
| 283 | Plataforma | CoreSchemaTests | — | — | `Check_constraints_use_uppercase_codes_and_reject_other_values` |
| 284 | Plataforma | CoreSchemaTests | — | — | `Every_registered_enum_matches_its_column_check` |
| 285 | Plataforma | CoreSchemaTests | — | — | `Initial_migration_creates_core_tables_with_conventions` |
| 286 | Plataforma | CoreSchemaTests | — | — | `Rls_is_enabled_on_every_core_table` |
| 287 | Plataforma | CoreSchemaTests | — | — | `Unique_indexes_exist` |
| 288 | Plataforma | DatabaseHealthTests | — | — | `Health_db_returns_200_healthy_when_database_is_available` |
| 289 | Plataforma | DatabaseHealthTests | — | — | `Health_db_returns_503_when_database_does_not_respond` |
| 290 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `A_table_created_later_by_the_migrator_gives_no_privileges_to_client_roles` |
| 291 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "delete from public.tenant_members")` |
| 292 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "insert into public.audit_logs (id, tenant_id, acto"···)` |
| 293 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "select count(*) from public.tenants")` |
| 294 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "truncate public.audit_logs")` |
| 295 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "truncate public.tenants cascade")` |
| 296 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `App_api_cannot_use_set_role_authenticated_to_reach_public_tables(statement: "update public.tenants set name = name")` |
| 297 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `Supabase_client_roles_have_no_privileges_on_public_tables_or_sequences(role: "anon")` |
| 298 | Plataforma | DatabasePrivilegesTests | HU-00.10 | — | `Supabase_client_roles_have_no_privileges_on_public_tables_or_sequences(role: "authenticated")` |
| 299 | Plataforma | DatabasePrivilegesTests | HU-01.10, HU-02.09 | — | `App_api_keeps_only_its_legitimate_privileges` |
| 300 | Plataforma | RlsPolicyTests | HU-00.04 | 3 | `Person_in_two_academies_cannot_write_to_the_other_from_the_route_of_the_first` |
| 301 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Admin_cannot_promote_to_owner` |
| 302 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Consecutive_requests_on_the_same_connection_do_not_share_user_or_tenant` |
| 303 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Every_public_table_has_rls_enabled` |
| 304 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Member_of_A_cannot_read_B_even_without_application_filters` |
| 305 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Resolve_tenant_access_uses_the_session_user_and_functions_are_hardened` |
| 306 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Session_without_user_or_tenant_sees_nothing` |
| 307 | Plataforma | RlsPolicyTests | HU-00.05 | — | `Staff_cannot_delete_what_is_reserved_to_owner_or_admin` |
| 308 | Plataforma | SeedTests | — | — | `Seed_contains_development_cases_and_is_idempotent` |
| 309 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `Changing_the_TenantId_key_is_rejected_by_ef_and_by_the_database(table: "tenant_branding")` |
| 310 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `Changing_the_TenantId_key_is_rejected_by_ef_and_by_the_database(table: "tenant_legal_profiles")` |
| 311 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `Every_entity_with_a_TenantId_property_is_a_tenant_entity` |
| 312 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `Non_member_cannot_read_audit_logs_through_the_api_or_a_sql_session` |
| 313 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `TenantBranding_is_isolated_created_updated_and_audited` |
| 314 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `TenantInvitation_is_isolated_audited_and_never_exposes_token_hash` |
| 315 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `TenantLegalProfile_is_isolated_audited_and_never_exposes_credentials_ref` |
| 316 | Plataforma | TenantEntitiesAuditTests | HU-00.10 | — | `TenantMember_is_isolated_and_audited` |
| 317 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `A_session_is_required` |
| 318 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Accepting_is_audited_without_the_token` |
| 319 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Accepting_touches_nothing_else` |
| 320 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Another_email_is_rejected` |
| 321 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Existing_membership_is_not_changed(status: "ACTIVE", code: "ALREADY_MEMBER")` |
| 322 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Existing_membership_is_not_changed(status: "DISABLED", code: "MEMBER_DISABLED")` |
| 323 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Invited_user_accepts(role: "OWNER")` |
| 324 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Invited_user_accepts(role: "STAFF")` |
| 325 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Only_app_api_can_execute_the_function(role: "anon", allowed: False)` |
| 326 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Only_app_api_can_execute_the_function(role: "app_api", allowed: True)` |
| 327 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Only_app_api_can_execute_the_function(role: "authenticated", allowed: False)` |
| 328 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Only_app_api_can_execute_the_function(role: "service_role", allowed: False)` |
| 329 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Other_memberships_are_kept` |
| 330 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Simultaneous_accepts_create_one_membership` |
| 331 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Suspended_academy_is_rejected_and_hidden_from_other_emails` |
| 332 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Unconfirmed_email_is_rejected` |
| 333 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Unusable_tokens_are_rejected(change: "accepted_at = now()")` |
| 334 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Unusable_tokens_are_rejected(change: "expires_at = now() - interval '1 second'")` |
| 335 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Unusable_tokens_are_rejected(change: "revoked_at = now()")` |
| 336 | Tenancy | AcceptInvitationTests | HU-01.04 | — | `Unusable_tokens_are_rejected(change: "token_hash = 'renewed-' \|\| id::text")` |
| 337 | Tenancy | CreateTenantTests | HU-01.01 | — | `Concurrent_creations_get_different_slugs` |
| 338 | Tenancy | CreateTenantTests | HU-01.01 | — | `Creation_is_audited_with_the_admin_as_author(confirmed: False, ownerTable: "tenant_invitations")` |
| 339 | Tenancy | CreateTenantTests | HU-01.01 | — | `Creation_is_audited_with_the_admin_as_author(confirmed: True, ownerTable: "tenant_members")` |
| 340 | Tenancy | CreateTenantTests | HU-01.01 | — | `Database_rejects_creation_by_non_admins` |
| 341 | Tenancy | CreateTenantTests | HU-01.01 | — | `Existing_confirmed_owner_becomes_member` |
| 342 | Tenancy | CreateTenantTests | HU-01.01 | — | `Members_cannot_create_or_change_owner_invitations(role: "ADMIN")` |
| 343 | Tenancy | CreateTenantTests | HU-01.01 | — | `Members_cannot_create_or_change_owner_invitations(role: "OWNER")` |
| 344 | Tenancy | CreateTenantTests | HU-01.01 | — | `Missing_or_unconfirmed_owner_gets_an_invitation(hasUnconfirmedAccount: False)` |
| 345 | Tenancy | CreateTenantTests | HU-01.01 | — | `Missing_or_unconfirmed_owner_gets_an_invitation(hasUnconfirmedAccount: True)` |
| 346 | Tenancy | CreateTenantTests | HU-01.01 | — | `Name_without_letters_or_numbers_is_rejected` |
| 347 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "anon", signature: "public.create_platform_tenant(uuid, uuid, text, te"···, allowed: False)` |
| 348 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "anon", signature: "public.create_tenant(uuid, uuid, text, text, text,"···, allowed: False)` |
| 349 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "app_api", signature: "public.create_platform_tenant(uuid, uuid, text, te"···, allowed: True)` |
| 350 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "app_api", signature: "public.create_tenant(uuid, uuid, text, text, text,"···, allowed: False)` |
| 351 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "authenticated", signature: "public.create_platform_tenant(uuid, uuid, text, te"···, allowed: False)` |
| 352 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "authenticated", signature: "public.create_tenant(uuid, uuid, text, text, text,"···, allowed: False)` |
| 353 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "service_role", signature: "public.create_platform_tenant(uuid, uuid, text, te"···, allowed: False)` |
| 354 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_app_api_can_execute_the_public_function(role: "service_role", signature: "public.create_tenant(uuid, uuid, text, text, text,"···, allowed: False)` |
| 355 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_platform_admins_can_create(authenticated: False, status: Unauthorized, code: "UNAUTHENTICATED")` |
| 356 | Tenancy | CreateTenantTests | HU-01.01 | — | `Only_platform_admins_can_create(authenticated: True, status: Forbidden, code: "INSUFFICIENT_ROLE")` |
| 357 | Tenancy | CreateTenantTests | HU-01.01 | — | `Platform_admin_cannot_reach_any_academy` |
| 358 | Tenancy | CreateTenantTests | HU-01.01 | — | `Reserved_invalid_or_taken_slug_creates_nothing(slug: "", status: BadRequest, code: "VALIDATION_ERROR")` |
| 359 | Tenancy | CreateTenantTests | HU-01.01 | — | `Reserved_invalid_or_taken_slug_creates_nothing(slug: "Mala Forma", status: BadRequest, code: "VALIDATION_ERROR")` |
| 360 | Tenancy | CreateTenantTests | HU-01.01 | — | `Reserved_invalid_or_taken_slug_creates_nothing(slug: "admin", status: BadRequest, code: "VALIDATION_ERROR")` |
| 361 | Tenancy | CreateTenantTests | HU-01.01 | — | `Reserved_invalid_or_taken_slug_creates_nothing(slug: "los-pumas", status: Conflict, code: "SLUG_TAKEN")` |
| 362 | Tenancy | CreateTenantTests | HU-01.01 | — | `Reserved_invalid_or_taken_slug_creates_nothing(slug: "platform", status: BadRequest, code: "VALIDATION_ERROR")` |
| 363 | Tenancy | InvitationTests | HU-01.03 | — | `Academy_a_cannot_read_or_write_invitations_of_b` |
| 364 | Tenancy | InvitationTests | HU-01.03 | — | `Admin_invites_an_admin` |
| 365 | Tenancy | InvitationTests | HU-01.03 | — | `Existing_member_is_not_invited(status: "ACTIVE", code: "ALREADY_MEMBER")` |
| 366 | Tenancy | InvitationTests | HU-01.03 | — | `Existing_member_is_not_invited(status: "DISABLED", code: "MEMBER_DISABLED")` |
| 367 | Tenancy | InvitationTests | HU-01.03 | — | `Invalid_data_is_rejected(email: "a@test.com\r\nBcc: b@test.com", role: "STAFF")` |
| 368 | Tenancy | InvitationTests | HU-01.03 | — | `Invalid_data_is_rejected(email: "no-es-correo", role: "STAFF")` |
| 369 | Tenancy | InvitationTests | HU-01.03 | — | `Invalid_data_is_rejected(email: "nuevo@test.com", role: "COACH")` |
| 370 | Tenancy | InvitationTests | HU-01.03 | — | `Invalid_data_is_rejected(email: "nuevo@test.com", role: "OWNER")` |
| 371 | Tenancy | InvitationTests | HU-01.03 | — | `Inviting_again_renews_the_same_invitation` |
| 372 | Tenancy | InvitationTests | HU-01.03 | — | `Member_lookup_is_limited_to_the_session` |
| 373 | Tenancy | InvitationTests | HU-01.03 | — | `Nothing_is_saved_when_the_email_fails` |
| 374 | Tenancy | InvitationTests | HU-01.03 | — | `Only_app_api_can_execute_the_lookup(role: "anon", allowed: False)` |
| 375 | Tenancy | InvitationTests | HU-01.03 | — | `Only_app_api_can_execute_the_lookup(role: "app_api", allowed: True)` |
| 376 | Tenancy | InvitationTests | HU-01.03 | — | `Only_app_api_can_execute_the_lookup(role: "authenticated", allowed: False)` |
| 377 | Tenancy | InvitationTests | HU-01.03 | — | `Only_app_api_can_execute_the_lookup(role: "service_role", allowed: False)` |
| 378 | Tenancy | InvitationTests | HU-01.03 | — | `Other_roles_cannot_invite_or_list(role: "STAFF")` |
| 379 | Tenancy | InvitationTests | HU-01.03 | — | `Other_roles_cannot_invite_or_list(role: "VIEWER")` |
| 380 | Tenancy | InvitationTests | HU-01.03 | — | `Owner_and_admin_list_only_pending_invitations` |
| 381 | Tenancy | InvitationTests | HU-01.03 | — | `Owner_invites_a_staff_member` |
| 382 | Tenancy | InvitationTests | HU-01.03 | — | `Simultaneous_invitations_leave_only_one` |
| 383 | Tenancy | InvitationTests | HU-01.13 | 9 | `Email_link_opens_the_invitation_page` |
| 384 | Tenancy | InvitePageTests | HU-01.13 | — | `Config_has_only_public_values` |
| 385 | Tenancy | InvitePageTests | HU-01.13 | — | `Known_asset_is_served_with_its_type(file: "app.css", mediaType: "text/css")` |
| 386 | Tenancy | InvitePageTests | HU-01.13 | — | `Known_asset_is_served_with_its_type(file: "app.js", mediaType: "text/javascript")` |
| 387 | Tenancy | InvitePageTests | HU-01.13 | — | `Known_asset_is_served_with_its_type(file: "public-sans-400.ttf", mediaType: "font/ttf")` |
| 388 | Tenancy | InvitePageTests | HU-01.13 | — | `Known_asset_is_served_with_its_type(file: "public-sans-600.ttf", mediaType: "font/ttf")` |
| 389 | Tenancy | InvitePageTests | HU-01.13 | — | `Known_asset_is_served_with_its_type(file: "public-sans-700.ttf", mediaType: "font/ttf")` |
| 390 | Tenancy | InvitePageTests | HU-01.13 | — | `Page_is_the_same_for_any_token_and_has_the_security_headers` |
| 391 | Tenancy | InvitePageTests | HU-01.13 | — | `Unknown_asset_is_not_found(file: "..%2Fappsettings.json")` |
| 392 | Tenancy | InvitePageTests | HU-01.13 | — | `Unknown_asset_is_not_found(file: "index.html")` |
| 393 | Tenancy | InvitePageTests | HU-01.13 | — | `Unknown_asset_is_not_found(file: "other.js")` |
| 394 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Accepting_creates_the_profile(metadataPhone: "+573001112233", expectedPhone: "+570000000000", hasProfile: True)` |
| 395 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Accepting_creates_the_profile(metadataPhone: "+573001112233", expectedPhone: "+573001112233", hasProfile: False)` |
| 396 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Accepting_creates_the_profile(metadataPhone: "123", expectedPhone: null, hasProfile: False)` |
| 397 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Existing_account_is_rejected` |
| 398 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Invalid_input_is_rejected(fullName: "", phone: null, password: "Clave2026", field: "fullName")` |
| 399 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Invalid_input_is_rejected(fullName: "Ana Ruiz", phone: "3001112233", password: "Clave2026", field: "phone")` |
| 400 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Invalid_input_is_rejected(fullName: "Ana Ruiz", phone: null, password: "1234567", field: "password")` |
| 401 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Invited_user_without_an_account_joins` |
| 402 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Only_app_api_can_execute_the_function(role: "anon", allowed: False)` |
| 403 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Only_app_api_can_execute_the_function(role: "app_api", allowed: True)` |
| 404 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Only_app_api_can_execute_the_function(role: "authenticated", allowed: False)` |
| 405 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Only_app_api_can_execute_the_function(role: "service_role", allowed: False)` |
| 406 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Preview_and_join_do_not_cross_academies` |
| 407 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Unusable_invitations_are_rejected(change: "tenant_invitations set accepted_at = now()", status: Gone, code: "INVITATION_EXPIRED")` |
| 408 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Unusable_invitations_are_rejected(change: "tenant_invitations set expires_at = now() - interv"···, status: Gone, code: "INVITATION_EXPIRED")` |
| 409 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Unusable_invitations_are_rejected(change: "tenant_invitations set revoked_at = now()", status: Gone, code: "INVITATION_EXPIRED")` |
| 410 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Unusable_invitations_are_rejected(change: "tenant_invitations set token_hash = 'renewed-' \|\| "···, status: Gone, code: "INVITATION_EXPIRED")` |
| 411 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Unusable_invitations_are_rejected(change: "tenants set status = 'SUSPENDED'", status: Forbidden, code: "TENANT_SUSPENDED")` |
| 412 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Valid_invitation_is_previewed(hasAccount: False)` |
| 413 | Tenancy | JoinWithInvitationTests | HU-01.12 | — | `Valid_invitation_is_previewed(hasAccount: True)` |
| 414 | Tenancy | LegalProfileTests | HU-01.07 | — | `A_citizen_id_has_no_check_digit` |
| 415 | Tenancy | LegalProfileTests | HU-01.07 | — | `A_session_is_required` |
| 416 | Tenancy | LegalProfileTests | HU-01.07 | — | `Another_academy_is_isolated` |
| 417 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "address", value: "Cra 1\nX")` |
| 418 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "cityCode", value: "6600")` |
| 419 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "cityCode", value: "6600a")` |
| 420 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "email", value: "a@b.test\n")` |
| 421 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "email", value: "correo")` |
| 422 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "legalName", value: "Club\0")` |
| 423 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "phone", value: "3101234567")` |
| 424 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "taxId", value: "12345678901")` |
| 425 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "taxId", value: "12a45")` |
| 426 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "taxIdDv", value: "22")` |
| 427 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "taxIdDv", value: "3")` |
| 428 | Tenancy | LegalProfileTests | HU-01.07 | — | `Invalid_formats(field: "taxIdDv", value: null)` |
| 429 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_and_admin_read(role: "ADMIN", allowed: True)` |
| 430 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_and_admin_read(role: "OWNER", allowed: True)` |
| 431 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_and_admin_read(role: "STAFF", allowed: False)` |
| 432 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_and_admin_read(role: "VIEWER", allowed: False)` |
| 433 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_saves(role: "ADMIN")` |
| 434 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_saves(role: "STAFF")` |
| 435 | Tenancy | LegalProfileTests | HU-01.07 | — | `Only_owner_saves(role: "VIEWER")` |
| 436 | Tenancy | LegalProfileTests | HU-01.07 | — | `Owner_saves_and_replaces_the_legal_profile` |
| 437 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "address")` |
| 438 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "cityCode")` |
| 439 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "email")` |
| 440 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "legalName")` |
| 441 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "taxId")` |
| 442 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "taxIdType")` |
| 443 | Tenancy | LegalProfileTests | HU-01.07 | — | `Required_fields(field: "taxRegime")` |
| 444 | Tenancy | LegalProfileTests | HU-01.07 | — | `Saves_are_audited_once` |
| 445 | Tenancy | LegalProfileTests | HU-01.07 | — | `Saving_keeps_the_signed_agreement_and_the_invoicing_data` |
| 446 | Tenancy | LegalProfileTests | HU-01.07 | — | `The_database_rejects_the_signed_agreement_from_the_api(column: "dpa_accepted_at", value: "now()")` |
| 447 | Tenancy | LegalProfileTests | HU-01.07 | — | `The_database_rejects_the_signed_agreement_from_the_api(column: "dpa_accepted_version", value: "'9999'")` |
| 448 | Tenancy | LegalProfileTests | HU-01.07 | — | `Two_changes_at_once_do_not_mix` |
| 449 | Tenancy | LegalProfileTests | HU-01.07 | — | `Two_first_saves_at_once_keep_one_row` |
| 450 | Tenancy | LegalProfileTests | HU-01.07 | — | `Without_data_it_is_not_found` |
| 451 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Academy_without_branding_uses_its_name_and_the_list_is_sorted` |
| 452 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `App_api_acting_as_authenticated_is_rejected` |
| 453 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Database_returns_nothing_without_a_user` |
| 454 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Disabled_membership_and_suspended_academy_are_hidden` |
| 455 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Each_user_gets_only_their_academies` |
| 456 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Missing_session_is_rejected` |
| 457 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Only_app_api_can_execute_the_function(role: "anon", allowed: False)` |
| 458 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Only_app_api_can_execute_the_function(role: "app_api", allowed: True)` |
| 459 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Only_app_api_can_execute_the_function(role: "authenticated", allowed: False)` |
| 460 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `Only_app_api_can_execute_the_function(role: "service_role", allowed: False)` |
| 461 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `User_gets_every_academy_with_its_role` |
| 462 | Tenancy | ListMyTenantsTests | HU-01.02 | — | `User_without_memberships_gets_an_empty_list` |
| 463 | Tenancy | MemberTests | HU-01.05 | — | `A_membership_keeps_its_user_and_academy` |
| 464 | Tenancy | MemberTests | HU-01.05 | — | `A_session_is_required` |
| 465 | Tenancy | MemberTests | HU-01.05 | — | `Changes_are_audited_once` |
| 466 | Tenancy | MemberTests | HU-01.05 | — | `Invalid_status_is_rejected(json: "{ \"status\": \"DELETED\" }")` |
| 467 | Tenancy | MemberTests | HU-01.05 | — | `Invalid_status_is_rejected(json: "{ \"status\": null }")` |
| 468 | Tenancy | MemberTests | HU-01.05 | — | `Invalid_status_is_rejected(json: "{ }")` |
| 469 | Tenancy | MemberTests | HU-01.05 | — | `Members_are_isolated` |
| 470 | Tenancy | MemberTests | HU-01.05 | — | `Only_app_api_can_execute_the_function(role: "anon", allowed: False)` |
| 471 | Tenancy | MemberTests | HU-01.05 | — | `Only_app_api_can_execute_the_function(role: "app_api", allowed: True)` |
| 472 | Tenancy | MemberTests | HU-01.05 | — | `Only_app_api_can_execute_the_function(role: "authenticated", allowed: False)` |
| 473 | Tenancy | MemberTests | HU-01.05 | — | `Only_app_api_can_execute_the_function(role: "service_role", allowed: False)` |
| 474 | Tenancy | MemberTests | HU-01.05 | — | `Other_roles_cannot_change_the_status(role: "ADMIN")` |
| 475 | Tenancy | MemberTests | HU-01.05 | — | `Other_roles_cannot_change_the_status(role: "STAFF")` |
| 476 | Tenancy | MemberTests | HU-01.05 | — | `Other_roles_cannot_change_the_status(role: "VIEWER")` |
| 477 | Tenancy | MemberTests | HU-01.05 | — | `Other_roles_cannot_list(role: "STAFF")` |
| 478 | Tenancy | MemberTests | HU-01.05 | — | `Other_roles_cannot_list(role: "VIEWER")` |
| 479 | Tenancy | MemberTests | HU-01.05 | — | `Owner_and_admin_list_the_members(role: "ADMIN")` |
| 480 | Tenancy | MemberTests | HU-01.05 | — | `Owner_and_admin_list_the_members(role: "OWNER")` |
| 481 | Tenancy | MemberTests | HU-01.05 | — | `Owner_disables_a_member` |
| 482 | Tenancy | MemberTests | HU-01.05 | — | `Owner_reactivates_a_member` |
| 483 | Tenancy | MemberTests | HU-01.05 | — | `The_last_owner_cannot_be_disabled` |
| 484 | Tenancy | MemberTests | HU-01.05 | — | `Two_owners_cannot_disable_each_other_at_once` |
| 485 | Tenancy | MemberTests | HU-01.05 | — | `With_another_owner_an_owner_can_be_disabled(self: False)` |
| 486 | Tenancy | MemberTests | HU-01.05 | — | `With_another_owner_an_owner_can_be_disabled(self: True)` |
| 487 | Tenancy | RenameTenantTests | HU-01.10 | — | `A_session_is_required` |
| 488 | Tenancy | RenameTenantTests | HU-01.10 | — | `A_suspended_academy_is_not_renamed` |
| 489 | Tenancy | RenameTenantTests | HU-01.10 | — | `An_invalid_name_is_rejected(name: "   ")` |
| 490 | Tenancy | RenameTenantTests | HU-01.10 | — | `An_invalid_name_is_rejected(name: "")` |
| 491 | Tenancy | RenameTenantTests | HU-01.10 | — | `An_invalid_name_is_rejected(name: null)` |
| 492 | Tenancy | RenameTenantTests | HU-01.10 | — | `Another_academy_is_isolated` |
| 493 | Tenancy | RenameTenantTests | HU-01.10 | — | `Only_the_owner_renames(role: "ADMIN")` |
| 494 | Tenancy | RenameTenantTests | HU-01.10 | — | `Only_the_owner_renames(role: "STAFF")` |
| 495 | Tenancy | RenameTenantTests | HU-01.10 | — | `Only_the_owner_renames(role: "VIEWER")` |
| 496 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_and_admin_read_the_academy(role: "ADMIN", allowed: True)` |
| 497 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_and_admin_read_the_academy(role: "OWNER", allowed: True)` |
| 498 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_and_admin_read_the_academy(role: "STAFF", allowed: False)` |
| 499 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_and_admin_read_the_academy(role: "VIEWER", allowed: False)` |
| 500 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_renames_and_my_academies_show_the_new_name(withBrand: False)` |
| 501 | Tenancy | RenameTenantTests | HU-01.10 | — | `Owner_renames_and_my_academies_show_the_new_name(withBrand: True)` |
| 502 | Tenancy | RenameTenantTests | HU-01.10 | — | `Renaming_is_audited_once` |
| 503 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "business_type = 'ACADEMY'")` |
| 504 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "currency = 'USD'")` |
| 505 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "settings = '{}'")` |
| 506 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "slug = 'otro'")` |
| 507 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "status = 'SUSPENDED'")` |
| 508 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "suspended_reason = 'x'")` |
| 509 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_api_cannot_change_other_columns(change: "timezone = 'UTC'")` |
| 510 | Tenancy | RenameTenantTests | HU-01.10 | — | `The_owner_session_can_change_the_name_column` |
| 511 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `A_revoked_invitation_cannot_be_accepted` |
| 512 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `A_session_is_required` |
| 513 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Another_academys_invitation_is_not_found` |
| 514 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Only_pending_invitations_are_revoked(change: "accepted_at = now()")` |
| 515 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Only_pending_invitations_are_revoked(change: "revoked_at = now() - interval '1 day'")` |
| 516 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Owner_and_admin_revoke_a_pending_invitation(role: "ADMIN")` |
| 517 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Owner_and_admin_revoke_a_pending_invitation(role: "OWNER")` |
| 518 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Revoking_is_audited` |
| 519 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Staff_and_viewer_cannot_revoke(role: "STAFF")` |
| 520 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `Staff_and_viewer_cannot_revoke(role: "VIEWER")` |
| 521 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `The_owner_invitation_cannot_be_revoked(role: "ADMIN")` |
| 522 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `The_owner_invitation_cannot_be_revoked(role: "OWNER")` |
| 523 | Tenancy | RevokeInvitationTests | HU-01.06 | — | `The_same_email_can_be_invited_again` |
| 524 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Admin_sends_and_resends_the_invitation` |
| 525 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_is_saved_when_the_email_fails` |
| 526 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_to_send(setup: "MISSING", status: NotFound, code: "RESOURCE_NOT_FOUND")` |
| 527 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_to_send(setup: "update public.tenant_invitations set accepted_at ="···, status: Conflict, code: "NO_PENDING_INVITATION")` |
| 528 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_to_send(setup: "update public.tenant_invitations set revoked_at = "···, status: Conflict, code: "NO_PENDING_INVITATION")` |
| 529 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_to_send(setup: "update public.tenant_invitations set role = 'ADMIN"···, status: Conflict, code: "NO_PENDING_INVITATION")` |
| 530 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Nothing_to_send(setup: "update public.tenants set status = 'SUSPENDED' whe"···, status: Forbidden, code: "TENANT_SUSPENDED")` |
| 531 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Only_app_api_can_execute_the_function(role: "anon", allowed: False)` |
| 532 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Only_app_api_can_execute_the_function(role: "app_api", allowed: True)` |
| 533 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Only_app_api_can_execute_the_function(role: "authenticated", allowed: False)` |
| 534 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Only_app_api_can_execute_the_function(role: "service_role", allowed: False)` |
| 535 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Only_platform_admins_can_send` |
| 536 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Sending_gives_no_access_and_touches_nothing_else` |
| 537 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Sending_is_audited_without_the_token` |
| 538 | Tenancy | SendOwnerInvitationTests | HU-01.09 | — | `Simultaneous_sends_leave_one_valid_link` |
| 539 | Tenancy | TenantIsolationTests | — | — | `Active_member_of_active_tenant_continues` |
| 540 | Tenancy | TenantIsolationTests | — | — | `Create_ignores_tenantId_in_body_and_uses_the_route_tenant` |
| 541 | Tenancy | TenantIsolationTests | — | — | `Forged_update_and_delete_of_B_row_from_A_do_not_modify_it` |
| 542 | Tenancy | TenantIsolationTests | — | — | `Forged_update_and_delete_with_B_id_and_A_tenant_do_not_touch_B_and_leak_nothing` |
| 543 | Tenancy | TenantIsolationTests | — | — | `Member_of_A_cannot_write_B_rows` |
| 544 | Tenancy | TenantIsolationTests | — | — | `Member_of_A_lists_only_A_rows_and_gets_404_for_B_rows` |
| 545 | Tenancy | TenantIsolationTests | — | — | `Member_of_two_tenants_sees_only_the_route_tenant_rows` |
| 546 | Tenancy | TenantIsolationTests | — | — | `Non_member_disabled_member_and_unknown_tenant_are_indistinguishable_404` |
| 547 | Tenancy | TenantIsolationTests | — | — | `Suspended_tenant_returns_403_to_active_member_and_404_to_strangers` |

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
| 4 | Móvil | errors.test.ts | — | — | `error handling › assigns validation errors to the form fields` |
| 5 | Móvil | errors.test.ts | — | — | `error handling › calls the registered sign-out on a 401` |
| 6 | Móvil | errors.test.ts | — | — | `error handling › translates a known code and shows the trace id for an unknown one` |
| 7 | Móvil | formats.test.ts | HU-02.19 | 11 | `phones are grouped as typed and as read` |
| 8 | Móvil | formats.test.ts | HU-02.19 | 12 | `only numeric documents are read with dots` |
| 9 | Móvil | guardian-detail.test.ts | HU-02.14 | 7 | `a guardian row names the players by relationship` |
| 10 | Móvil | municipalities.test.ts | HU-01.11 | 7 | `municipality list › finds a municipality by name ignoring case` |
| 11 | Móvil | municipalities.test.ts | HU-01.11 | 7 | `municipality list › finds every municipality of a department` |
| 12 | Móvil | municipalities.test.ts | HU-01.11 | 7 | `municipality list › gives every municipality a unique 5-digit code` |
| 13 | Móvil | municipalities.test.ts | HU-01.11 | 7 | `municipality list › ignores accents in the text and in the data` |
| 14 | Móvil | municipalities.test.ts | HU-01.11 | 7 | `municipality list › returns nothing for a text that matches no municipality` |
| 15 | Móvil | root-layout.test.tsx | — | — | `renders the home screen inside the root layout providers` |
| 16 | Móvil | tenant-routing.test.tsx | — | — | `with a session and no active academy, a route in (app) shows select-tenant` |
