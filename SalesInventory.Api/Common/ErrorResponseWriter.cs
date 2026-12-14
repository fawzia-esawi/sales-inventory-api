namespace SalesInventory.Api.Common;

public static class ErrorResponseWriter
{
    public static Task WriteAsync(HttpResponse response, int statusCode, string message)
    {
        response.StatusCode = statusCode;
        return response.WriteAsJsonAsync(new ErrorResponse { Message = message });
    }
}