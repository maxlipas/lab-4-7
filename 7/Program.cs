//6 вариант
//базовый уровень

List<double> list = new List<double>();
Random rand = new Random();

int count = rand.Next(5, 30);
for (int i = 0; i < count; i++)
{
    double random = rand.NextDouble()*100;
    list.Add(random);
}
foreach (var item in list) Console.WriteLine($"{item:F2}");

double sum=0;

for (int i = 1; i < list.Count; i++)
{
    sum += list[i];
}
double avg=sum/list.Count;

Console.WriteLine($"Минимальное число: {avg:F2}");
