namespace RaizesNordeste.Domain.Errors;

public sealed class Error
{
    public string Code { get; }
    public object?[] Arguments { get; }

    public Error(string code, params object?[] arguments)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Error code cannot be empty.", nameof(code));

        Code = code;
        Arguments = arguments ?? [];
    }
}