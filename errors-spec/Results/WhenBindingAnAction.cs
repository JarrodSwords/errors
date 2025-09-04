namespace Jgs.Errors.Spec.Results;

public abstract class WhenBindingAnAction
{
    #region Setup

    protected bool CallbackIsExecuted;
    protected Result OriginalResult;
    protected Result Result;

    protected WhenBindingAnAction()
    {
        OriginalResult = CreateOriginalResult();
        Result = OriginalResult.Then(Callback);
    }

    #endregion

    #region Implementation

    private void Callback()
    {
        CallbackIsExecuted = true;
    }

    protected abstract Result CreateOriginalResult();

    #endregion

    #region Requirements

    [Fact]
    public void ThenResultIsPassedThrough() => Result.Should().BeSameAs(OriginalResult);

    #endregion

    public class GivenAFailure : WhenBindingAnAction
    {
        #region Implementation

        protected override Result CreateOriginalResult() => Failure(new Error("failed"));

        #endregion

        #region Requirements

        [Fact]
        public void ThenCallbackIsNotExecuted() => CallbackIsExecuted.Should().BeFalse();

        #endregion
    }

    public class GivenASuccess : WhenBindingAnAction
    {
        #region Implementation

        protected override Result CreateOriginalResult() => Success();

        #endregion

        #region Requirements

        [Fact]
        public void ThenCallbackIsExecuted() => CallbackIsExecuted.Should().BeTrue();

        #endregion
    }
}
