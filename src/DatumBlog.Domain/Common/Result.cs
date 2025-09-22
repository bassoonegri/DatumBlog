namespace DatumBlog.Domain.Common;

public readonly struct Result<T>
{
    private readonly T? _value;
    public bool IsSuccess { get; }
    public T? Value => _value;
    public string? ErrorMessage { get; }

    private Result(T value) { _value = value; ErrorMessage = null; IsSuccess = true; }
    private Result(string error) { _value = default; ErrorMessage = error; IsSuccess = false; }

    public static Result<T> Ok(T value) => new(value);
    public static Result<T> Error(string error) => new(error);
}
