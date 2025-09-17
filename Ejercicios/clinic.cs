namespace sprint_1_actividad_3.Ejercicios;
    public class Clinic
    {
        public string Name { get; set; }
        public string Specialty { get; set; }
        public string Date { get; set; }
        
        public Clinic(string name, string specialty, string date)
        {
            Name = name;
            Specialty = specialty;
            Date = date;
        }
        
        public void showInformation()
        {
            Console.WriteLine("Informacion del paciente:");
            Console.WriteLine($"Nombre: {Name}");
            Console.WriteLine($"Especialidad: {Specialty}");
            Console.WriteLine($"Fecha: {Date}");
        }
      

    }

public static class ClinicManager
{
    public static void Run()
    {
        List<Clinic> patients = new List<Clinic>();
        string opcion;
        do
        {
            Console.WriteLine("Sistema de registro de pacientes");
            Console.WriteLine("1. Registrar paciente");
            Console.WriteLine("2. Consultar datos de una cita");
            Console.WriteLine("3. Dias faltantes para la cita");
            Console.WriteLine("4. Salir");
            Console.WriteLine("Ingrese una opcion:");
            opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.WriteLine("Registro de paciente");
                    Console.WriteLine("Nombre del paciente");
                    string patientName = Console.ReadLine();
                    Console.WriteLine("Especialidad");
                    string patientSpecialty = Console.ReadLine();
                    Console.WriteLine("Fecha de la cita");
                    string patientDate = Console.ReadLine();
                    
                    Console.WriteLine("\n ===== Paciente registrado exitosamente. ===== \n ");
                    
                    patients.Add(new Clinic(patientName, patientSpecialty, patientDate));
                    
                    break;
                case "2":
                    Console.WriteLine("Datos de la cita");
                    Console.WriteLine("Ingrese el nombre del paciente");
                    string patientNameToSearch = Console.ReadLine();
                    Clinic? foundPatient = patients.FirstOrDefault(patient => patient.Name == patientNameToSearch);
                    if (foundPatient != null)
                    {
                        foundPatient.showInformation();
                    }
                    else
                    {
                        Console.WriteLine("Paciente no encontrado.");
                    }
                    break;
                case "3":
                    Console.WriteLine("Dias faltantes para la cita");
                    foreach (var patient in patients)
                    {
                        if (patient.Date == "2022-03-20")
                        {
                            Console.WriteLine("Paciente con cita en 2022-03-20");
                        }
                    }  
                    break;
                case "4":
                    Console.WriteLine("Saliendo del gestor de clinicas...");
                    break;
            }

            
        } while (opcion != "4");
        
    }
}

