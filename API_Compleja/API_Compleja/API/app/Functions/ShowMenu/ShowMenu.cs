namespace ShowMenu
{
    using GetBy;
    using API.app.Functions.Controller;
    using API.Functions.Game;

    class Menu
    {
        public static async Task ShowMenu()
        {
            var controller = new MovieController();

            while (true)
            {
                Console.WriteLine("=========== CARTELERA CINE DEL FAN o SALA AUGUSTA o EL DEL PORTO PI o S'ECORXADOR o EL RIVOLI ===========");
                Console.WriteLine("1. Obtener Película Por Nombre       2. Obtener Película Por Nota");
                Console.WriteLine("3. Obtener Película Por Género       4. Mostrar Todas las Películas");
                Console.WriteLine("5. Añadir Película                   6. Modificar Película");
                Console.WriteLine("7. Eliminar Película                 8. MiniJuego");
                Console.WriteLine(">>> 9. Salir");

                Console.Write("\nElige: ");
                string? option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        await MovieName.GetMovieByName();
                        break;

                    case "2":
                        await MovieRate.GetMovieByRate();
                        break;

                    case "3":
                        await MovieGenre.GetMovieByGenre();
                        break;

                    case "4":
                        controller.Get();
                        break;

                    case "5":
                        controller.Add();
                        break;

                    case "6":
                        controller.Update();
                        break;

                    case "7":
                        controller.Delete();
                        break;

                    case "8":
                        await Game.PlayAsync();
                        break;

                    case "9":
                        Console.WriteLine("¡Muchas gracias por usar nuestro servicio!");
                        Environment.Exit(0);
                        break;

                    default:
                        Console.WriteLine("Opción no válida.\n");
                        break;
                }

                Console.Clear();
            }
        }
    }
}
