class BankAccount
{
    public string Owner;
    public string AccountNumber;
    public decimal Balance;
    public string AccountType;

    public BankAccount(string Owner, string AccountNumber, decimal Balance, string AccountType)
    {
        this.Owner = Owner;
        this.AccountNumber = AccountNumber;
        this.Balance = Balance;
        this.AccountType = AccountType;
    }
    public void Deposit(decimal amount)
    {
        Balance += amount;
        Console.WriteLine($"{Owner} пополнил свой счет на {amount}.Теперь его баланс составляет {Balance}");
    }
    public void Withdraw(decimal amount)
    {
        if (Balance >= amount)
        {
            Balance -= amount;
            Console.WriteLine($"{Owner} взял со своего счета {amount}.Теперь его баланс составляет {Balance}");
        }
    }
    public void TransferTo(BankAccount target, decimal amount)
    {
        if (Balance >= amount)
        {
            Balance -= amount;
            target.Balance += amount;
            Console.WriteLine($"Перевод {amount} от {Owner} к {target.Owner}. Баланс {Owner} - {target.Balance}");
        }
    }
    public void PrintStatement()
    {
        Console.WriteLine($"Владелец: {Owner}, Счёт: {AccountNumber}, Тип: {AccountType}, Баланс: {Balance}");
    }
}