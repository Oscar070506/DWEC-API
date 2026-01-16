using System.Text.Json.Serialization;

namespace API.app.Models

{
    public class Movie
    {
        [JsonPropertyName("id")]
        public int? Id { get; set; }

        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("year")]
        public int? Year { get; set; }

        [JsonPropertyName("image_url")]
        public string? Image_url { get; set; }

        [JsonPropertyName("genre")]
        public string? Genre { get; set; }

        [JsonPropertyName("stars")]
        public double? Stars { get; set; }
    }

    public class MovieResponse
    {
        [JsonPropertyName("movies")]
        public List<Movie>? Movies { get; set; }
    }

}
