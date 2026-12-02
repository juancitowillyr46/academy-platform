using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Integration.Tests;

[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class AppApiRoleTests(DatabaseFixture db)
{
    // [Int] Criterio 2: la API se conecta como app_api y no puede saltarse RLS.
    [Fact]
    public async Task Api_connects_as_app_api_and_does_not_bypass_rls()
    {
        await using var factory = new ApiFactory(db.AppApiConnectionString);
        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        string user = (await context.Database.SqlQuery<string>($"select current_user as \"Value\"").ToListAsync())[0];
        Assert.Equal("app_api", user);

        bool flags = (await context.Database.SqlQuery<bool>(
            $"select (rolbypassrls or rolsuper or rolinherit) as \"Value\" from pg_roles where rolname = 'app_api'").ToListAsync())[0];
        Assert.False(flags);

        bool isMember = (await context.Database.SqlQuery<bool>(
            $"select pg_has_role('app_api', 'authenticated', 'member') as \"Value\"").ToListAsync())[0];
        Assert.True(isMember);

        long seen = (await context.Database.SqlQuery<long>($"select count(*) as \"Value\" from public.tenants").ToListAsync())[0];
        long real = await db.ScalarAsync<long>("select count(*) from public.tenants");
        Assert.True(real > 0);
        Assert.Equal(0, seen);
    }
}
