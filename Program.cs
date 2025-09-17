using sprint_1_actividad_3.Ejercicios; 

namespace sprint_1_actividad_3;

public class Program
{
    public static void Main(string[] args)
    {

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("   MENÚ PRINCIPAL DE EJERCICIOS");
            Console.WriteLine("=====================================");
            Console.WriteLine("1. Colegio");
            Console.WriteLine("2. Banco");
            Console.WriteLine("3. Tienda");
            Console.WriteLine("4. Biblioteca");
            Console.WriteLine("5. Restaurante");
            Console.WriteLine("6. Parqueadero");
            Console.WriteLine("7. Cine");
            Console.WriteLine("8. Veterinaria");
            Console.WriteLine("9. Hotel");
            Console.WriteLine("10. Clínica");
            Console.WriteLine("11. Salir");
            Console.WriteLine("-------------------------------------");

            Console.Write("Elige una opción: ");
            string option = Console.ReadLine() ?? "";

            switch (option)
            {
                case "1": 
                    CollegeManager.Run(); 
                    break;
                case "2": BankManager.Run(); 
                    break;
                case "3": StoreManager.Run(); 
                    break;
                case "4": LibraryManager.Run(); 
                    break;
                case "5": RestaurantManager.Run(); 
                    break;
                case "6": ParkingManager.Run(); 
                    break;
                case "7": CinemaManager.Run(); 
                    break;
                case "8": PetManager.Run(); 
                    break;
                case "9": HotelManager.Run(); 
                    break;
                case "10": ClinicManager.Run(); 
                    break;
                case "11":
                    Console.WriteLine("¡Hasta luego!");
                    return;
                default:
                    Console.WriteLine("Opción no válida. Por favor, intenta de nuevo.");
                    break;
            }

            Console.WriteLine("\nPresiona Enter para volver al menú...");
            Console.ReadLine();
        }
    }
}