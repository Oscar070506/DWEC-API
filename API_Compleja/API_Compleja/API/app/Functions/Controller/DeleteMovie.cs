using API.app.Models;

namespace API.app.Functions.Controller
{
    public static class DeleteMovie
    {
        public static void Execute(MovieResponse response, Action saveMovies)
        {
            try
            {
                if (response == null)
                {
                    Console.WriteLine("Error: No se recibió ninguna respuesta del sistema.");
                    return;
                }

                if (response.Movies == null)
                {
                    Console.WriteLine("Error: No se pudo cargar la lista de películas.");
                    return;
                }

                Console.Write("ID de la película a borrar: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("Error: El ID debe ser un número válido.");
                    return;
                }

                // Se busca la película que coincida con el ID que puesto el usuario
                var movie = response.Movies.FirstOrDefault(m => m.Id == id);
                
                if (movie == null)
                {
                    Console.WriteLine("No se encontró la película.");
                    return;
                }

                // Mostrar datos de la película antes de eliminarla
                Console.WriteLine("\nDatos de la película seleccionada:");
                Console.WriteLine($"ID: {movie.Id}");
                Console.WriteLine($"Título: {movie.Title}");
                Console.WriteLine($"Descripción: {movie.Description}");
                Console.WriteLine($"Año: {movie.Year}");
                Console.WriteLine($"Género: {movie.Genre}");
                Console.WriteLine($"Estrellas: {movie.Stars}");
                Console.WriteLine($"Imagen: {movie.Image_url}");

                // Confirmar si el usuario esta seguro de eliminar dicha pelicula
                Console.Write("\n¿Desea eliminar esta película? (s/n): ");
                string? confirm = Console.ReadLine()?.Trim().ToLower();

                if (confirm != "s")
                {
                    Console.WriteLine("Operación cancelada. La película no ha sido eliminada.");
                    return;
                }

                // Eliminar película
                response.Movies.Remove(movie);
                saveMovies();
                Console.WriteLine("Película eliminada correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ocurrió un error inesperado al intentar eliminar la película.");
                Console.WriteLine($"Detalle técnico: {ex.Message}");
            }
        }
    }
}
