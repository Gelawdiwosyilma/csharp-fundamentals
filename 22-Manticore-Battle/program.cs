
int manticoreHealth = 10;
int cityHealth = 15;
int round = 1;
int damage1 = 10;
int damage2 = 3;
int damage3 = 1;

Console.WriteLine("PLAYER 1: Enter the Manticore's distance from the city (0-100):");
int manticoreDistance = Convert.ToInt32(Console.ReadLine());

while (manticoreDistance < 0 || manticoreDistance > 100)
{
    Console.WriteLine("Invalid distance. Enter a value between 0 and 100:");
    manticoreDistance = Convert.ToInt32(Console.ReadLine());
}

Console.Clear();

while (manticoreHealth > 0 && cityHealth > 0)
{
    Console.WriteLine($"ROUND: {round}");
    Console.WriteLine($"City Health: {cityHealth}");
    Console.WriteLine($"Manticore Health: {manticoreHealth}");

    int damage;

    if (round % 3 == 0 && round % 5 == 0)
    {
        damage = damage1;
    }
    else if (round % 3 == 0 || round % 5 == 0)
    {
        damage = damage2;
    }
    else
    {
        damage = damage3;
    }

    Console.WriteLine($"Expected Cannon Damage: {damage}");
    Console.WriteLine("PLAYER 2: Guess the Manticore's distance:");

    int playerGuess = Convert.ToInt32(Console.ReadLine());

    while (playerGuess < 0 || playerGuess > 100)
    {
        Console.WriteLine("Invalid guess. Enter a value between 0 and 100:");
        playerGuess = Convert.ToInt32(Console.ReadLine());
    }

    if (playerGuess < manticoreDistance)
    {
        Console.WriteLine("Too low!");
        cityHealth = cityHealth - 1;
    }
    else if (playerGuess > manticoreDistance)
    {
        Console.WriteLine("Too high!");
        cityHealth = cityHealth - 1;
    }
    else
    {
        Console.WriteLine("Direct hit!");
        manticoreHealth -= damage;

        if (manticoreHealth > 0)
        {
            cityHealth = cityHealth - 1;
        }
    }

    round++;
}

if (manticoreHealth <= 0)
{
    Console.WriteLine("The Manticore has been defeated! Player 1 wins!");
}

if (cityHealth <= 0)
{
    Console.WriteLine("The city has fallen! Player 2 wins!");
}

Console.WriteLine("Thank you for playing!");
