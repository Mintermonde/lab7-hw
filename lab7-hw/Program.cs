Random rand = new Random();
List<double> memo = new List<double>();
Console.WriteLine("Введенные числа в Memo:");
for (int i = 0; i < 10; i++)
{
    memo.Add(rand.NextDouble() * 30 - 10); // диапазон от -10 до 20
    Console.Write($"{memo[i]:F2} ");
}
Console.WriteLine();

// массив из положительных чисел Memo
List<double> positiveArray = new List<double>();
Console.WriteLine("Положительные числа:");
foreach (double item in memo)
{
    if (item > 0)
    {
        positiveArray.Add(item);
        Console.Write($"{item:F2} ");
    }
}
Console.WriteLine();

// есть ли в массиве элементы из промежутка
bool hasElementsInRange = false;
Console.WriteLine("Элементы в промежутке (3, 12):");
foreach (double item in positiveArray)
{
    if (item > 3 && item < 12)
    {
        hasElementsInRange = true;
        Console.Write($"{item:F2} ");
    }
}
Console.WriteLine();

if (hasElementsInRange)
    Console.WriteLine("В массиве ЕСТЬ элементы из промежутка (3, 12)");
else
    Console.WriteLine("В массиве НЕТ элементов из промежутка (3, 12)");