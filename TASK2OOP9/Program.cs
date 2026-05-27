using System;

class Task2
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        string input = "а * ПАВА";

        char baseChar = input[0];
        char insertChar = input[2];

        string rest = input.Substring(4).ToLower();
        string result = $"{insertChar} {baseChar} ";

        foreach (char c in rest)
        {
            result += $"{insertChar} {c} ";
        }

        Console.WriteLine($"Результат: {result.Trim()}");
        Console.ReadKey();
    }
}
