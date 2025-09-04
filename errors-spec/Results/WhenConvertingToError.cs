namespace Jgs.Errors.Spec.Results;

public class WhenConvertingToError
{
    #region Implementation

    public static IEnumerable<object[]> GetResults()
    {
        yield return new[] { Failure(new Error("failed")) };
        yield return new[] { Failure<int>(new Error("failed")) };
    }

    #endregion

    #region Requirements

    [Fact]
    public void GivenASuccess_ThenReturnNull()
    {
        ((Error) Success()).Should().BeNull();
    }

    [Theory]
    [MemberData(nameof(GetResults))]
    public void ThenReturnError(Result result)
    {
        ((Error) result).Should().Be(result.Error);
    }

    #endregion
}
