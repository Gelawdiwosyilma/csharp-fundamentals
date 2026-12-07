
static int GetDistance()
{
    Console.WriteLine("PLAYER 1: Enter the Manticore's distance (0-100):");
    int distance = Convert.ToInt32(Console.ReadLine());

    while (distance < 0 || distance > 100)
    {
        Console.WriteLine("Invalid distance. Enter a value between 0 and 100:");
        distance = Convert.ToInt32(Console.ReadLine());
    }

    return distance;
}

static int CalculateDamage(int round)
{
    if (round % 3 == 0 && round % 5 == 0)
        return 10;
    else if (round % 3 == 0 || round % 5 == 0)
        return 3;
    else
        return 1;
}

static int GetPlayerGuess()
{
    Console.WriteLine("PLAYER 2: Guess the Manticore's distance:");
    int guess = Convert.ToInt32(Console.ReadLine());

    while (guess < 0 || guess > 100)
    {
        Console.WriteLine("Invalid guess. Enter a value between 0 and 100:");
        guess = Convert.ToInt32(Console.ReadLine());
    }

    return guess;
}

static void DisplayStatus(int round, int cityHealth, int manticoreHealth, int damage)
{
    Console.WriteLine($"ROUND: {round}");
    Console.WriteLine($"City Health: {cityHealth}");
    Console.WriteLine($"Manticore Health: {manticoreHealth}");
    Console.WriteLine($"Expected Cannon Damage: {damage}");
}

static void DisplayWinner(int manticoreHealth, int cityHealth)
{
    if (manticoreHealth <= 0)
        Console.WriteLine("The Manticore has been defeated! Player 2 wins!");

    if (cityHealth <= 0)
        Console.WriteLine("The city has fallen! Player 1 wins!");

    Console.WriteLine("Thank you for playing!");
}

int manticoreHealth = 10;
int cityHealth = 15;
int round = 1;

int manticoreDistance = GetDistance();

Console.Clear();

while (manticoreHealth > 0 && cityHealth > 0)
{
    int damage = CalculateDamage(round);

    DisplayStatus(round, cityHealth, manticoreHealth, damage);

    int playerGuess = GetPlayerGuess();

    if (playerGuess < manticoreDistance)
    {
        Console.WriteLine("Too low!");
    }
    else if (playerGuess > manticoreDistance)
    {
        Console.WriteLine("Too high!");
    }
    else
    {
        Console.WriteLine("Direct hit!");
        manticoreHealth -= damage;
    }

    if (manticoreHealth > 0)
    {
        cityHealth--;
    }

    round++;
}

DisplayWinner(manticoreHealth, cityHealth);
