int[] numbers = { 5, 8, 12, 3, 7, 10, 4 };
int even = 0;
int odd = 0;
for (int i = 0; i < numbers.Length; i++)
{
    if (numbers[i] % 2 == 0)
    {
        even++;
    }
    else
    {
        odd++;
    }
}
Console.WriteLine($"Pocet sude: {even}");
Console.WriteLine($"Pocet liche: {odd}");