
Console.WriteLine("===== EXAM RESULTS ANALYZER =====");

Console.WriteLine("How many students take the exam?");
int students = Convert.ToInt32(Console.ReadLine());

while (students <= 0)
{
    Console.WriteLine("Invalid number. Enter a number greater than zero:");
    students = Convert.ToInt32(Console.ReadLine());
}

int[] marks = new int[students];

for (int i = 0; i < marks.Length; i++)
{
    Console.WriteLine($"Enter the mark for student {i + 1}:");
    marks[i] = Convert.ToInt32(Console.ReadLine());

    while (marks[i] < 0 || marks[i] > 100)
    {
        Console.WriteLine("Invalid mark. Enter a mark between 0 and 100:");
        marks[i] = Convert.ToInt32(Console.ReadLine());
    }
}

int totalMark = 0;

for (int i = 0; i < marks.Length; i++)
{
    totalMark += marks[i];
}

double average = (double)totalMark / marks.Length;

int highestMark = marks[0];
int lowestMark = marks[0];

for (int i = 0; i < marks.Length; i++)
{
    if (marks[i] > highestMark)
        highestMark = marks[i];

    if (marks[i] < lowestMark)
        lowestMark = marks[i];
}

int countPassed = 0;
int countFailed = 0;
int count90 = 0;

for (int i = 0; i < marks.Length; i++)
{
    if (marks[i] >= 50)
        countPassed++;
    else
        countFailed++;

    if (marks[i] >= 90)
        count90++;
}

double passPercentage = (double)countPassed / students * 100;

Console.WriteLine("\n===== RESULTS =====");
Console.WriteLine($"Total marks: {totalMark}");
Console.WriteLine($"Average mark: {average}");
Console.WriteLine($"Highest mark: {highestMark}");
Console.WriteLine($"Lowest mark: {lowestMark}");
Console.WriteLine($"Students passed: {countPassed}");
Console.WriteLine($"Students failed: {countFailed}");
Console.WriteLine($"Students scoring 90 or above: {count90}");
Console.WriteLine($"Pass percentage: {passPercentage}%");
