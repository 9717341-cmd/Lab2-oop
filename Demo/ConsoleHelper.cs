using System.Collections;

namespace Lab3_2.Demo;

internal static class ConsoleHelper
{
    public static void Title(string text)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"===== {text} =====");
        Console.ResetColor();
    }

    /// <summary>Прохід по будь-якому набору даних (List, ArrayList, масив) через IEnumerable.</summary>
    public static void PrintAll(string header, IEnumerable items)
    {
        Console.WriteLine(header);
        int index = 0;
        foreach (object item in items)
            Console.WriteLine($"  [{index++}] {item}");
    }
}
