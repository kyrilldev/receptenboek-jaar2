namespace Week01_Console;

public static class Program
{
    public static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n--- OOSDD Week 1 Console ---");
            Console.WriteLine("1: Opdracht 1 (Write en Clear)");
            Console.WriteLine("2: Opdracht 2 (Scherm)");
            Console.WriteLine("3: Opdracht 3 (Variabelen)");
            Console.WriteLine("4: Opdracht 4 (Kruis for)");
            Console.WriteLine("5: Opdracht 5 (Kruis while)");
            Console.WriteLine("6: Opdracht 6 (Arrays)");
            Console.WriteLine("7: Opdracht 7 (Menu info)");
            Console.WriteLine("8: Opdracht 8 (Onderzoek)");
            Console.WriteLine("9: Opdracht 9 (Methoden)");
            Console.WriteLine("0: Afsluiten");
            Console.Write("Keuze: ");

            string? input = Console.ReadLine();
            if (input == "0")
                break;

            switch (input)
            {
                case "1": Opdracht1(); break;
                case "2": Opdracht2(); break;
                case "3": Opdracht3(); break;
                case "4": Opdracht4(); break;
                case "5": Opdracht5(); break;
                case "6": Opdracht6(); break;
                case "7": Opdracht7(); break;
                case "8": Opdracht8(); break;
                case "9": Opdracht9(); break;
                default:
                    Console.WriteLine("Onbekende optie.");
                    break;
            }
        }
    }

    private static void Opdracht1()
    {
        Console.Clear();
        Console.Write("Dit is een test.");
        Console.Write("Dit is een test.");
        Console.Write("Dit is een test." + Environment.NewLine);
        Console.SetCursorPosition(20, 3);
        Console.WriteLine("Tekst op (20, 3)");
    }

    private static void Opdracht2()
    {
        Console.Clear();
        Console.SetCursorPosition(1, 1);
        Console.Write("Linksboven");
        Console.SetCursorPosition(40, 1);
        Console.Write("Rechtsboven");
        Console.SetCursorPosition(20, 4);
        Console.Write("Centrum");
        Console.SetCursorPosition(1, 7);
        Console.Write("Linksonder");
        Console.SetCursorPosition(40, 7);
        Console.WriteLine("Rechtsonder");
    }

    private static void Opdracht3()
    {
        Console.Clear();
        int left = 1;
        int right = 40;
        string naam = "Kyrill";

        WriteXY(left, 1, "Linksboven");
        WriteXY(right, 1, "Rechtsboven");
        WriteXY(20, 4, naam);
        WriteXY(left, 7, "Linksonder");
        WriteXY(right, 7, "Rechtsonder");
        Console.WriteLine();
    }

    private static void Opdracht4()
    {
        int size = 9;
        for (int row = 0; row < size; row++)
        {
            for (int col = 0; col < size; col++)
            {
                if (row == size / 2 && col == size / 2)
                    Console.Write("O ");
                else if (row == col || row + col == size - 1)
                    Console.Write("X ");
                else
                    Console.Write(". ");
            }
            Console.WriteLine();
        }
    }

    private static void Opdracht5()
    {
        int size = 9;
        int row = 0;
        while (row < size)
        {
            int col = 0;
            while (col < size)
            {
                if (row == size / 2 && col == size / 2)
                    Console.Write("O ");
                else if (row == col || row + col == size - 1)
                    Console.Write("X ");
                else
                    Console.Write(". ");
                col++;
            }
            Console.WriteLine();
            row++;
        }
    }

    private static void Opdracht6()
    {
        int[] yPos = [2, 4, 6];
        string[] labels = ["Boven", "Midden", "Onder"];

        for (int i = 0; i < labels.Length; i++)
            WriteXY(5, yPos[i], labels[i]);

        Console.WriteLine();
    }

    private static void Opdracht7()
    {
        Console.WriteLine("Menu draait in Main() met een while-lus en switch-statement.");
    }

    private static void Opdracht8()
    {
        string[] items = ["Appel", "Banaan", "Kers"];
        foreach (string item in items)
            Console.WriteLine($"Item: {item}");
    }

    private static void Opdracht9()
    {
        WriteXY(2, 2, "Test via WriteXY");
        Console.WriteLine($"\n10 + 25 = {TelOp(10, 25)}");
        Console.WriteLine($"Rekenmachine (12 * 4) = {Bereken(12, 4, '*')}");
    }

    public static void WriteXY(int x, int y, string text)
    {
        Console.SetCursorPosition(x, y);
        Console.Write(text);
    }

    public static int TelOp(int a, int b) => a + b;

    public static double Bereken(double a, double b, char op) => op switch
    {
        '+' => a + b,
        '-' => a - b,
        '*' => a * b,
        '/' when b != 0 => a / b,
        _ => throw new ArgumentException("Ongeldige bewerking")
    };
}
