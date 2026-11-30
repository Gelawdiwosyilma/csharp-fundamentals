
Console.WriteLine("How many students are there?");
int students = Convert.ToInt32(Console.ReadLine());

while (students <= 0)
{
    Console.WriteLine("Enter a valid number of students:");
    students = Convert.ToInt32(Console.ReadLine());
}

int[] studentScores = new int[students];

for (int i = 0; i < studentScores.Length; i++)
{
    Console.WriteLine($"Enter the score for student {i + 1}:");
    studentScores[i] = Convert.ToInt32(Console.ReadLine());
}

int totalScore = 0;

for (int i = 0; i < studentScores.Length; i++)
{
    totalScore += studentScores[i];
}

double average = (double)totalScore / students;

int highestScore = studentScores[0];
int lowestScore = studentScores[0];

for (int i = 1; i < studentScores.Length; i++)
{
    if (studentScores[i] > highestScore)
        highestScore = studentScores[i];

    if (studentScores[i] < lowestScore)
        lowestScore = studentScores[i];
}

int passedCount = 0;
int failedCount = 0;

for (int i = 0; i < studentScores.Length; i++)
{
    if (studentScores[i] >= 50)
    {
        passedCount++;
        Console.WriteLine($"Student {i + 1}: Passed");
    }
    else
    {
        failedCount++;
        Console.WriteLine($"Student {i + 1}: Failed");
    }
}

Console.WriteLine("\n----- CLASS RESULTS -----");
Console.WriteLine($"Total students: {students}");
Console.WriteLine($"Average score: {average}");
Console.WriteLine($"Highest score: {highestScore}");
Console.WriteLine($"Lowest score: {lowestScore}");
Console.WriteLine($"Students passed: {passedCount}");
Console.WriteLine($"Students failed: {failedCount}");
  
