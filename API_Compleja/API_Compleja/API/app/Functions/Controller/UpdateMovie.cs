using API.app.Models;

namespace API.app.Functions.Controller
{
    public static class UpdateMovie
    {
        public static void Execute(MovieResponse response, Action saveMovies)
        {
            try
            {
                if (response == null)
                {
                    Console.WriteLine("Error: No se recibió ninguna respuesta del sistema.");
                    WaitFor.WaitForKeyPress();
                    return;
                }

                if (response.Movies == null)
                {
                    Console.WriteLine("Error: No se pudo cargar la lista de películas.");
                    WaitFor.WaitForKeyPress();
                    return;
                }

                Console.Write("ID de la película a modificar: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("Error: El ID debe ser un número válido.");
                    WaitFor.WaitForKeyPress();
                    return;
                }

                var movie = response.Movies.FirstOrDefault(m => m.Id == id);
                if (movie == null)
                {
                    Console.WriteLine("No se encontró la película.");
                    WaitFor.WaitForKeyPress();
                    return;
                }

                // Mostrar datos actuales
                Console.WriteLine("\nDatos actuales de la película:");
                Console.WriteLine($"Título: {movie.Title}");
                Console.WriteLine($"Descripción: {movie.Description}");
                Console.WriteLine($"Año: {movie.Year}");
                Console.WriteLine($"URL Imagen: {movie.Image_url}");
                Console.WriteLine($"Género: {movie.Genre}");
                Console.WriteLine($"Estrellas: {movie.Stars}");

                Console.WriteLine("\nDeja un campo vacío para mantener el valor actual.\n");

                // Título
                Console.Write("Nuevo título: ");
                string? newTitle = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newTitle))
                    movie.Title = newTitle;

                // Descripción
                Console.Write("Nueva descripción: ");
                string? newDescription = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newDescription))
                    movie.Description = newDescription;

                // Año
                Console.Write("Nuevo año: ");
                string? yearInput = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(yearInput))
                {
                    if (int.TryParse(yearInput, out int newYear))
                        movie.Year = newYear;
                    else
                    {
                        Console.WriteLine("Error: El año debe ser un número válido.");
                        WaitFor.WaitForKeyPress();
                        return;
                    }
                }

                // URL imagen
                Console.Write("Nueva URL de imagen: ");
                string? newImageUrl = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newImageUrl))
                    movie.Image_url = newImageUrl;

                // Género
                Console.Write("Nuevo género: ");
                string? newGenre = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newGenre))
                    movie.Genre = newGenre;

                // Estrellas
                Console.Write("Nuevas estrellas (1-5): ");
                string? starsInput = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(starsInput))
                {
                    if (double.TryParse(starsInput, out double newStars) && newStars >= 1 && newStars <= 5)
                        movie.Stars = newStars;
                    else
                    {
                        Console.WriteLine("Error: Las estrellas deben ser un número entre 1 y 5.");
                        WaitFor.WaitForKeyPress();
                        return;
                    }
                }

                saveMovies();
                Console.WriteLine("Película modificada correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ocurrió un error inesperado al modificar la película.");
                Console.WriteLine($"Detalle técnico: {ex.Message}");
            }

            WaitFor.WaitForKeyPress();
        }
    }
}
