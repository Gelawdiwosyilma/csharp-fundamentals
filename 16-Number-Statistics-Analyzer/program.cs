
Console.WriteLine("===== NUMBER STATISTICS ANALYZER =====");

int numbersStored;

Console.WriteLine("How many numbers do you want to enter?");
numbersStored = Convert.ToInt32(Console.ReadLine());

while (numbersStored <= 0)
{
    Console.WriteLine("Enter a positive number:");
    numbersStored = Convert.ToInt32(Console.ReadLine());
}

int[] number = new int[numbersStored];

for (int i = 0; i < number.Length; i++)
{
    Console.WriteLine($"Enter number {i + 1}:");
    number[i] = Convert.ToInt32(Console.ReadLine());
}

int sum = 0;
int evenCount = 0;
int oddCount = 0;

for (int i = 0; i < number.Length; i++)
{
    sum += number[i];

    if (number[i] % 2 == 0)
    {
        evenCount++;
    }
    else
    {
        oddCount++;
    }
}

double average = (double)sum / number.Length;

int largest = number[0];
int smallest = number[0];

for (int i = 0; i < number.Length; i++)
{
    if (number[i] > largest)
    {
        largest = number[i];
    }

    if (number[i] < smallest)
    {
        smallest = number[i];
    }
}

Console.WriteLine("\n===== RESULTS =====");
Console.WriteLine($"Sum: {sum}");
Console.WriteLine($"Average: {average}");
Console.WriteLine($"Largest: {largest}");
Console.WriteLine($"Smallest: {smallest}");
Console.WriteLine($"Even numbers: {evenCount}");
Console.WriteLine($"Odd numbers: {oddCount}");
