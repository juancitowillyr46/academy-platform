-- HU-02.08: text to search and sort names: lower case and without accents (each letter is split from its mark, and the marks are removed).
-- No "security definer" and no "set": it reads no tables, and this way PostgreSQL inlines it (half the time).
-- Every function is qualified with pg_catalog.
create or replace function public.normalize_search(p_value text)
returns text
language sql
immutable
as $$
  select pg_catalog.regexp_replace(pg_catalog.lower(pg_catalog.normalize(p_value, 'NFD')), U&'[\0300-\036F]', '', 'g')
$$;

-- Supabase grants EXECUTE by default: it is removed from everyone. The grant to app_api is in roles/app_api.sql.
revoke all on function public.normalize_search(text) from public, anon, authenticated, service_role;
