namespace ObservatorioITM.API.DTOs.Response;

public class ApiResponseDTO<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string>? Errors { get; set; }

    public static ApiResponseDTO<T> Ok(T data, string message = "Operación Exitosa")
    {
        return new ApiResponseDTO<T>
        {
            Success = true,
            Message = message,
            Data = data
        };
    }

    public static ApiResponseDTO<T> Error(string message, List<string>? errors = null)
    {
        return new ApiResponseDTO<T>
        {
            Success = false,
            Message = message,
            Errors = errors
        };
    }
}