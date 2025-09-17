namespace sprint_1_actividad_3.Ejercicios;
    public class CinemaItem
    {
        public string MovieTitle { get; set; }
        public string MovieGenre { get; set; }
        public int MovieDuration { get; set; }
        
        public CinemaItem(string movieTitle, string movieGenre, int movieDuration)
        {
            MovieTitle = movieTitle;
            MovieGenre = movieGenre;
            MovieDuration = movieDuration;
        }
        
        public void showInformation()
        {
            Console.WriteLine("\n Informacion de la pelicula: \n");
            Console.WriteLine($"Titulo: {MovieTitle}");
            Console.WriteLine($"Genero: {MovieGenre}");
            Console.WriteLine($"Duracion: {MovieDuration} minutos");
        }
    }


public static class CinemaManager
{
    public static void Run()
    {
        List<CinemaItem> cinema = new List<CinemaItem>();
        string opcion;
        do
        {
            Console.WriteLine("1. Registrar nueva pelicula");
            Console.WriteLine("2. Consultar informacion pelicula");
            Console.WriteLine("3. peliculas con duracion +120 min");
            Console.WriteLine("4. Salir");
            Console.WriteLine("Ingrese una opcion:");
            opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.WriteLine("Registro de pelicula");
                    Console.WriteLine("Titulo de pelicula");
                    string movieTitle = Console.ReadLine();
                    Console.WriteLine("Genero de la pelicula");
                    string movieGenre = Console.ReadLine();
                    Console.WriteLine("Duracion de la pelicula en minutos");
                    int movieDuration = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("\n ===== Pelicula registrada exitosamente. ===== \n ");
                    CinemaItem newMovie = new CinemaItem(movieTitle, movieGenre, movieDuration);
                    cinema.Add(newMovie);
                    break;
                case "2":
                    Console.WriteLine("\n Consultar detalles de pelicula");
                    Console.Write("Ingrese el nombre de la pelicula a consultar: ");
                    string searchTitle = Console.ReadLine();

                    CinemaItem? foundMovie = cinema.FirstOrDefault(movie => movie.MovieTitle == searchTitle);
                    if (foundMovie != null)
                    {
                        foundMovie.showInformation();
                    }
                    else
                    {
                        Console.WriteLine("Pelicula no encontrada.");
                    }

                    break;
                case "3":
                    Console.WriteLine("Peliculas con duracion +120 min");
                    foreach (var movie in cinema)
                    {
                        if (movie.MovieDuration > 120)
                        {
                            movie.showInformation();
                        }
                    }
                    break;

        }
            
        } while (opcion != "4");
        
    }
}


