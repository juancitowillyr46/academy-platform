namespace AcademyPlatform.Integration.Tests;

[Collection(DatabaseTests.Name)]
[Trait("Category", "Verification")]
public sealed class SeedTests(DatabaseFixture db)
{
    // [V] Criterion 4: the seed includes the development cases and can be loaded again without errors.
    [Fact]
    public async Task Seed_contains_development_cases_and_is_idempotent()
    {
        await db.LoadSeedAsync();

        Assert.Equal(1, await db.ScalarAsync<long>(
            "select count(*) from tenants t join tenant_members m on m.tenant_id = t.id " +
            "where t.slug = 'los-pumas' and t.status = 'ACTIVE' and m.role = 'OWNER' and m.status = 'ACTIVE'"));
        Assert.Equal(1, await db.ScalarAsync<long>(
            "select count(*) from tenants t join tenant_members m on m.tenant_id = t.id " +
            "where t.slug = 'los-pumas' and m.role = 'STAFF' and m.status = 'ACTIVE'"));
        Assert.True(await db.ScalarAsync<long>("select count(*) from tenant_members where status = 'DISABLED'") >= 1);
        Assert.True(await db.ScalarAsync<long>(
            "select count(*) from profiles p where not exists (select 1 from tenant_members m where m.user_id = p.id)") >= 1);
        Assert.True(await db.ScalarAsync<long>(
            "select count(*) from (select user_id from tenant_members where status = 'ACTIVE' group by user_id having count(*) = 2) x") >= 1);
        Assert.True(await db.ScalarAsync<long>("select count(*) from tenants where status = 'SUSPENDED'") >= 1);
        Assert.Equal(await db.ScalarAsync<long>("select count(*) from profiles p join auth.users u on u.id = p.id where u.email like '%@test.com'"), await db.ScalarAsync<long>("select count(*) from auth.users where email like '%@test.com'"));
    }
}
