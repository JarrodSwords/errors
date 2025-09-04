namespace Jgs.Errors.Spec.Results;

public abstract class WhenExecutingACallback
{
    protected bool CallbackWasExecuted;
    protected Result Result;

    protected WhenExecutingACallback()
    {
        Result = CreateResult();
        Result.Then(Callback);
    }

    protected Result Callback()
    {
        CallbackWasExecuted = true;
        return Success();
    }

    protected abstract Result CreateResult();

    public class GivenAFailure : WhenExecutingACallback
    {
        #region Implementation

        protected override Result CreateResult() => Success();

        #endregion

        #region Requirements

        [Fact]
        public void ThenCallbackIsNotExecuted() => CallbackWasExecuted.Should().BeTrue();

        #endregion
    }

    public class GivenASuccess : WhenExecutingACallback
    {
        #region Implementation

        protected override Result CreateResult() => Failure(new Error("failed"));

        #endregion

        #region Requirements

        [Fact]
        public void ThenCallbackIsExecuted() => CallbackWasExecuted.Should().BeFalse();

        #endregion
    }
}
