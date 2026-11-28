using System.Globalization;

namespace Lab3_2.Models;

/// <summary>
/// Коло (варіант 4): колір заповнення, колір контуру, радіус.
/// Методи: обчислення площі, довжини кола, виведення інформації.
/// Порівнюється за радіусом (потрібно для впорядкування в бінарному дереві).
/// </summary>
public class Circle : IComparable<Circle>
{
    private double _radius;

    public Circle(string fillColor, string contourColor, double radius)
    {
        FillColor = fillColor;
        ContourColor = contourColor;
        Radius = radius;
    }

    public string FillColor { get; set; }
    public string ContourColor { get; set; }

    public double Radius
    {
        get => _radius;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(Radius), "Радіус має бути додатним.");
            _radius = value;
        }
    }

    public double CalculateArea() => Math.PI * Radius * Radius;

    public double CalculateCircumference() => 2 * Math.PI * Radius;

    public string GetInfo() => string.Format(CultureInfo.InvariantCulture,
        "Коло: R = {0:0.##}, заповнення = {1}, контур = {2}, S = {3:0.##}, L = {4:0.##}",
        Radius, FillColor, ContourColor, CalculateArea(), CalculateCircumference());

    public override string ToString() => GetInfo();

    public int CompareTo(Circle other) => other is null ? 1 : Radius.CompareTo(other.Radius);
}
