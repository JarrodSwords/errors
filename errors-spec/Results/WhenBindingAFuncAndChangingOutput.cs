namespace Jgs.Errors.Spec.Results;

public abstract class WhenBindingAFuncAndChangingOutput
{
    protected bool CallbackIsExecuted;
    protected Result<int> CallbackResult;
    protected Result OriginalResult;
    protected Result Result;

    protected WhenBindingAFuncAndChangingOutput()
    {
        OriginalResult = CreateOriginalResult();
        Result = OriginalResult.Then(Callback);
    }

    protected abstract Result<int> CreateOriginalResult();

    private Result<int> Callback()
    {
        CallbackIsExecuted = true;
        return CallbackResult = Success(2);
    }

    public class GivenAFailure : WhenBindingAFuncAndChangingOutput
    {
        #region Implementation

        protected override Result<int> CreateOriginalResult() => Failure<int>(new Error("failed"));

        #endregion

        #region Requirements

        [Fact]
        public void ThenCallbackIsNotExecuted() => CallbackIsExecuted.Should().BeFalse();

        #endregion

        //todo: not sure if this should be legal or not.
        //[Fact]
        //public void ThenResultIsPassedThrough() => Result.Should().BeSameAs(OriginalResult);
    }

    public class GivenASuccess : WhenBindingAFuncAndChangingOutput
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
