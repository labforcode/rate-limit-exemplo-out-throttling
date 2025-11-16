namespace WebApiClient.Adapters.DTOs;

public record ApiDto
{
    public int Code { get; init; }
    public bool Success { get; init; }
    public object Data { get; init; }
    public string Token { get; init; }
    public string Message { get; init; }
}