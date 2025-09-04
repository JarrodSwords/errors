namespace Jgs.Errors.Spec.Results.Generic;

public class WhenConvertingToValue
{
    #region Implementation

    public static IEnumerable<object[]> GetResults()
    {
        yield return new[] { Success(1) };
        yield return new[] { Success(2) };
    }

    #endregion

    #region Requirements

    [Theory]
    [MemberData(nameof(GetResults))]
    public void ThenReturnValue(Result<int> result) => ((int) result).Should().Be(result.Value);

    #endregion
}
