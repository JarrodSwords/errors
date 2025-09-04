namespace Jgs.Errors.Spec.Results;

public abstract class WhenCatchingAnError
{
    protected bool CallbackIsExecuted;
    protected Result CallbackResult;
    protected Result OriginalResult;
    protected Result Result;

    protected WhenCatchingAnError()
    {
        OriginalResult = CreateOriginalResult();
        Result = OriginalResult.Catch(Callback);
    }

    protected abstract Result CreateOriginalResult();

    private Result Callback(Error error)
    {
        CallbackIsExecuted = true;
        return CallbackResult = Success();
    }

    public class GivenAFailure : WhenCatchingAnError
    {
        #region Implementation

        protected override Result CreateOriginalResult() => Failure(new Error("failed"));

        #endregion

        #region Requirements

        [Fact]
        public void ThenCallbackIsExecuted() => CallbackIsExecuted.Should().BeTrue();

        [Fact]
        public void ThenResultIsCallbackResult() => Result.Should().BeSameAs(CallbackResult);

        #endregion
    }

    public class GivenASuccess : WhenCatchingAnError
    {
        #region Implementation

        protected override Result CreateOriginalResult() => Success();

        #endregion

        #region Requirements

        [Fact]
        public void ThenCallbackIsNotExecuted() => CallbackIsExecuted.Should().BeFalse();

        [Fact]
        public void ThenResultIsPassedThrough() => Result.Should().BeSameAs(OriginalResult);

        #endregion
    }
}
