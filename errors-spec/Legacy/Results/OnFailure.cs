namespace Jgs.Errors.Spec.Legacy.Results;

public class OnFailure
{
    #region Implementation

    public static IEnumerable<object[]> GetResults()
    {
        yield return new object[] { Success() };
        yield return new object[] { new Error("foo") };
    }

    #endregion

    #region Requirements

    [Theory]
    [MemberData(nameof(GetResults))]
    public void AfterFailure_ThenExecuteNextAction(Result nextResult)
    {
        var result = Failure(new Error("foo")).Catch(error => nextResult);

        result.Should().Be(nextResult);
    }

    [Theory]
    [MemberData(nameof(GetResults))]
    public void AfterFailure_ThenExecuteNextFunction(Result nextResult)
    {
        var result = Failure(new Error("foo")).Catch<bool>(error => true).Value;

        result.Should().Be(true);
    }

    [Theory]
    [MemberData(nameof(GetResults))]
    public void AfterSuccess_ThenBypassNextOperation(Result nextResult)
    {
        var originalResult = Success();

        var result = originalResult.Catch(error => nextResult);

        result.Should().Be(originalResult);
    }

    #endregion
}
