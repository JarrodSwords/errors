namespace Jgs.Errors.Spec.Legacy.Results;

public class WhenCastingToValue
{
    #region Requirements

    [Fact]
    public void ThenReturnValue()
    {
        var result = Success(5);

        ((int) result).Should().Be(5);
    }

    #endregion
}
