//6 var
try
{
    Console.Write("Введите a0: ");
    double a0 = double.Parse(Console.ReadLine()!);

    Console.Write("Введите r: ");
    double r = double.Parse(Console.ReadLine()!);

    Console.Write("Введите n: ");
    int n = int.Parse(Console.ReadLine()!);

    if (n <= 0) throw new GeometricException("Количество членов должно быть положительным", n);
    if (Math.Abs(r - 1) < 1e-10) throw new GeometricException("Знаменатель не может быть равен 1", r);

    double an = a0 * Math.Pow(r, n - 1);
    double sum = (a0 - an * r) / (1 - r);

    Console.WriteLine($"Сумма геометрической прогрессии: S = {sum:F2}");
    Console.WriteLine($"Последний член a{n} = {an:F2}");
}
catch (GeometricException ex)
{
    Console.WriteLine(ex.Message + " " + ex.Value);
}


class GeometricException : Exception
{
    public object Value { get; }

    public GeometricException(string? message, object val) : base(message)
    {
        Value = val;
    }
}