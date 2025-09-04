namespace Jgs.Errors.Spec.Results;

public abstract class WhenExecutingACallback
{
    protected bool CallbackIsExecuted;
    protected Result CallbackResult;
    protected Result OriginalResult;
    protected Result Result;

    protected WhenExecutingACallback()
    {
        OriginalResult = CreateOriginalResult();
        Result = OriginalResult.Then(Callback);
    }

    protected abstract Result CreateOriginalResult();

    private Result Callback()
    {
        CallbackIsExecuted = true;
        return CallbackResult = Success();
    }

    public class GivenAFailure : WhenExecutingACallback
    {
        #region Implementation

        protected override Result CreateOriginalResult() => Failure(new Error("failed"));

        #endregion

        #region Requirements

        [Fact]
        public void ThenCallbackIsNotExecuted() => CallbackIsExecuted.Should().BeFalse();

        [Fact]
        public void ThenResultIsPassedThrough() => Result.Should().BeSameAs(OriginalResult);

        #endregion
    }

    public class GivenASuccess : WhenExecutingACallback
    {
        #region Implementation

        protected override Result CreateOriginalResult() => Success();

        #endregion

        #region Requirements

        [Fact]
        public void ThenCallbackIsExecuted() => CallbackIsExecuted.Should().BeTrue();

        [Fact]
        public void ThenResultIsCallbackResult() => Result.Should().BeSameAs(CallbackResult);

        #endregion
    }
}
