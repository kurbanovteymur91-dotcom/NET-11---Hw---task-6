List<int> numbers = [2, 3, 4, 5, 6, 7];

Console.WriteLine("Квадрат числа:");
Print(Process(numbers, Square));

Console.WriteLine();

Console.WriteLine("Куб числа:");
Print(Process(numbers, Cube));

Console.WriteLine();

Console.WriteLine("Увеличить на 10:");
Print(Process(numbers, Add10));

Console.WriteLine();

Console.WriteLine("Уменьшить на 5:");
Print(Process(numbers, Minus5));

Console.WriteLine();


List<int> Process(List<int> numbers, Func<int, int> func)
{
    List<int> result = [];

    foreach (int i in numbers)
    {
        result.Add(i);
    }
    return result;
}

void Print(List<int> numbers)
{
    foreach (int i in numbers)
    {
        Console.WriteLine($"{i}");
    }
    Console.WriteLine();

}
int Square(int value) => value * value;
int Cube(int value) => value * value * value;

int Add10(int value) => value + 10;
int Minus5(int value) => value - 5;