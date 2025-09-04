namespace Jgs.Errors.Spec.Results.Generic;

public abstract class WhenCatchingAnError
{
    protected bool CallbackIsExecuted;
    protected Result<int> CallbackResult;
    protected Result<int> OriginalResult;
    protected Result<int> Result;

    protected WhenCatchingAnError()
    {
        OriginalResult = CreateOriginalResult();
        Result = OriginalResult.Catch(Callback);
    }

    protected abstract Result<int> CreateOriginalResult();

    private Result<int> Callback(Error error)
    {
        CallbackIsExecuted = true;
        return CallbackResult = Success(2);
    }

    public class GivenAFailure : WhenCatchingAnError
    {
        #region Implementation

        protected override Result<int> CreateOriginalResult() => Failure<int>(new Error("failed"));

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

        protected override Result<int> CreateOriginalResult() => Success(1);

        #endregion

        #region Requirements

        [Fact]
        public void ThenCallbackIsNotExecuted() => CallbackIsExecuted.Should().BeFalse();

        [Fact]
        public void ThenResultIsPassedThrough() => Result.Should().BeSameAs(OriginalResult);

        #endregion
    }
}
