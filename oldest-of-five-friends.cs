int[] numbers1 = new int[5];

int[] numbers2 = { 1, 4, 78, 9, 12 };

//Console.WriteLine(numbers2);

for (int i = 0; i < 5; i++)
{
    Console.WriteLine($"how old is friend number {i+1}?");
    int age = Convert.ToInt32(Console.ReadLine());

    numbers1[i] = age;
}

int oldest_age = 0;

for (int i = 0; i < 5; i++)
{
    if (numbers1[i] > oldest_age)
    {
        oldest_age = numbers1[i];
    }
}

Console.WriteLine($"your oldest friend is {oldest_age} years old.");