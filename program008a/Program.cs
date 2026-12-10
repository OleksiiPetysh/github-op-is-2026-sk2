
string again = "a";

while (again.ToLower() == "a")
{
    Console.Clear();

    // Hlavička programu
    Console.WriteLine("*****************************************");
    Console.WriteLine("************ Bubble Sort ****************");
    Console.WriteLine("*****************************************");
    Console.WriteLine("************ Oleksii Petysh *************");
    Console.WriteLine("*****************************************");
    Console.WriteLine();

    // Nacteni poctu cisel
    int count;
    do
    {
        Console.Write("Zadejte pocet generovanych cisel: ");
    }
    while (!int.TryParse(Console.ReadLine(), out count) || count <= 0);

    // Nacteni dolni meze
    int min;
    Console.Write("Zadejte dolni mez: ");
    while (!int.TryParse(Console.ReadLine(), out min))
    {
        Console.Write("Zadejte cele cislo: ");
    }

    // Nacteni horni meze
    int maxLimit;
    do
    {
        Console.Write("Zadejte horni mez: ");
    }
    while (!int.TryParse(Console.ReadLine(), out maxLimit) || maxLimit < min);

    // Vytvoreni pole a generatoru
    int[] numbers = new int[count];
    Random random = new Random();

    // Generovani cisel
    Console.WriteLine();
    Console.WriteLine("Nahodna cisla:");

    for (int i = 0; i < count; i++)
    {
        numbers[i] = random.Next(min, maxLimit + 1);
        Console.Write(numbers[i] + "; ");
    }

    // Pocitadla operaci
    int comparisons = 0;
    int swaps = 0;

    // Bubble Sort - razeni vzestupne
    for (int i = 0; i < count - 1; i++)
    {
        for (int j = 0; j < count - 1 - i; j++)
        {
            comparisons++;

            if (numbers[j] > numbers[j + 1])
            {
                int temp = numbers[j];
                numbers[j] = numbers[j + 1];
                numbers[j + 1] = temp;

                swaps++;
            }
        }
    }

    // Vypis serazenych cisel
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Serazena cisla pomoci Bubble Sort:");

    for (int i = 0; i < count; i++)
    {
        Console.Write(numbers[i] + "; ");
    }

    // Vypis analyzy algoritmu
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Analyza algoritmu:");
    Console.WriteLine("Pocet porovnani: " + comparisons);
    Console.WriteLine("Pocet vymen: " + swaps);

    // Dotaz na opakovani
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakovani programu stisknete klavesu a.");
    Console.WriteLine("Jakoukoliv jinou klavesou program ukoncite.");
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";
}
