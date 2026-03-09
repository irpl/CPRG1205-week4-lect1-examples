double[] costs = new double[3];

for (int i = 0; i < 3; i++)
{
    Console.WriteLine($"enter the cost of item number {i+1}");
    double cost = Convert.ToDouble(Console.ReadLine());

    costs[i] = cost;

}

for (int i = 0; i < 3; i++)
{
    Console.WriteLine($"the cost of item {i+1} is {costs[i]}");
}

double sum = 0;
for (int i = 0; i < 3; i++)
{
    sum = sum + costs[i];
}
Console.WriteLine($"your total cost for your meal is {sum}");