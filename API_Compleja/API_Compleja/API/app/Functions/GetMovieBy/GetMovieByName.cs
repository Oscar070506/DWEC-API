using System.Text.Json;
using API.app.Models;
using API.app.Functions.Controller;

namespace GetBy
{
    class MovieName
    {
        public static async Task GetMovieByName()
        {
            Console.Write("Introduce el nombre de la Pelicula: ");
            string? name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Nombre inválido.");
                WaitFor.WaitForKeyPress();
                return;
            }

            try
            {
                // Busca en el directorio el archivo json que se utilizará.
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

                // Buscar coincidencia exacta ignorando mayúsculas/minúsculas
                var movie = response
                    .FirstOrDefault(m => 
                        m.Title != null && 
                        m.Title.Equals(name, StringComparison.OrdinalIgnoreCase)
                    );

                if (movie != null)
                {
                    Console.WriteLine($"{movie.Title} ({movie.Year})");
                    Console.WriteLine($" - Descripción: {movie.Description}");
                    Console.WriteLine($" - Género: {movie.Genre}");
                    Console.WriteLine($" - Rating: {movie.Stars}☆");
                }
                else
                {
                    Console.WriteLine("Película no encontrada.");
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
