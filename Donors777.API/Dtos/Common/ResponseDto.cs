namespace Donors777.API.Dtos.Common
{
    // Estructura estándar para devolver todas las respuestas de la API
    public class ResponseDto<T>
    {
        public int StatusCode { get; set; }
        public bool Status { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
    }
}