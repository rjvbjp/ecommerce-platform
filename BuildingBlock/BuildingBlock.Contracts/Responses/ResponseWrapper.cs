namespace BuildingBlock.Contracts.Responses;
public static class ResponseMapper
{
    public static ApiResponse<T?> MapSuccess<T>(T? data, string message = "")
        => ApiResponse<T?>.SuccessResponse(data, message);

    public static ApiResponse<T> MapFailure<T>(string message,IDictionary<string, string[]> errors)
        => ApiResponse<T>.FailResponse(message,errors);

   public static ApiResponse<T> MapFailure<T>(string message)
        => ApiResponse<T>.FailResponse(message);
}