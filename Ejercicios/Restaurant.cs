namespace sprint_1_actividad_3.Ejercicios;

public class RestaurantItem
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Type { get; set; }

    public RestaurantItem(string name, decimal price, string type)
    {
        Name = name;
        Price = price;
        Type = type;
    }
    
    public void showInformation()
    {
        Console.WriteLine("Informacion del pedido:");
        Console.WriteLine($"Nombre: {Name}");
        Console.WriteLine($"Precio: {Price:C}");
        Console.WriteLine($"Tipo: {Type}");
    }
}

public static class RestaurantManager      
{
    public static void Run()
    {
        List<RestaurantItem> accounts = new List<RestaurantItem>();
        
        string opcion;
        do
        {
            Console.WriteLine("Bienvenido al menú de restaurantes");
            Console.WriteLine("1. Resgistrar nuevo pedido");
            Console.WriteLine("2. Total del pedido");
            Console.WriteLine("3. Mostrar informacion de los platos de un pedido");
            Console.WriteLine("4. Salir");
            opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.WriteLine("Numero de mesa:");
                    string orderName = Console.ReadLine();
                    Console.WriteLine("Nombre del plato:");
                    int nameOrder = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Precio del plato:");
                    string orderType = Console.ReadLine();
                    
                    Console.WriteLine("\n===== Pedido registrado con exito =====\n");
                    RestaurantItem newItem = new RestaurantItem(orderName, nameOrder, orderType);
                    accounts.Add(newItem);
                    break;
                case "2":
                    Console.WriteLine("Consultar total de pedidos");
                    decimal total = 0;
                    foreach (var item in accounts)
                        total += item.Price;
                    Console.WriteLine($"Total: {total:C}");
                    break;
                case "3":
                    Console.WriteLine("Consultar informacion de los platos del pedido");
                    foreach (var item in accounts)
                        item.showInformation();
                    break;
                case "4":
                    Console.WriteLine("Saliendo del gestor de restaurantes...");
                    break;
            }
        } while (opcion != "4");
        
        
    }
}

