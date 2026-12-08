namespace TSP_LAB1.Exceptions;

public sealed class InvalidRequestException(IDictionary<string, string[]> errors)
    : Exception("The request body does not satisfy the contract.")
{
    public IDictionary<string, string[]> Errors { get; } = errors;
}