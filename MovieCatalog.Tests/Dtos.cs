using System.Text.Json.Serialization;

namespace MovieCatalog.Tests
{
    public class MovieDto
    {
        [JsonPropertyName("id")] public string? Id { get; set; }

        [JsonPropertyName("title")] public string? Title { get; set; }

        [JsonPropertyName("description")] public string? Description { get; set; }
    }

    public class ApiResponseDto
    {
        [JsonPropertyName("msg")] public string? Msg { get; set; }

        [JsonPropertyName("movie")] public MovieDto? Movie { get; set; }
    }
}