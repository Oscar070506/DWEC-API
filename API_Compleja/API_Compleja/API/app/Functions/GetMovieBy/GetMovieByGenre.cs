using System.Text.Json;
using API.app.Models;
using API.app.Functions.Controller;


namespace GetBy
{
    class MovieGenre
    {
        public static async Task GetMovieByGenre()
        {
            Console.Write("Introduce el Género: ");
            string? name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Nombre inválido.");
                WaitFor.WaitForKeyPress();
                return;
            }

            try
            {
                string json = Path.Combine(
                    Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory)!.Parent!.Parent!.Parent!.FullName,
                    "app", "api", "movies.json"
                );

                string cinema = await File.ReadAllTextAsync(json);

                List<Movie>? response = JsonSerializer.Deserialize<List<Movie>>(cinema);

                Console.WriteLine();

                if (response == null || response.Count == 0)
                {
                    Console.WriteLine("No se pudieron cargar las Películas.");
                    WaitFor.WaitForKeyPress();
                    return;
                }

                // Como Genre es un string, se compara directamente
                var movies = response.Where(m => m.Genre != null &&m.Genre.Equals(name, StringComparison.OrdinalIgnoreCase)).ToList();

                if (movies.Any())
                {
                    foreach (var movie in movies)
                    {
                        Console.WriteLine($"{movie.Title} ({movie.Year})");
                        Console.WriteLine($" - Descripción: {movie.Description}");
                        Console.WriteLine($" - Género: {movie.Genre}");
                        Console.WriteLine($" - Rating: {movie.Stars}☆");
                        Console.WriteLine(new string('-', 40));
                    }
                }
                else
                {
                    Console.WriteLine($"No se encontraron películas del género {name}");
                }

                WaitFor.WaitForKeyPress();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al leer el archivo: {ex.Message}");
                WaitFor.WaitForKeyPress();
            }
        }
    }
}
