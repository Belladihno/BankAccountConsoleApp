BankAccount account = new BankAccount("0123456789", "Belladihno Uchiha", 50000m, 1234);

int attempts = 0;
bool loggedIn = false;

while (attempts < 3)
{
    Console.Write("Enter your PIN: ");
    if (int.TryParse(Console.ReadLine(), out int pin) && account.VerifyPin(pin))
    {
        loggedIn = true;
        break;
    }
    attempts++;
    Console.WriteLine($"Wrong PIN. {3 - attempts} attempt(s) left.");
}

if (!loggedIn)
{
    Console.WriteLine("Account Locked.");
    return;
}

bool running = true;
while (running)
{
    Console.WriteLine("\n1. Deposit 2. Withdraw 3. History 4. Summary 0. Exit");
    Console.Write("Choose: ");
    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":
            Console.Write("Enter Amount to Deposit: NGN ");
            if (decimal.TryParse(Console.ReadLine(), out decimal depositedAmount))
            {
                try
                {
                    account.Deposit(depositedAmount);
                    Console.WriteLine("Done.");
                }
                catch (Exception ex)
                {

                    Console.WriteLine(ex.Message);
                }
            }
            break;

        case "2":
            Console.Write("Enter Amount to Withdraw: NGN ");
            if (decimal.TryParse(Console.ReadLine(), out decimal withdrwalAmount))
            {
                try
                {
                    account.Withdrawal(withdrwalAmount);
                    Console.WriteLine("Done.");
                }
                catch (Exception ex)
                {

                    Console.WriteLine(ex.Message);
                }
            }
            break;

        case "3":
            var history = account.GetHistory();
            if (!history.Any())
            {
                Console.WriteLine("N0 transactins yet.");
                break;
            }
            foreach (var tx in history.OrderByDescending(t => t.Date))
            {
                Console.WriteLine($"{tx.Date:dd/MM/yy HH:mm} {tx.Type,-8} NGN {tx.Amount:N2} Bal: NGN {tx.BalanceAfter:N2}");
            }
            break;

        case "4":
            Console.WriteLine($"Account: {account.AccountNumer} | {account.AccountName} | NGN {account.Balance:N2}");
            break;
        case "0":
            running = false;
            Console.WriteLine("Goodbye!");
            break;
    }
}