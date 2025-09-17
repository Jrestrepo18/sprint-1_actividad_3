namespace sprint_1_actividad_3.Ejercicios
{
    public class ParkingItem
    {
        public string LicensePlate { get; set; }
        public string VehicleBrand { get; set; }
        
        public DateTime EntryTime { get; set; }
        
        public ParkingItem(string licensePlate, string vehicleBrand)
        {
            LicensePlate = licensePlate;
            VehicleBrand = vehicleBrand;
            EntryTime = DateTime.Now; 
        }

        public void showInformation()
        {
            Console.WriteLine("Informacion del vehiculo:");
            Console.WriteLine($"Placa: {LicensePlate}");
            Console.WriteLine($"Marca: {VehicleBrand}");
            Console.WriteLine($"Hora de entrada: {EntryTime:yyyy-MM-dd HH:mm:ss}");
        }
    }

    public static class ParkingManager
    {
        public static void Run()
        {
            const decimal RatePerHour = 3000m; // 

            List<ParkingItem> parkingItems = new List<ParkingItem>();
            string opcion;

            do
            {
                Console.WriteLine("\n===== Parking Manager =====");
                Console.WriteLine("1. Registrar Ingreso de Vehículo");
                Console.WriteLine("2. Registrar Salida y Cobrar");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.WriteLine("\n--- Ingreso de vehiculo ---");
                        Console.Write("Ingrese el numero de placa: ");
                        string licensePlate = Console.ReadLine().ToUpper(); 
                        
                        if (parkingItems.Any(item => item.LicensePlate == licensePlate))
                        {
                            Console.WriteLine("ERROR: Ya hay un vehículo con esa placa en el parqueadero.");
                            break; // Sale de este 'case' y vuelve al menú.
                        }

                        Console.Write("Ingrese Marca del vehiculo: ");
                        string vehicleBrand = Console.ReadLine();
                        
                        ParkingItem newItem = new ParkingItem(licensePlate, vehicleBrand);
                        parkingItems.Add(newItem);
                        
                        Console.WriteLine($"\n Registro exitoso. El vehículo {newItem.LicensePlate} ingresó a las {newItem.EntryTime:HH:mm:ss}.");
                        break;

                    case "2":
                        Console.WriteLine("\n--- Salida de vehiculo ---");
                        Console.Write("Ingrese el numero de placa: ");
                        string licensePlateToSearch = Console.ReadLine().ToUpper();
                        
                        ParkingItem foundItem = parkingItems.FirstOrDefault(item => item.LicensePlate == licensePlateToSearch);
                        
                        if (foundItem != null)
                        {
                            DateTime exitTime = DateTime.Now;
                            TimeSpan timeSpent = exitTime - foundItem.EntryTime;
                            
                            double totalHoursToCharge = Math.Ceiling(timeSpent.TotalHours);
                            
                            decimal amountToPay = (decimal)totalHoursToCharge * RatePerHour;

                            Console.WriteLine("\n--- TICKET DE PAGO ---");
                            foundItem.showInformation();
                            Console.WriteLine($"Hora de salida: {exitTime:yyyy-MM-dd HH:mm:ss}");
                            Console.WriteLine($"Tiempo total estacionado: {timeSpent.Hours} horas y {timeSpent.Minutes} minutos.");
                            Console.WriteLine($"Horas a cobrar (redondeado): {totalHoursToCharge} hora(s)");
                            Console.WriteLine($"TOTAL A PAGAR: {amountToPay:C}"); 
                            
                            parkingItems.Remove(foundItem);
                        }
                        else
                        {
                            Console.WriteLine("ERROR: Vehiculo no encontrado. Verifique la placa.");
                        }
                        break;

                    case "3":
                        Console.WriteLine("Saliendo del gestor de parking...");
                        break;
                    
                    default:
                        Console.WriteLine("⚠Opción no válida. Por favor, intente de nuevo.");
                        break;
                }
            } while (opcion != "3");
        }
    }
}