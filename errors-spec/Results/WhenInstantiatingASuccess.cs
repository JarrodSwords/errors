namespace Jgs.Errors.Spec.Results;

public class WhenInstantiatingASuccess
{
    #region Setup

    private readonly Result _success = Success();

    #endregion

    #region Requirements

    [Fact]
    public void ThenErrorIsNull() => _success.Error.Should().BeNull();

    [Fact]
    public void ThenResultIsASuccess() => _success.IsSuccess.Should().BeTrue();

    [Fact]
    public void ThenResultIsNotAFailure() => _success.IsFailure.Should().BeFalse();

    #endregion
}
