namespace BankAccount;

public class BankAccount
{
    // pola prywatne - niedostępne z zewnątrz
    private string _accountNumber;
    private decimal _balance;

    // kursy walut
    private const decimal EUR_RATE = 4.25m;
    private const decimal USD_RATE = 3.95m;

    // konstruktor
    public BankAccount(string accountNumber, decimal initialBalance = 0)
    {
        _accountNumber = accountNumber;
        _balance = initialBalance >= 0 ? initialBalance : 0;
    }

    // pobieranie numeru konta
    public string GetAccountNumber()
    {
        return _accountNumber;
    }

    // pobieranie salda
    public decimal GetBalance()
    {
        return _balance;
    }

    // wpłata
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("  Błąd: kwota wpłaty musi być większa od zera.");
            return;
        }
        _balance += amount;
        Console.WriteLine($"  Wpłacono: {amount:F2} PLN. Nowe saldo: {_balance:F2} PLN.");
    }

    // wypłata
    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("  Błąd: kwota wypłaty musi być większa od zera.");
            return;
        }
        if (amount > _balance)
        {
            Console.WriteLine($"  Błąd: niewystarczające saldo. Dostępne: {_balance:F2} PLN.");
            return;
        }
        _balance -= amount;
        Console.WriteLine($"  Wypłacono: {amount:F2} PLN. Nowe saldo: {_balance:F2} PLN.");
    }

    // przewalutowanie
    public void ConvertCurrency(string currency)
    {
        switch (currency.ToUpper())
        {
            case "EUR":
                Console.WriteLine($"  Saldo w EUR: {_balance / EUR_RATE:F2} EUR (kurs: {EUR_RATE} PLN/EUR)");
                break;
            case "USD":
                Console.WriteLine($"  Saldo w USD: {_balance / USD_RATE:F2} USD (kurs: {USD_RATE} PLN/USD)");
                break;
            case "PLN":
                Console.WriteLine($"  Saldo w PLN: {_balance:F2} PLN");
                break;
            default:
                Console.WriteLine("  Błąd: nieznana waluta. Dostępne: PLN, EUR, USD.");
                break;
        }
    }
}