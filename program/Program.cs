using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter score:");
        int score = Convert.ToInt32(Console.ReadLine());

        string grade = EvaluateGrade(score);
        Console.WriteLine($"Your grade: {grade}");
    }

    static string EvaluateGrade(int score)
    {
        if (score >= 90 && score <= 100)
        {
            return "Excellent";
        }
        else if (score >= 75 && score < 90)
        {
            return "Good";
        }
        else if (score >= 50 && score < 75)
        {
            return "Average";
        }
        else if (score >= 0 && score < 50)
        {
            return "Fail";
        }
        else
        {
            return "Invalid score";
        }
    }
}
