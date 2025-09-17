namespace sprint_1_actividad_3.Ejercicios;
public class StoreItem
{
    public string ProductName { get; set; }
    public decimal ProductPrice { get; set; }
    public int Stock { get; set; }
    public StoreItem(string productName, decimal productPrice, int stock)
    {
        ProductName = productName;
        ProductPrice = productPrice;
        Stock = stock;
    }
    public void showInformation()
    {
        Console.WriteLine("Informacion del producto:");
        Console.WriteLine($"Nombre: {ProductName}");
        Console.WriteLine($"Precio: {ProductPrice:C}");
        Console.WriteLine($"Stock: {Stock}");
    }
    
}

public static class StoreManager
{
    public static void Run()
    {
        List<StoreItem> inventory = new List<StoreItem>();
        string opcion;
        do
        {
            Console.WriteLine("===== Sistema de inventario =====");
            Console.WriteLine("1. Ingresar producto");
            Console.WriteLine("2. Consultar detalles de producto");
            Console.WriteLine("3. Vender producto");
            Console.WriteLine("4. Salir");
            opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1" :
                    Console.WriteLine("Ingrese el nombre del producto:");
                    string productName = Console.ReadLine();
                    Console.WriteLine("Ingrese el precio del producto:");
                    decimal ProductPrice = decimal.Parse(Console.ReadLine());
                    Console.WriteLine("Ingrese la cantidad en stock:");
                    int Stock = int.Parse(Console.ReadLine());
                    Console.WriteLine("\n ===== Producto ingresado exitosamente. ===== \n ");
                    
                    StoreItem newItem = new StoreItem(productName, ProductPrice, Stock);
                    
                    inventory.Add(newItem);
                    
                    break;
                case "2":
                    Console.WriteLine("\n>> Consultar detalles de producto");
                    Console.Write("Ingrese el nombre del producto a consultar: ");
                    string searchName = Console.ReadLine();
                    
                    StoreItem? foundItem = inventory.FirstOrDefault(item => item.ProductName == searchName);
                    if (foundItem != null)
                    {
                        foundItem.showInformation();
                    }
                    else
                    {
                        Console.WriteLine("Producto no encontrado.");
                    }
                    break;
                case "3":
                    Console.WriteLine("Ingrese nombre del producto a vender");
                    string productNameToSell = Console.ReadLine();

                    bool productFound = false;

                    foreach (var product in inventory)
                    {
                        if (product.ProductName == productNameToSell)
                            
                            productFound = true;
                        
                            Console.WriteLine("Producto encontrado. Ingrese cantidad a vender:");
                            int amountToSell = Convert.ToInt32(Console.ReadLine());
                            
                            if (amountToSell <= product.Stock)
                            {
                                product.Stock -= amountToSell;
                                Console.WriteLine($"Venta exitosa. Stock actualizado: {product.Stock}");
                            }
                            else
                            {
                                Console.WriteLine("Cantidad a vender excede el stock disponible.");
                            }
                            break;
                    }

                    break;
            }
        } while (opcion != "4");
        

    }
}

