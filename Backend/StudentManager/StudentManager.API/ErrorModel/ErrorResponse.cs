using System.Text.Json;

namespace StudentManager.API.Models
{
    public class ErrorResponse
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;

        // This method converts the object to a JSON string
        public override string ToString() => JsonSerializer.Serialize(this);
    }
}