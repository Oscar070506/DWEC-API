using API.app.Models;

namespace API.app.Functions.Controller
{
    public static class GetMovies
    {
        public static void Execute(MovieResponse response)
        {
            Console.WriteLine("\n======== LISTA DE PELÍCULAS ========");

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

                // Lista vacía
                if (response.Movies.Count == 0)
                {
                    Console.WriteLine("No hay películas registradas en este momento.");
                    WaitFor.WaitForKeyPress();
                    return;
                }

                foreach (var m in response.Movies)
                {
                    Console.WriteLine($"\nID: {m?.Id}");
                    Console.WriteLine($"Título: {m?.Title ?? "Desconocido"}");
                    Console.WriteLine($"Año: {m?.Year?.ToString() ?? "Desconocido"}");
                    Console.WriteLine($"Género: {m?.Genre ?? "Desconocido"}");
                    Console.WriteLine($"Estrellas: {m?.Stars?.ToString() ?? "Desconocido"}");
                    Console.WriteLine($"Descripción: {m?.Description ?? "Sin descripción"}");
                    Console.WriteLine($"Imagen: {m?.Image_url ?? "Sin URL"}");
                    Console.WriteLine("-------------------------------------");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ocurrió un error inesperado al mostrar las películas.");
                Console.WriteLine($"Detalle técnico: {ex.Message}");
            }

            WaitFor.WaitForKeyPress();
        }
    }
}
