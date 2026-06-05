namespace BankAccount;

class Program
{
    static void Main()
    {
        BankAccount account = new BankAccount("PL12345678901234567890", 1000);

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== KONTO BANKOWE =====");
            Console.WriteLine($"  Numer konta: {account.GetAccountNumber()}");
            Console.WriteLine($"  Saldo:       {account.GetBalance():F2} PLN");
            Console.WriteLine("=========================");
            Console.WriteLine("  1. Wpłata");
            Console.WriteLine("  2. Wypłata");
            Console.WriteLine("  3. Przewalutowanie");
            Console.WriteLine("  0. Wyjście");
            Console.Write("Wybierz opcję: ");

            switch (Console.ReadLine())
            {
                case "1":
                    Console.Write("  Podaj kwotę wpłaty: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal deposit))
                        account.Deposit(deposit);
                    else
                        Console.WriteLine("  Błąd: nieprawidłowa kwota.");
                    break;

                case "2":
                    Console.Write("  Podaj kwotę wypłaty: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal withdraw))
                        account.Withdraw(withdraw);
                    else
                        Console.WriteLine("  Błąd: nieprawidłowa kwota.");
                    break;

                case "3":
                    Console.Write("  Podaj walutę (PLN/EUR/USD): ");
                    account.ConvertCurrency(Console.ReadLine());
                    break;

                case "0":
                    running = false;
                    break;

                default:
                    Console.WriteLine("  Nieznana opcja.");
                    break;
            }
        }

        Console.WriteLine("Do widzenia!");
    }
}