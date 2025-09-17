namespace sprint_1_actividad_3.Ejercicios;

public class Hotel
{
    public string ClientName { get; set; }
    public int RoomNumber { get; set; }
    public int Nights { get; set; } 
    
    public Hotel(string clientName, int roomNumber, int nights)
    {
        ClientName = clientName;
        RoomNumber = roomNumber;
        Nights = nights;
    }
    
    public void showInformation()
    {
        Console.WriteLine("Informacion de la reserva:");
        Console.WriteLine($"Nombre del cliente: {ClientName}");
        Console.WriteLine($"Numero de habitacion: {RoomNumber}");
        Console.WriteLine($"Numero de noches: {Nights}");
    }
    
    public int calculateCost()
    {
        return Nights * 100;
    }
    
}

public static class HotelManager
{
    public static void Run()
    {
        List<Hotel> hotels = new List<Hotel>();
        string opcion;
        do
        {
            Console.WriteLine("Bienvenido al Hotel Manager");
            Console.WriteLine("1. Registrar una nueva reserva");
            Console.WriteLine("2. Consultar informacion de la reservas");
            Console.WriteLine("3. Calcular el costo total de la estadía según el valor de la noche.");
            Console.WriteLine("4. Salir");
            Console.WriteLine("Ingrese una opcion:");
            opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.WriteLine("Registro de reserva");
                    Console.WriteLine("Nombre del cliente");
                    string clientName = Console.ReadLine();
                    Console.WriteLine("Numero de habitacion");
                    int roomNumber = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Numero de noches");
                    int nights = Convert.ToInt32(Console.ReadLine());
                    
                    Console.WriteLine("\n ===== Reserva registrada exitosamente. ===== \n ");
                    
                    hotels.Add(new Hotel(clientName, roomNumber, nights));
                    
                    break;
                case "2":
                    Console.WriteLine("Consulta de reservas");
                    Console.WriteLine("Ingrese el nombre del cliente");
                    string clientNameToSearch = Console.ReadLine();
                    
                    foreach (Hotel hotel in hotels)
                    {
                        if (hotel.ClientName == clientNameToSearch)
                        {
                            Console.WriteLine($"Reserva encontrada: Cliente: {hotel.ClientName}, Habitacion: {hotel.RoomNumber}, Noches: {hotel.Nights}");
                        }
                    }
                    break;
                case "3":
                    Console.WriteLine("Calculo de costo");
                    Console.WriteLine("Ingrese el nombre del cliente");
                    string clientNameToCalculate = Console.ReadLine();
                    foreach (Hotel hotel in hotels)
                    {
                        if (hotel.ClientName == clientNameToCalculate)
                        {
                            Console.WriteLine($"Costo total de la estadia: {hotel.calculateCost()}");
                        }
                        else
                        {
                            Console.WriteLine("Cliente no encontrado.");
                        }
                        break;
                    }
                    break;
                case "4":
                    Console.WriteLine("Saliendo del gestor de hotel...");
                    break;
            }
            
        } while (opcion != "4");

        
    }
}

