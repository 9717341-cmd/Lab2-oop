using Lab3_2.Collections;
using Lab3_2.Models;

namespace Lab3_2.Demo;

/// <summary>
/// Демонстрація узагальненого бінарного дерева з об'єктами Circle та іншим типом (string).
/// </summary>
public static class TreeDemo
{
    public static void Run(Circle[] source)
    {
        ConsoleHelper.Title("BinaryTree<Circle> — прямий обхід (preorder)");

        var tree = new BinaryTree<Circle>(); // порядок за IComparable<Circle> (радіус)
        foreach (Circle circle in source)
            tree.Add(circle);

        Console.WriteLine($"Елементів у дереві: {tree.Count}");
        tree.PreOrder(c => Console.WriteLine("  " + c.GetInfo()));

        Circle red = tree.Find(c => c.FillColor == "Червоний");
        Console.WriteLine($"\nПошук червоного кола: {red?.GetInfo() ?? "немає"}");
        Console.WriteLine($"Contains(source[0]): {tree.Contains(source[0])}");

        tree.Remove(source[0]);
        Console.WriteLine($"\nПісля видалення кореня ({source[0].Radius}), елементів: {tree.Count}");
        foreach (Circle circle in tree.ToPreOrderArray())
            Console.WriteLine("  " + circle.GetInfo());

        // Дерево узагальнене — працює з будь-яким типом-класом
        ConsoleHelper.Title("BinaryTree<string> — те саме дерево для іншого типу");
        var words = new BinaryTree<string>(StringComparer.CurrentCulture);
        foreach (string word in new[] { "коло", "арка", "сфера", "вісь", "радіус", "діаметр" })
            words.Add(word);
        Console.WriteLine("  " + string.Join(" -> ", words.ToPreOrderArray()));

        // var wrong = new BinaryTree<int>(); // не скомпілюється: int — структура
    }
}
