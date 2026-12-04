using AcademyPlatform.Modules.People.Features.ChangePlayerStatus;
using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.UnitTests.People;

public class ChangePlayerStatusValidatorTests
{
    // [Unit] HU-02.12, criterion 6.
    [Fact]
    public void The_status_is_required()
    {
        var validator = new ChangePlayerStatusValidator();
        Assert.True(validator.Validate(new ChangePlayerStatusRequest(PlayerStatus.Graduated)).IsValid);
        Assert.Equal(["Status"], validator.Validate(new ChangePlayerStatusRequest(null)).Errors.Select(e => e.PropertyName));
        Assert.Equal(["Status"], validator.Validate(new ChangePlayerStatusRequest((PlayerStatus)99)).Errors.Select(e => e.PropertyName));
    }
}
