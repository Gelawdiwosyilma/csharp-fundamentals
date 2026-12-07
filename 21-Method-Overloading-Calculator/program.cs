static int Calculate(int a, int b)
{
    return a + b;
}

static double Calculate(double a, double b, string operation)
{
    if (operation == "add")
        return a + b;
    else if (operation == "subtract")
        return a - b;
    else if (operation == "multiply")
        return a * b;
    else if (operation == "divide")
    {
        if (b == 0)
        {
            Console.WriteLine("Cannot divide by zero");
            return 0;
        }

        return a / b;
    }

    Console.WriteLine("Invalid operation");
    return 0;
}

static void DisplayResult(double result)
{
    Console.WriteLine($"Result: {result}");
}

DisplayResult(Calculate(10, 20));
DisplayResult(Calculate(10, 20, "multiply"));
DisplayResult(Calculate(50, 10, "divide"));
