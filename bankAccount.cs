public class Transactions
{
    public string Type { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public decimal BalanceAfter { get; set; }
}

public class BankAccount
{
    public string AccountNumer { get; private set; }
    public string AccountName { get; private set; }
    public decimal Balance { get; private set; }
    private int _pin;
    private List<Transactions> _history = new List<Transactions>();

    public BankAccount(string accNum, string accName, decimal initial, int pin)
    {
        AccountNumer = accNum;
        AccountName = accName;
        Balance = initial;
        _pin = pin;
    }

    public bool VerifyPin(int pin) => _pin == pin;

    public void Deposit(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be postive");
        Balance += amount;
        _history.Add(new Transactions { Type = "Credit", Amount = amount, BalanceAfter = Balance, Date = DateTime.Now });
    }

    public void Withdrawal(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be positive");
        if (amount > Balance) throw new InvalidOperationException("Insufficient Funds");
        Balance -= amount;
        _history.Add(new Transactions { Type = "Debit", Amount = amount, BalanceAfter = Balance, Date = DateTime.Now });
    }

    public List<Transactions> GetHistory() => _history;
}