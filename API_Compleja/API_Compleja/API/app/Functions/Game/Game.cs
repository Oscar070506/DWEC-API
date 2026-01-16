using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using API.app.Models;

namespace API.Functions.Game
{
    public static class Game
    {
        public static async Task PlayAsync()
        {
            Console.OutputEncoding = Encoding.UTF8;

            var movies = await LoadMoviesAsync();

            if (movies == null || movies.Count == 0)
            {
                Console.WriteLine("No se pudieron cargar las películas.");
                return;
            }

            // Se busca una película aleatoria entre toda la API
            var random = new Random();
            var movie = movies[random.Next(movies.Count)];

            Console.Clear();
            Console.WriteLine("ADIVINA LA PELÍCULA POR LA IMAGEN (RECORTADA)");
            Console.WriteLine("------------------------------------------------\n");

            // Se busca la imagen por su URL y se pasa a ASCII, mostrando parcialmente la misma
            try
            {
                var cropped = await GetCroppedImageAsync(movie.Image_url);
                var ascii = ImageToAscii(cropped, 60);
                Console.WriteLine(ascii);
            }
            catch
            {
                Console.WriteLine("No se pudo cargar la imagen. Mostrando solo la URL:");
                Console.WriteLine(movie.Image_url);
            }

            // Respuesta del usuario, que gane o pierda; acabará por mostrar la imagen entera
            // de la película a advinar. 
            Console.Write("\nTu respuesta: ");
            var guess = Console.ReadLine();

            if (guess.Trim().Equals(movie.Title, StringComparison.OrdinalIgnoreCase))
                Console.WriteLine("\n¡Correcto! Era: " + movie.Title);
            else
                Console.WriteLine("\n Incorrecto. Era: " + movie.Title);

            Console.WriteLine("\nImagen completa de la película:\n");

            try
            {
                var fullImage = await GetFullImageAsync(movie.Image_url);
                var asciiFull = ImageToAscii(fullImage, 110);
                Console.WriteLine(asciiFull);
            }
            catch
            {
                Console.WriteLine("No se pudo cargar la imagen completa.");
            }

            Console.WriteLine("\nPresiona una tecla para volver al menú...");
            Console.ReadKey();
        }

        // Se consigue la imagen entera en ASCII
        private static async Task<Image<Rgba32>> GetFullImageAsync(string url)
        {
            using var http = new HttpClient();
            var bytes = await http.GetByteArrayAsync(url);
            return Image.Load<Rgba32>(bytes);
        }

        // Se lee la API haciendo una lista de todas las películas para
        // conseguir su URL en caso de ser elegidas.
        private static async Task<List<Movie>> LoadMoviesAsync()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "app", "api", "movies.json");
            using var stream = File.OpenRead(path);
            return await JsonSerializer.DeserializeAsync<List<Movie>>(stream);
        }

        // Se recorta la imagen para mostrar un fragmento de la misma en ASCII.
        private static async Task<Image<Rgba32>> GetCroppedImageAsync(string url)
        {
            using var http = new HttpClient();
            var bytes = await http.GetByteArrayAsync(url);
            using var img = Image.Load<Rgba32>(bytes);

            var random = new Random();
            int cropSize = Math.Min(150, Math.Min(img.Width, img.Height));
            int x = random.Next(0, img.Width - cropSize);
            int y = random.Next(0, img.Height - cropSize);

            img.Mutate(i => i.Crop(new Rectangle(x, y, cropSize, cropSize)));
            return img.Clone();
        }

        // A partir de la URL se pasa la imagen a ASCII con una serie de caracteres específicos.
        private static string ImageToAscii(Image<Rgba32> img, int targetWidth)
        {
            var chars = "@$B%8&WM#*oahkbdpqwmZO0QLCJUYXzcvunxrjft/\\|()1{}[]?-_+~<>i!lI;:,\"^`'. ";
            double aspectCorrection = 0.55;

            int width = targetWidth;
            int height = (int)(img.Height * (width / (double)img.Width) * aspectCorrection);

            img.Mutate(x => x.Resize(width, height));
            var sb = new StringBuilder();

            for (int y = 0; y < img.Height; y++)
            {
                for (int x = 0; x < img.Width; x++)
                {
                    var pixel = img[x, y];
                    double brightness = 0.2126 * pixel.R + 0.7152 * pixel.G + 0.0722 * pixel.B;
                    int index = (int)(brightness * (chars.Length - 1) / 255);
                    sb.Append(chars[index]);
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }
    }
}
