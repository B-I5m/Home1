BankAccount acc1 = new BankAccount("Али", "111", 15000, "Сберегательный");
BankAccount acc2 = new BankAccount("Мунира", "222", 5000, "Текущий");
BankAccount acc3 = new BankAccount("Akuma", "333", 1000, "Текущий");
acc1.Deposit(2000);
acc1.TransferTo(acc2, 7000);
acc2.Deposit(2000);
acc3.Deposit(0);
acc3.Withdraw(1000);
