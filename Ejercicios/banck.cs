namespace sprint_1_actividad_3.Ejercicios;

public class BankAccount
{
    public int AccountNumber { get; set; }
    public string AccountHolder { get; set; }
    public decimal Balance { get; private set; }

    public BankAccount(int accountNumber, string accountHolder, decimal initialBalance)
    {
        AccountNumber = accountNumber;
        AccountHolder = accountHolder;
        Balance = initialBalance;
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            Balance += amount;
        }
        else
        {
            Console.WriteLine("El monto a depositar debe ser positivo.");
        }
    }

    public void ShowAccountInfo()
    {
        Console.WriteLine($" > Cuenta #: {AccountNumber}, Titular: {AccountHolder}, Saldo: {Balance:C}");
    }
}
public static class BankManager
{
    public static void Run()
    {
        List<BankAccount> accounts = new List<BankAccount>();
        string opcion;

        do
        {
            Console.WriteLine("\n--- Gestión de Banco ---");
            Console.WriteLine("1. Abrir nueva cuenta");
            Console.WriteLine("2. Consultar saldo");
            Console.WriteLine("3. Depositar dinero");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = Console.ReadLine() ?? "";

            switch (opcion)
            {
                case "1":
                    Console.WriteLine("\n>> Abrir cuenta");
                    Console.Write("Número de cuenta: ");
                    int accountNumber = Convert.ToInt32(Console.ReadLine());
                    
                    Console.Write("Nombre del titular: ");
                    string accountHolder = Console.ReadLine() ?? "Sin nombre";
                    
                    Console.Write("Saldo inicial: ");
                    decimal initialBalance = Convert.ToDecimal(Console.ReadLine());
                    
                    BankAccount newAccount = new BankAccount(accountNumber, accountHolder, initialBalance);
                    
                    accounts.Add(newAccount);
                    
                    Console.WriteLine("¡Cuenta abierta con éxito!");
                    newAccount.ShowAccountInfo();
                    break;

                case "2":
                    Console.WriteLine("\n>> Consultar saldo");
                    Console.Write("Ingrese el número de la cuenta a consultar: ");
                    int searchNumber = Convert.ToInt32(Console.ReadLine());
                    
                    BankAccount? foundAccount = accounts.FirstOrDefault(acc => acc.AccountNumber == searchNumber);

                    if (foundAccount != null)
                    {
                        foundAccount.ShowAccountInfo();
                    }
                    else
                    {
                        Console.WriteLine("Error: Cuenta no encontrada.");
                    }
                    break;

                case "3":
                    Console.WriteLine("\n>> Depositar dinero");
                    Console.Write("Ingrese el número de la cuenta para el depósito: ");
                    int targetNumber = Convert.ToInt32(Console.ReadLine());
                    
                    BankAccount? targetAccount = accounts.FirstOrDefault(acc => acc.AccountNumber == targetNumber);

                    if (targetAccount != null)
                    {
                        Console.Write("Ingrese la cantidad a depositar: ");
                        decimal amountToDeposit = Convert.ToDecimal(Console.ReadLine());
                        targetAccount.Deposit(amountToDeposit);
                        Console.WriteLine("Depósito realizado. Nuevo estado de la cuenta:");
                        targetAccount.ShowAccountInfo();
                    }
                    else
                    {
                        Console.WriteLine("Error: Cuenta no encontrada.");
                    }
                    break;

                case "4":
                    Console.WriteLine("Saliendo del gestor de banco...");
                    break;
                
                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        } while (opcion != "4");
    }
}
