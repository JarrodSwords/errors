namespace Jgs.Errors.Spec.Results.Generic;

public class WhenInstantiatingAFailure
{
    #region Setup

    private readonly Result<int> _failure;

    public WhenInstantiatingAFailure()
    {
        _failure = CreateFailure();
    }

    #endregion

    #region Implementation

    protected virtual Result<int> CreateFailure() => Failure<int>(new Error("foo.failed"));

    #endregion

    #region Requirements

    [Fact]
    public void ThenErrorIsNull() => _failure.Error.Should().NotBeNull();

    [Fact]
    public void ThenResultIsAFailure() => _failure.IsFailure.Should().BeTrue();

    [Fact]
    public void ThenResultIsNotASuccess() => _failure.IsSuccess.Should().BeFalse();

    [Fact]
    public void ThenValueIsNull() => _failure.Value.Should().Be(0);

    #endregion

    public class FromImplicitConversion : WhenInstantiatingAFailure
    {
        protected override Result<int> CreateFailure() => new Error("foo.failed");
    }
}
