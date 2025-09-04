namespace Jgs.Errors.Spec.Results.Generic;

public abstract class WhenBindingAFunc
{
    protected bool CallbackIsExecuted;
    protected Result<int> CallbackResult;
    protected Result<int> OriginalResult;
    protected Result<int> Result;

    protected WhenBindingAFunc()
    {
        OriginalResult = CreateOriginalResult();
        Result = OriginalResult.Then(Callback);
    }

    protected abstract Result<int> CreateOriginalResult();

    private Result<int> Callback(int previous)
    {
        CallbackIsExecuted = true;
        return CallbackResult = Success(2);
    }

    public class GivenAFailure : WhenBindingAFunc
    {
        #region Implementation

        protected override Result<int> CreateOriginalResult() => Failure<int>(new Error("failed"));

        #endregion

        #region Requirements

        [Fact]
        public void ThenCallbackIsNotExecuted() => CallbackIsExecuted.Should().BeFalse();

        [Fact]
        public void ThenResultIsPassedThrough() => Result.Should().BeSameAs(OriginalResult);

        #endregion
    }

    public class GivenASuccess : WhenBindingAFunc
    {
        #region Implementation

        protected override Result<int> CreateOriginalResult() => Success(1);

        #endregion

        #region Requirements

        [Fact]
        public void ThenCallbackIsExecuted() => CallbackIsExecuted.Should().BeTrue();

        [Fact]
        public void ThenResultIsCallbackResult() => Result.Should().BeSameAs(CallbackResult);

        #endregion
    }
}
