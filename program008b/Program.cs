
string again = "a";

while (again.ToLower() == "a")
{
    Console.Clear();

    // Hlavička programu
    Console.WriteLine("*****************************************");
    Console.WriteLine("******** Kombinovana uloha **************");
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

    // Bubble Sort - razeni sestupne
    for (int i = 0; i < count - 1; i++)
    {
        for (int j = 0; j < count - 1 - i; j++)
        {
            if (numbers[j] < numbers[j + 1])
            {
                int temp = numbers[j];
                numbers[j] = numbers[j + 1];
                numbers[j + 1] = temp;
            }
        }
    }

    // Vypis serazenych cisel
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Serazena cisla pomoci Bubble Sort - sestupne:");

    for (int i = 0; i < count; i++)
    {
        Console.Write(numbers[i] + "; ");
    }

    // Hledani druheho nejvetsiho ruzneho cisla
    int secondLargest = int.MinValue;

    for (int i = 1; i < count; i++)
    {
        if (numbers[i] < numbers[0])
        {
            secondLargest = numbers[i];
            break;
        }
    }

    Console.WriteLine();
    Console.WriteLine();

    if (secondLargest == int.MinValue)
    {
        Console.WriteLine("Druhe nejvetsi ruzne cislo neexistuje.");
    }
    else
    {
        Console.WriteLine("Druhe nejvetsi cislo je: " + secondLargest);

        // Vykresleni obdelniku
        if (secondLargest > 0)
        {
            int height = secondLargest;
            int width = 12;

            Console.WriteLine();
            Console.WriteLine("Obrazec:");

            for (int i = 1; i <= height; i++)
            {
                for (int j = 1; j <= width; j++)
                {
                    if (i == 1 || i == height || j == 1 || j == width)
                    {
                        Console.Write("*");
                    }
                    else
                    {
                        Console.Write(" ");
                    }
                }

                Console.WriteLine();
            }
        }
        else
        {
            Console.WriteLine("Cislo musi byt kladne, aby bylo mozne vykreslit obdelnik.");
        }
    }

    // Dotaz na opakovani
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakovani programu stisknete klavesu a.");
    Console.WriteLine("Jakoukoliv jinou klavesou program ukoncite.");
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";
}
