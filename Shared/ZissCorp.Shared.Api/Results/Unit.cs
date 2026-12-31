namespace ZissCorp.Shared.Api.Results;

/// <summary>
/// The value of a <see cref="Result{T}"/> for an operation that returns no data.
/// </summary>
public readonly record struct Unit
{
    public static readonly Unit Value = new();
}
