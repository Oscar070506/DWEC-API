namespace API.app.Functions.Controller
{
    class WaitFor
    {
        public static void WaitForKeyPress()
        {
            Console.WriteLine("\n_____________________________________________");
            Console.WriteLine("Pulsa CUALQUIER TECLA para volver a Inicio...");
            Console.ReadKey();
            
            return; 
        }
    }
}