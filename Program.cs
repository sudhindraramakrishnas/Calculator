using System;

namespace Calculator;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        while (true)
        {
            DrawMenu();

            var key = Console.ReadKey(intercept: true).KeyChar;

            if (key == 'q' || key == 'Q')
            {
                Console.Clear();
                PrintColored("\n  Goodbye!\n", ConsoleColor.Cyan);
                break;
            }

            if (key == '1')
                RunOperation("+");
            else if (key == '2')
                RunOperation("-");
            else if (key == '3')
                RunOperation("*");
            else
            {
                PrintColored("\n  Invalid choice. Press any key to try again...", ConsoleColor.Red);
                Console.ReadKey(intercept: true);
            }
        }
    }

    static void DrawMenu()
    {
        Console.Clear();
        PrintColored("  ╔══════════════════════════╗\n", ConsoleColor.Cyan);
        PrintColored("  ║     Simple Calculator     ║\n", ConsoleColor.Cyan);
        PrintColored("  ╠══════════════════════════╣\n", ConsoleColor.Cyan);
        PrintColored("  ║  ", ConsoleColor.Cyan);
        PrintColored("[1]", ConsoleColor.Yellow);
        PrintColored(" Addition               ║\n", ConsoleColor.Cyan);
        PrintColored("  ║  ", ConsoleColor.Cyan);
        PrintColored("[2]", ConsoleColor.Yellow);
        PrintColored(" Subtraction            ║\n", ConsoleColor.Cyan);
        PrintColored("  ║  ", ConsoleColor.Cyan);
        PrintColored("[3]", ConsoleColor.Yellow);
        PrintColored(" Multiplication         ║\n", ConsoleColor.Cyan);
        PrintColored("  ║  ", ConsoleColor.Cyan);
        PrintColored("[Q]", ConsoleColor.Yellow);
        PrintColored(" Quit                   ║\n", ConsoleColor.Cyan);
        PrintColored("  ╚══════════════════════════╝\n", ConsoleColor.Cyan);
        Console.Write("\n  Choose an option: ");
    }

    static void RunOperation(string op)
    {
        Console.Clear();
        string title = op switch { "+" => "Addition", "-" => "Subtraction", "*" => "Multiplication", _ => op };
        PrintColored($"\n  -- {title} --\n\n", ConsoleColor.Cyan);

        double a = ReadNumber("  Enter first number : ");
        double b = ReadNumber("  Enter second number: ");

        double result = op switch { "+" => a + b, "-" => a - b, "*" => a * b, _ => 0 };

        Console.WriteLine();
        PrintColored("  -------------------------\n", ConsoleColor.DarkCyan);
        Console.Write($"  Result: {a} {op} {b} = ");
        PrintColored($"{result}\n", ConsoleColor.Green);
        PrintColored("  -------------------------\n", ConsoleColor.DarkCyan);

        Console.Write("\n  Press any key to return to menu...");
        Console.ReadKey(intercept: true);
    }

    static double ReadNumber(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (double.TryParse(input, out double value))
                return value;

            PrintColored("  Invalid input. Please enter a valid number.\n", ConsoleColor.Red);
        }
    }

    static void PrintColored(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ResetColor();
    }
}
