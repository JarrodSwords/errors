namespace Jgs.Errors;

public class Error : ValueObject
{
    public Error(string code, string? description = null)
    {
        Code = code;
        Description = description;
    }

    public void Deconstruct(out string code, out string? description)
    {
        code = Code;
        description = Description;
    }

    public string Code { get; }
    public string? Description { get; }

    #region Equality

    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Code;
    }

    #endregion
}
