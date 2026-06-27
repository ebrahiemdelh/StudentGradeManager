namespace StudentGradeManager;

internal class Program
{
    static void Main(string[] args)
    {
        int[] scores = new int[5];

        for (int i = 0; i < 5; i++)
        {
            Console.Write($"Enter score for Student {i + 1}: ");
            scores[i] = int.Parse(Console.ReadLine()!);
        }

        Console.WriteLine("\n--- Results ---");
        for (int i = 0; i < 5; i++)
        {
            Grade grade = GetGrade(scores[i]);
            Console.WriteLine($"Student {i + 1}: Score = {scores[i]}, Grade = {grade}");
        }

        double avg = CalculateAverage(scores);
        GetMinMax(scores, out int min, out int max);

        Console.WriteLine($"\nClass Average: {avg}");
        Console.WriteLine($"Minimum Score: {min}");
        Console.WriteLine($"Maximum Score: {max}");
    }
    enum Grade { A, B, C, D, F }

    static Grade GetGrade(int score)
    {
        if (score >= 90) return Grade.A;
        if (score >= 80) return Grade.B;
        if (score >= 70) return Grade.C;
        if (score >= 60) return Grade.D;
        return Grade.F;
    }
    static double CalculateAverage(int[] scores)
    {
        int sum = 0;
        foreach (int s in scores) sum += s;
        return (double)sum / scores.Length;
    }

    static void GetMinMax(int[] scores, out int min, out int max)
    {
        min = scores[0];
        max = scores[0];
        for (int i = 1; i < scores.Length; i++)
        {
            if (scores[i] < min) min = scores[i];
            if (scores[i] > max) max = scores[i];
        }
    }
}
