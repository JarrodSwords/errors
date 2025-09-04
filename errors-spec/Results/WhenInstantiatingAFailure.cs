namespace Jgs.Errors.Spec.Results;

public class WhenInstantiatingAFailure
{
    #region Setup

    private readonly Result _failure;

    public WhenInstantiatingAFailure()
    {
        _failure = CreateFailure();
    }

    #endregion

    #region Implementation

    protected virtual Result CreateFailure() => Failure(new Error("foo.failed"));

    #endregion

    #region Requirements

    [Fact]
    public void ThenErrorIsNull() => _failure.Error.Should().NotBeNull();

    [Fact]
    public void ThenResultIsAFailure() => _failure.IsFailure.Should().BeTrue();

    [Fact]
    public void ThenResultIsNotASuccess() => _failure.IsSuccess.Should().BeFalse();

    #endregion

    public class FromImplicitConversion : WhenInstantiatingAFailure
    {
        protected override Result CreateFailure() => new Error("foo.failed");
    }
}
