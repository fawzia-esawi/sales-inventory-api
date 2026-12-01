namespace SalesInventory.Api.Common;

public class ErrorResponse
{
    public bool Success { get; init; } = false;
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
    public string Message { get; init; } = string.Empty;
    public IReadOnlyList<string> Errors { get; init; } = Array.Empty<string>();
}