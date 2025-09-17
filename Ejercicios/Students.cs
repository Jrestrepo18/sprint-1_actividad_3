namespace sprint_1_actividad_3.Ejercicios;

public class Students
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Degree { get; set; }

    public Students(string name, int age, string degree)
    {
        Name = name;
        Age = age;
        Degree = degree;
    }

    public void showInformation()
    {
        Console.WriteLine("Informacion del estudiante:");
        Console.WriteLine($"Nombre: {Name}");
        Console.WriteLine($"Edad: {Age}");
        Console.WriteLine($"Grado: {Degree}");
    }
}
public static class CollegeManager
{
    public static void Run()
    {
        Console.WriteLine("\n=== Gestión de Estudiantes ===");
        Console.Write("Ingresa el nombre del estudiante: ");
        string name = Console.ReadLine() ?? "";
        Console.Write("Ingresa la edad del estudiante: ");
        int age = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Ingresa el grado del estudiante: ");
        string degree = Console.ReadLine() ?? "";
        
        Console.WriteLine("\n ==== Estudiante registrado con exito =====\n ");
        Students student1 = new Students(name, age, degree);
        student1.showInformation();
    }
}


