namespace Jgs.Errors.Spec;

public class WhenInstantiatingASuccess
{
    #region Setup

    private readonly Result _result = Success();

    #endregion

    #region Requirements

    [Fact]
    public void ThenErrorIsNull() => _result.Error.Should().BeNull();

    [Fact]
    public void ThenResultIsASuccess() => _result.IsSuccess.Should().BeTrue();

    [Fact]
    public void ThenResultIsNotAFailure() => _result.IsFailure.Should().BeFalse();

    #endregion
}
