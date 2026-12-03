using AcademyPlatform.Modules.Tenancy.Features.InviteMember;
using AcademyPlatform.Modules.Tenancy.Persistence;

namespace AcademyPlatform.UnitTests.Tenancy;

public class InviteMemberValidatorTests
{
    // [Unit] HU-01.03, criterion 3.
    [Theory]
    [InlineData(InvitationRole.Owner, false)]
    [InlineData(InvitationRole.Admin, true)]
    [InlineData(InvitationRole.Staff, true)]
    [InlineData(InvitationRole.Viewer, true)]
    public void Only_the_owner_role_is_rejected(InvitationRole role, bool valid)
    {
        var result = new InviteMemberValidator().Validate(new InviteMemberRequest("nuevo@test.com", role));

        Assert.Equal(valid, result.IsValid);
        Assert.All(result.Errors, e => Assert.Equal("Role", e.PropertyName));
    }
}
