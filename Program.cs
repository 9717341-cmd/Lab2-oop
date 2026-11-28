using System.Text;
using Lab3_2.Demo;
using Lab3_2.Models;

namespace Lab3_2;

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // Варіант 4: 6 об'єктів класу «Коло»
        Circle[] circles = CreateCircles();

        CollectionsDemo.Run(CreateCircles());
        TreeDemo.Run(circles);
    }

    private static Circle[] CreateCircles() => new[]
    {
        new Circle("Червоний", "Чорний", 5),
        new Circle("Зелений", "Синій", 3),
        new Circle("Синій", "Білий", 8),
        new Circle("Жовтий", "Червоний", 1.5),
        new Circle("Білий", "Зелений", 4),
        new Circle("Чорний", "Жовтий", 9.5)
    };
}
