using System.Text.Json.Serialization;
namespace DemoCompanion.Models.Webhost
{
    public class ErrorToken
    {
        [JsonPropertyName("error")]
        public string Error { get; set; }

        [JsonPropertyName("error_description")]
        public string? ErrorDescription { get; set; } = null;
    }
}
