namespace Jgs.Errors.Spec.Results.Generic;

public class WhenInstantiatingASuccess
{
    #region Setup

    private readonly Result<int> _success;

    public WhenInstantiatingASuccess()
    {
        _success = CreateSuccess();
    }

    #endregion

    #region Implementation

    protected virtual Result<int> CreateSuccess() => Success(1);

    #endregion

    #region Requirements

    [Fact]
    public void ThenErrorIsNull() => _success.Error.Should().BeNull();

    [Fact]
    public void ThenResultIsASuccess() => _success.IsSuccess.Should().BeTrue();

    [Fact]
    public void ThenResultIsNotAFailure() => _success.IsFailure.Should().BeFalse();

    [Fact]
    public void ThenValueIsExpected() => _success.Value.Should().Be(1);

    #endregion

    public class FromImplicitConversion : WhenInstantiatingASuccess
    {
        protected override Result<int> CreateSuccess() => 1;
    }
}
