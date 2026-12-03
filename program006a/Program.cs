
string again = "a";

// Ridici cyklus programu
while (again.ToLower() == "a")
{
    // Vymazani konzole
    Console.Clear();

    // Hlavicka programu
    Console.WriteLine("*****************************************");
    Console.WriteLine("**** Prevod maxima do binarni soustavy **");
    Console.WriteLine("*****************************************");
    Console.WriteLine("************ Oleksii Petysh *************");
    Console.WriteLine("*****************************************");
    Console.WriteLine();

    // Nacteni poctu generovanych cisel
    Console.Write("Zadejte pocet generovanych cisel: ");
    int count;

    while (!int.TryParse(Console.ReadLine(), out count) || count <= 0)
    {
        Console.Write("Zadejte kladne cele cislo: ");
    }

    // Nacteni dolni meze
    Console.Write("Zadejte dolni mez: ");
    int min;

    while (!int.TryParse(Console.ReadLine(), out min))
    {
        Console.Write("Zadejte cele cislo: ");
    }

    // Nacteni horni meze
    Console.Write("Zadejte horni mez: ");
    int maxLimit;

    while (!int.TryParse(Console.ReadLine(), out maxLimit) || maxLimit < min)
    {
        Console.Write("Horni mez musi byt vetsi nebo rovna dolni mezi: ");
    }

    // Rekapitulace zadanych hodnot
    Console.WriteLine();
    Console.WriteLine("=============================");
    Console.WriteLine($"Pocet cisel: {count}");
    Console.WriteLine($"Dolni mez: {min}");
    Console.WriteLine($"Horni mez: {maxLimit}");
    Console.WriteLine("=============================");
    Console.WriteLine();

    // Generovani cisel a hledani maxima a minima
    Random random = new Random();

    int max = int.MinValue;
    int minValue = int.MaxValue;
    int maxPosition = 0;
    int minPosition = 0;

    for (int i = 1; i <= count; i++)
    {
        int number = random.Next(min, maxLimit + 1);

        Console.WriteLine($"Vygenerovane cislo {i}: {number}");

        if (number > max)
        {
            max = number;
            maxPosition = i;
        }

        if (number < minValue)
        {
            minValue = number;
            minPosition = i;
        }
    }

    // Vypis nalezeneho maxima a minima
    Console.WriteLine();
    Console.WriteLine("=============================");
    Console.WriteLine($"Maximum: {max}");
    Console.WriteLine($"Pozice prvniho maxima: {maxPosition}");
    Console.WriteLine($"Minimum: {minValue}");
    Console.WriteLine($"Pozice prvniho minima: {minPosition}");
    Console.WriteLine("=============================");

    // Prevod maxima do binarni soustavy
    Console.WriteLine();

    // Kontrola, jestli je maximum zaporne.
    if (max < 0)
    {
        // Vypise upozorneni, ze zaporne cislo nelze timto postupem prevest.
        Console.WriteLine("Zaporne cislo nelze timto postupem prevest.");
    }

    // Kontrola, jestli je maximum rovno nule.
    else if (max == 0)
    {
        // Vypise informaci o prevodu cisla nula.
        Console.WriteLine("Prevod maxima (0) do binarni soustavy:");

        // Vypise binarni zapis cisla nula.
        Console.WriteLine("Binarni zapis: 0");
    }
    else
    {
        int numberToConvert = max;
        string binary = "";

        while (numberToConvert > 0)
        {
            int remainder = numberToConvert % 2;

            binary = remainder + binary;

            numberToConvert = numberToConvert / 2;
        }

        Console.WriteLine($"Prevod maxima ({max}) do binarni soustavy:");
        Console.WriteLine($"Binarni zapis: {binary}");
    }

    Console.WriteLine("=============================");

    // Dotaz na opakovani programu
    Console.WriteLine();
    Console.WriteLine("Pro opakovani programu stisknete klavesu a.");
    Console.WriteLine("Jakoukoliv jinou klavesou program ukoncite.");
    Console.Write("Chcete program spustit znovu? ");

    again = Console.ReadLine() ?? "";
}

Console.WriteLine("Konec programu.");
