static double CalculateAverage(int[] marks)
{
    int sum = 0;

    for (int i = 0; i < marks.Length; i++)
    {
        sum += marks[i];
    }

    return (double)sum / marks.Length;
}

static bool IsPassing(double average)
{
    return average >= 50;
}

static void DisplayResults(int[] marks)
{
    double average = CalculateAverage(marks);

    Console.WriteLine($"Average: {average}");

    if (IsPassing(average))
        Console.WriteLine("Result: Pass");
    else
        Console.WriteLine("Result: Fail");
}

int[] marks = { 65, 72, 48, 80, 55 };
DisplayResults(marks);
