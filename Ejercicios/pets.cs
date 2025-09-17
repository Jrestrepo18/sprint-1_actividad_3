namespace sprint_1_actividad_3.Ejercicios;
public class pets
{
    public string Name { get; set; }
    public string Type { get; set; }
    public int Age { get; set; }
    
    public pets(string name, string type, int age)
    {
        Name = name;
        Type = type;
        Age = age;
    }
    
    public void showInformation()
    {
        Console.WriteLine("\n Informacion de la mascota: \n");
        Console.WriteLine($"Nombre: {Name}");
        Console.WriteLine($"Especie: {Type}");
        Console.WriteLine($"Edad: {Age}");
    }
    
}
public static class PetManager
{
    public static void Run()
    {
        List<pets> pets = new List<pets>();
        string opcion;
        do
        {
            Console.WriteLine("Sistema registro de mascotas");
            Console.WriteLine("1. Registrar mascota");
            Console.WriteLine("2. Consultar datos de mascota");
            Console.WriteLine("3. Consultar si es cachorro MENOS DE 2 AÑOS");
            Console.WriteLine("4. Salir");
            Console.WriteLine("Ingrese una opcion:");
            opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.WriteLine("Registro de mascota");
                    Console.WriteLine("Nombre de mascota");
                    string petName = Console.ReadLine();
                    Console.WriteLine("Especie");
                    string petType = Console.ReadLine();
                    Console.WriteLine("Edad de la mascota");
                    int petAge = Convert.ToInt32(Console.ReadLine());
                    
                    Console.WriteLine("\n ===== Mascota registrada exitosamente. ===== \n ");
                    
                    pets.Add(new pets(petName, petType, petAge));
                    
                    break;
                case "2":
                    Console.WriteLine("\n ==== Datos de macosta ===== \n");
                    Console.WriteLine("Ingrese el nombre de la mascota a consultar");
                    string petNameToSearch = Console.ReadLine();
                    pets? foundPet = pets.FirstOrDefault(pet => pet.Name == petNameToSearch);
                    if (foundPet != null)
                    {
                        foundPet.showInformation();
                    }
                    else
                    {
                        Console.WriteLine("Mascota no encontrada.");
                    }
                    
                    break;
                case "3":
                    Console.WriteLine("Mascota es cachorro MENOS DE 2 AÑOS");
                    foreach (var pet in pets)
                        if (pet.Age < 2)
                            pet.showInformation();
                    break;
            }
            
            
        } while (opcion != "4" );
       
    }
}
