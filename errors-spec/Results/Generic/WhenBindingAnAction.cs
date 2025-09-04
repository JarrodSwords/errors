namespace Jgs.Errors.Spec.Results.Generic;

public abstract class WhenBindingAnAction
{
    #region Setup

    protected bool CallbackIsExecuted;
    protected Result<int> OriginalResult;
    protected Result<int> Result;

    protected WhenBindingAnAction()
    {
        OriginalResult = CreateOriginalResult();
        Result = OriginalResult.Then(Callback);
    }

    #endregion

    #region Implementation

    private void Callback(int previous)
    {
        CallbackIsExecuted = true;
    }

    protected abstract Result<int> CreateOriginalResult();

    #endregion

    #region Requirements

    [Fact]
    public void ThenResultIsPassedThrough() => Result.Should().BeSameAs(OriginalResult);

    #endregion

    public class GivenAFailure : WhenBindingAnAction
    {
        #region Implementation

        protected override Result<int> CreateOriginalResult() => Failure<int>(new Error("failed"));

        #endregion

        #region Requirements

        [Fact]
        public void ThenCallbackIsNotExecuted() => CallbackIsExecuted.Should().BeFalse();

        #endregion
    }

    public class GivenASuccess : WhenBindingAnAction
    {
        #region Implementation

        protected override Result<int> CreateOriginalResult() => Success(1);

        #endregion

        #region Requirements

        [Fact]
        public void ThenCallbackIsExecuted() => CallbackIsExecuted.Should().BeTrue();

        #endregion
    }
}
