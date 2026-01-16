using API.app.Models;

namespace API.app.Functions.Controller
{
    public static class AddMovie
    {
        public static void Execute(MovieResponse response, Action saveMovies)
        {
            try
            {
                // Response nulo
                if (response == null)
                {
                    Console.WriteLine("Error: No se recibió ninguna respuesta del sistema.");
                    WaitFor.WaitForKeyPress();
                    return;
                }

                // Lista nula
                if (response.Movies == null)
                {
                    Console.WriteLine("Error: No se pudo cargar la lista de películas.");
                    WaitFor.WaitForKeyPress();
                    return;
                }

                Console.Write("Título: ");
                string? title = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(title))
                {
                    Console.WriteLine("Error: El título no puede estar vacío.");
                    WaitFor.WaitForKeyPress();
                    return;
                }

                Console.Write("Descripción: ");
                string? description = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(description))
                {
                    Console.WriteLine("Error: La descripción no puede estar vacía.");
                    WaitFor.WaitForKeyPress();
                    return;
                }

                Console.Write("Año: ");
                if (!int.TryParse(Console.ReadLine(), out int year))
                {
                    Console.WriteLine("Error: El año debe ser un número válido.");
                    WaitFor.WaitForKeyPress();
                    return;
                }

                Console.Write("URL de imagen: ");
                string? imageUrl = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(imageUrl))
                {
                    Console.WriteLine("Error: La URL de la imagen no puede estar vacía.");
                    WaitFor.WaitForKeyPress();
                    return;
                }

                Console.Write("Género: ");
                string? genre = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(genre))
                {
                    Console.WriteLine("Error: El género no puede estar vacío.");
                    WaitFor.WaitForKeyPress();
                    return;
                }

                Console.Write("Estrellas (1-5): ");
                if (!double.TryParse(Console.ReadLine(), out double stars) || stars < 1 || stars > 5)
                {
                    Console.WriteLine("Error: Las estrellas deben ser un número entre 1 y 5.");
                    WaitFor.WaitForKeyPress();
                    return;
                }

                // Generar nuevo ID
                int newId = response.Movies.Count > 0
                    ? response.Movies.Max(m => m.Id)!.Value + 1
                    : 1;

                // Añadir película
                response.Movies.Add(new Movie
                {
                    Id = newId,
                    Title = title,
                    Description = description,
                    Year = year,
                    Image_url = imageUrl,
                    Genre = genre,
                    Stars = stars
                });

                saveMovies();
                Console.WriteLine("Película añadida correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ocurrió un error inesperado al añadir la película.");
                Console.WriteLine($"Detalle técnico: {ex.Message}");
            }

            WaitFor.WaitForKeyPress();
        }
    }
}
