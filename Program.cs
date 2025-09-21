using System;

class BankAccount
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

class Customer
{
    private readonly string pinCode = "1234";

    public Person Person { get; }
    public BankAccount Account { get; }

    public Customer(Person person)
    {
        Person = person;
        Account = new BankAccount();
    }

    public bool Authenticate(string pin)
    {
        return pin == pinCode;
    }
}

class Program
{
    static void Main()
    {
        Person person = new Person("Anna Andersson", "850101-1234");
        Customer customer = new Customer(person);

        Console.Write("Ange PIN-kod: ");
        string enteredPin = Console.ReadLine();

        if (customer.Authenticate(enteredPin))
        {
            Console.WriteLine($"Välkommen, {customer.Person.Name}!");

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n--- Meny ---");
                Console.WriteLine("1. Sätt in pengar");
                Console.WriteLine("2. Ta ut pengar");
                Console.WriteLine("3. Visa saldo");
                Console.WriteLine("4. Avsluta");
                Console.Write("Välj ett alternativ: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Ange belopp att sätta in: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal depositAmount))
                        {
                            customer.Account.Deposit(depositAmount);
                            Console.WriteLine($"Nytt saldo: {customer.Account.Balance} kr");
                        }
                        else
                        {
                            Console.WriteLine("Ogiltigt belopp.");
                        }
                        break;

                    case "2":
                        Console.Write("Ange belopp att ta ut: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal withdrawAmount))
                        {
                            customer.Account.Withdraw(withdrawAmount);
                            Console.WriteLine($"Nytt saldo: {customer.Account.Balance} kr");
                        }
                        else
                        {
                            Console.WriteLine("Ogiltigt belopp.");
                        }
                        break;

                    case "3":
                        Console.WriteLine($"Ditt saldo är: {customer.Account.Balance} kr");
                        break;    

                    case "4":
                        running = false;
                        Console.WriteLine("Tack för att du använde bankomaten!");
                        break;

                    default:
                        Console.WriteLine("Ogiltigt val. Försök igen.");
                        break;

                }
            }
        }
        else
        {
            Console.WriteLine("Felaktig PIN-kod. Åtkomst nekad.");
        }
    }
}