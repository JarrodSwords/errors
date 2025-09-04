namespace Jgs.Errors.Spec.Results;

public abstract class WhenExecutingACallback
{
    protected Result CallbackResult;
    protected bool CallbackWasExecuted;
    protected Result CurrentResult;
    protected Result OriginalResult;

    protected WhenExecutingACallback()
    {
        OriginalResult = CreateResult();
        CurrentResult = OriginalResult.Then(Callback);
    }

    protected Result Callback()
    {
        CallbackWasExecuted = true;
        return CallbackResult = Success();
    }

    protected abstract Result CreateResult();

    public class GivenAFailure : WhenExecutingACallback
    {
        #region Implementation

        protected override Result CreateResult() => Failure(new Error("failed"));

        #endregion

        #region Requirements

        [Fact]
        public void ThenCallbackIsNotExecuted() => CallbackWasExecuted.Should().BeFalse();

        [Fact]
        public void ThenResultIsPassedThrough() => CurrentResult.Should().BeSameAs(OriginalResult);

        #endregion
    }

    public class GivenASuccess : WhenExecutingACallback
    {
        #region Implementation

        protected override Result CreateResult() => Success();

        #endregion

        #region Requirements

        [Fact]
        public void ThenCallbackIsExecuted() => CallbackWasExecuted.Should().BeTrue();

        [Fact]
        public void ThenResultIsCallbackResult() => CurrentResult.Should().BeSameAs(CallbackResult);

        #endregion
    }
}
