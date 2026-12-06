
int[] scores = { 60, 80, 40, 80, 90 };

Console.WriteLine(SumArray(scores));
Console.WriteLine(CountAtLeast(scores, 50));
Console.WriteLine("Минимум: " + FindMin(scores));
Console.WriteLine("Максимум: " + FindMax(scores));



int SumArray(int[] numbers)
{
    int sum = 0;

    foreach (int number in numbers)
    {
        sum += number;
    }

    return sum;
}

int CountAtLeast(int[] numbers, int limit)
{
    int count = 0;

    foreach (int number in numbers)
    {
        if (number >= limit)
        {
            count++;
        }
    }

    return count;
}

int FindMax(int[] numbers)
{
    int max = numbers[0];

    for (int i = 1; i < numbers.Length; i++)
    {
        if (numbers[i] > max)
        {
            max = numbers[i];
        }
    }

    return max;
}

int FindMin(int[] numbers)
{
    int min = numbers[0];

    for (int i = 1; i < numbers.Length; i++)
    {
        if (numbers[i] < min)
        {
            min = numbers[i];
        }
    }

    return min;
}


Console.WriteLine(FindIndex(scores, 80));
Console.WriteLine(FindIndex(scores, 100));
int FindIndex(int[] numbers, int target)
{
    for (int i = 0; i < numbers.Length; i++)
    {
        if (numbers[i] == target)
        {
            return i;
        }
    }

    return -1;
}


// Анализатор результатов

int[] aaa = new int[7];

for (int i = 0; i < aaa.Length; i++)
{
    Console.Write($"Результат {i + 1}: ");
    aaa[i] = Convert.ToInt32(Console.ReadLine());
}

Console.WriteLine();
Console.WriteLine(">>> Анализ результатов <<<");
Console.WriteLine();

Console.WriteLine("Сумма: " + SumArray(scores));
Console.WriteLine("Минимум: " + FindMin(scores));
Console.WriteLine("Максимум: " + FindMax(scores));
Console.WriteLine("Результатов 50 и больше: " + CountAtLeast(scores, 50));

Console.Write("Какой результат найти: ");
int target = Convert.ToInt32(Console.ReadLine());

int foundIndex = FindIndex(scores, target);

if (foundIndex == -1)
{
    Console.WriteLine("Результат не найден");
}
else
{
    Console.WriteLine("Первый индекс: " + foundIndex);
}


