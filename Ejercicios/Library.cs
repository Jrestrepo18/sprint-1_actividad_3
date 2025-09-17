namespace sprint_1_actividad_3.Ejercicios;

public class LibraryItem
{
    public string Name { get; set; }
    public string Author { get; set; }
    public int Pages { get; set; }
    
    public LibraryItem(string name, string author, int pages)
        {
           Name = name;
           Author = author;
           Pages = pages;
        }
    public void showInformation()
    {
        Console.WriteLine("\n Informacion del libro: \n");
        Console.WriteLine($"Nombre: {Name}");
        Console.WriteLine($"Autor: {Author}");
        Console.WriteLine($"Paginas: {Pages}");
    }
}

public static class LibraryManager
{
    public static void Run()
    {
        List<LibraryItem> library = new List<LibraryItem>();
        
        string opcion;
        do
        {
            Console.WriteLine("\n ===== gestion de biblioteca ===== \n");
            Console.WriteLine("1. Registrar un nuevo libro");
            Console.WriteLine("2. Consultar detalles de libro");
            Console.WriteLine("3. Libro con mas de 30 paginas");
            Console.WriteLine("4. Salir");
            opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.WriteLine("Ingrese el nombre del libro:");
                    string bookName = Console.ReadLine();
                    Console.WriteLine("Ingrese el autor del libro:");
                    string bookAuthor = Console.ReadLine();
                    Console.WriteLine("Ingrese el numero de paginas del libro:");
                    int bookPages = Convert.ToInt32(Console.ReadLine());
                    
                    Console.WriteLine("\n===== Libro registrado con exito =====\n");
                    
                    LibraryItem newBook = new LibraryItem(bookName, bookAuthor, bookPages);
                    library.Add(newBook);
                    break;
                case "2":
                    Console.WriteLine("Consultar detalles de libro");
                    Console.WriteLine("Ingrese el nombre del libro");
                    string bookNameToSearch = Console.ReadLine();
                    LibraryItem? foundBook = library.FirstOrDefault(book => book.Name == bookNameToSearch);
                    if (foundBook != null)
                    {
                        foundBook.showInformation();
                    }
                    else
                    {
                        Console.WriteLine("Libro no encontrado.");
                    }
                    break;
                case "3":
                    Console.WriteLine("Libro con mas de 30 paginas");
                    foreach (var book in library)
                    {
                        if (book.Pages > 30)
                        {
                            book.showInformation();
                        }
                    }
                    break;
                case "4":
                    Console.WriteLine("Saliendo del gestor de biblioteca...");
                    break;
            }
        } while (opcion != "4");
        Console.WriteLine("Gracias por usar nuestro sistema");
    }

                                                        
}

