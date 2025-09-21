using System;

class BankaAccount
{
    private decimal balance;
    public decimal Balance => balance;
    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            balance += amount;
        }
        else 
        {
            Console.WriteLine("Insättningsbelopp måste vara positivt.");
        }
    }


    public void Withdraw(decimal amount)
    {
        if (amount > 0 && amount <= balance)
        {   
        balance -= amount;
        }
        else
        {
        Console.WriteLine("Otillräckligt saldo eller ogiltigt belopp.");
        }
    }
}  

class Person
{
    public string Name { get; }
    public string PersonalNumber { get;}

    public Person(string name, string personalNumber)
    {
        Name = name;
        PersonalNumber = personalNumber;
    }
}