using System.Text.Json;
using API.app.Models;
using API.app.Functions.Controller;

namespace GetBy
{
    class MovieRate
    {
        public static async Task GetMovieByRate()
        {
            Console.Write("Introduce la nota de la película: ");

            if (!double.TryParse(Console.ReadLine(), out double rate))
            {
                Console.WriteLine("Entrada no válida");
                WaitFor.WaitForKeyPress();
                return;
            }
            
            // Si no está comprendido entre 0 y 5
            if (rate < 0 || rate > 5)
            {
                Console.WriteLine("Nota no válida.");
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

                // Filtrar películas con rating mayor al indicado
                var movies = response.Where(m => m.Stars >= rate - 0.2 && m.Stars <= rate + 0.2).ToList();

                if (movies.Count > 0)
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
                    Console.WriteLine("No se encontraron películas con esa nota.");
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
