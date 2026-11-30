int health = 100;
int damage = 15;
int restoreHealth = 10;
int userinput;

while (health > 0)
{
    Console.WriteLine("\n----- HEALTH MENU -----");
    Console.WriteLine("1. Take damage");
    Console.WriteLine("2. Heal");
    Console.WriteLine("3. Quit");

    userinput = Convert.ToInt32(Console.ReadLine());

    if (userinput == 1)
    {
        health -= damage;

        if (health < 0)
            health = 0;
    }
    else if (userinput == 2)
    {
        health += restoreHealth;

        if (health > 100)
            health = 100;
    }
    else if (userinput == 3)
    {
        Console.WriteLine("You quit the game.");
        break;
    }
    else
    {
        Console.WriteLine("Invalid option.");
    }

    Console.WriteLine($"Current health: {health}");
}

if (health <= 0)
{
    Console.WriteLine("Health is gone bro, you died!");
}
