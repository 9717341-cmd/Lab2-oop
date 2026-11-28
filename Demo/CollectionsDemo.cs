using System.Collections;
using Lab3_2.Models;

namespace Lab3_2.Demo;

/// <summary>
/// Основні операції (додавання, видалення, оновлення, пошук, прохід)
/// для узагальненої колекції List&lt;T&gt;, неузагальненої ArrayList і масиву.
/// </summary>
public static class CollectionsDemo
{
    public static void Run(Circle[] source)
    {
        DemoGenericList(source);
        DemoArrayList(source);
        DemoArray(source);
        PrintComparison();
    }

    private static void DemoGenericList(Circle[] source)
    {
        ConsoleHelper.Title("List<Circle> — узагальнена колекція");

        // Додавання
        var list = new List<Circle>();
        foreach (Circle circle in source)
            list.Add(circle);
        list.Add(new Circle("Сірий", "Чорний", 7));
        ConsoleHelper.PrintAll("Після додавання:", list);

        // Видалення
        list.RemoveAt(0);
        list.RemoveAll(c => c.FillColor == "Сірий");
        ConsoleHelper.PrintAll("Після видалення першого та сірих кіл:", list);

        // Оновлення — без приведення типів
        list[0].Radius *= 2;
        list[1] = new Circle("Фіолетовий", "Білий", 4.5);
        ConsoleHelper.PrintAll("Після оновлення [0] (R×2) та заміни [1]:", list);

        // Пошук
        Circle found = list.Find(c => c.CalculateArea() > 50);
        Console.WriteLine($"Перше коло з площею > 50: {found?.GetInfo() ?? "немає"}");
        Console.WriteLine($"Індекс кола з контуром «Синій»: {list.FindIndex(c => c.ContourColor == "Синій")}");
    }

    private static void DemoArrayList(Circle[] source)
    {
        ConsoleHelper.Title("ArrayList — неузагальнена колекція (елементи зберігаються як object)");

        // Додавання — можна додати що завгодно, тип не перевіряється компілятором
        var arrayList = new ArrayList();
        foreach (Circle circle in source)
            arrayList.Add(circle);
        arrayList.Add(42); // int упаковується (boxing) в object
        Console.WriteLine($"Елементів: {arrayList.Count} (включно з числом 42 — помилка типу не виявлена)");

        // Видалення
        arrayList.Remove(42); // розпаковка/порівняння через Equals
        arrayList.RemoveAt(arrayList.Count - 1);
        ConsoleHelper.PrintAll("Після видалення числа 42 та останнього кола:", arrayList);

        // Оновлення — потрібне явне приведення типу
        ((Circle)arrayList[0]).FillColor = "Помаранчевий";
        arrayList[1] = new Circle("Бірюзовий", "Сірий", 2.2);
        ConsoleHelper.PrintAll("Після оновлення [0] та заміни [1]:", arrayList);

        // Пошук — вручну, з перевіркою типу
        Circle biggest = null;
        foreach (object item in arrayList)
        {
            if (item is Circle circle && (biggest == null || circle.Radius > biggest.Radius))
                biggest = circle;
        }

        Console.WriteLine($"Найбільше коло: {biggest?.GetInfo()}");
    }

    private static void DemoArray(Circle[] source)
    {
        ConsoleHelper.Title("Circle[] — масив (фіксований розмір)");

        // Додавання — масив не росте, потрібно створювати новий
        var array = new Circle[source.Length];
        Array.Copy(source, array, source.Length);
        Array.Resize(ref array, array.Length + 1);
        array[^1] = new Circle("Рожевий", "Червоний", 3.3);
        ConsoleHelper.PrintAll("Після додавання (Array.Resize):", array);

        // Видалення — зсув елементів і зменшення розміру
        int removeIndex = 2;
        for (int i = removeIndex; i < array.Length - 1; i++)
            array[i] = array[i + 1];
        Array.Resize(ref array, array.Length - 1);
        ConsoleHelper.PrintAll($"Після видалення елемента з індексом {removeIndex}:", array);

        // Оновлення
        array[0].ContourColor = "Золотий";
        ConsoleHelper.PrintAll("Після оновлення контуру [0]:", array);

        // Пошук
        int index = Array.FindIndex(array, c => c.FillColor == "Зелений");
        Console.WriteLine($"Індекс зеленого кола: {index}");
        Circle small = Array.Find(array, c => c.Radius < 2);
        Console.WriteLine($"Коло з R < 2: {small?.GetInfo() ?? "немає"}");
    }

    private static void PrintComparison()
    {
        ConsoleHelper.Title("Порівняння");
        Console.WriteLine("* List<T>  — типобезпечний, без упаковки, розмір змінюється автоматично, зручні методи Find/RemoveAll.");
        Console.WriteLine("* ArrayList — зберігає object: потрібні приведення типів, value-типи упаковуються,");
        Console.WriteLine("              помилки типів виявляються лише під час виконання.");
        Console.WriteLine("* Масив     — найшвидший доступ за індексом і типобезпечний, але має фіксований розмір:");
        Console.WriteLine("              додавання/видалення потребує копіювання (Array.Resize).");
    }
}
