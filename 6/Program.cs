//6 var
using System.Collections.Generic;

Console.Write("Введите число N: ");
int N = int.Parse(Console.ReadLine()!);

SumDelegate GetSum = (n) =>
{
    int sum = 1;
    int sqrt = (int)Math.Sqrt(n);

    for (int i = 2; i <= sqrt; i++)
    {
        if (n % i == 0)
        {
            sum += i;
            if (i != n / i)
            {
                sum += n / i;
            }
        }
    }
    return sum;
};

for (int i = 2; i <= N; i++)
{
    int sum = GetSum(i);
    if (sum > i && sum <= N)
    {
        int sumFriend = GetSum(sum);

        if (sumFriend == i)
        {
            Console.WriteLine($"{i} и {sum}");
        }
    }
}
delegate int SumDelegate(int n);