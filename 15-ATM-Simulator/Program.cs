
Console.WriteLine("===== WELCOME TO THE ATM =====");

int currentBalance = 1000;
int deposit;
int withdraw;

while (true)
{
    Console.WriteLine("\n===== ATM MENU =====");
    Console.WriteLine("1. Check balance");
    Console.WriteLine("2. Deposit money");
    Console.WriteLine("3. Withdraw money");
    Console.WriteLine("4. Exit");
    Console.Write("Choose an option: ");

    int userInput = Convert.ToInt32(Console.ReadLine());

    if (userInput == 1)
    {
        Console.WriteLine($"Your current balance is: {currentBalance}");
    }
    else if (userInput == 2)
    {
        Console.Write("Enter the amount to deposit: ");
        deposit = Convert.ToInt32(Console.ReadLine());

        while (deposit <= 0)
        {
            Console.Write("Invalid amount. Enter a positive amount: ");
            deposit = Convert.ToInt32(Console.ReadLine());
        }

        currentBalance += deposit;
        Console.WriteLine($"Deposit successful. New balance: {currentBalance}");
    }
    else if (userInput == 3)
    {
        Console.Write("Enter the amount to withdraw: ");
        withdraw = Convert.ToInt32(Console.ReadLine());

        while (withdraw > currentBalance || withdraw <= 0)
        {
            Console.Write("Enter a valid withdrawal amount: ");
            withdraw = Convert.ToInt32(Console.ReadLine());
        }

        currentBalance -= withdraw;
        Console.WriteLine($"Remaining balance is {currentBalance}");
    }
    else if (userInput == 4)
    {
        Console.WriteLine("Thank u for using our ATM. Goodbye!");
        break;
    }
    else
    {
        Console.WriteLine("Invalid option. Please choose between 1 and 4.");
    }
}
