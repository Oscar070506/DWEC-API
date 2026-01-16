using System.Text.Json;
using API.app.Models;

namespace API.app.Functions.Controller
{
    public class MovieController
    {
        private readonly string dataPath = Path.Combine(
                    Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory)!.Parent!.Parent!.Parent!.FullName,
                    "app", "api", "movies.json");

        public MovieResponse Response { get; private set; } = new MovieResponse
        {
            Movies = new List<Movie>()
        };

        public MovieController()
        {
            LoadMovies();
        }

        private void LoadMovies()
        {
            if (!File.Exists(dataPath))
            {
                Response.Movies = new List<Movie>();
                return;
            }

            string json = File.ReadAllText(dataPath);

            // Tu JSON es una lista → lo envolvemos manualmente
            var movies = JsonSerializer.Deserialize<List<Movie>>(json)!;

            Response.Movies = movies;
        }

        public void SaveMovies()
        {
            // Guardamos como lista, no como MovieResponse
            string json = JsonSerializer.Serialize(Response.Movies, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(dataPath, json);
        }

        // Métodos expuestos
        public void Get() => GetMovies.Execute(Response);
        public void Add() => AddMovie.Execute(Response, SaveMovies);
        public void Update() => UpdateMovie.Execute(Response, SaveMovies);
        public void Delete() => DeleteMovie.Execute(Response, SaveMovies);
    }
}
