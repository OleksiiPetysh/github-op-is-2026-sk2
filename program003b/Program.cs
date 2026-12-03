
// Promenna pro opakovani programu
string again = "a";

// Ridici cyklus programu
while (again.ToLower() == "a")
{
    // Vymazani konzole
    Console.Clear();

    // Hlavicka programu
    Console.WriteLine("*****************************************");
    Console.WriteLine("********* Barevny obdelnik **************");
    Console.WriteLine("*****************************************");
    Console.WriteLine("************ Oleksii Petysh *************");
    Console.WriteLine("*****************************************");
    Console.WriteLine();
    Console.WriteLine();

    // Nacteni sirky obrazce
    Console.Write("Zadejte sirku obrazce (cele cislo): ");
    int width;

    while (!int.TryParse(Console.ReadLine(), out width) || width <= 0)
    {
        Console.Write("Zadejte kladne cele cislo: ");
    }

    // Nacteni vysky obrazce
    Console.Write("Zadejte vysku obrazce (cele cislo): ");
    int height;

    while (!int.TryParse(Console.ReadLine(), out height) || height <= 0)
    {
        Console.Write("Zadejte kladne cele cislo: ");
    }

    // Rekapitulace zadanych hodnot
    Console.WriteLine();
    Console.WriteLine("=============================");
    Console.WriteLine($"Sirka: {width}; Vyska: {height}");
    Console.WriteLine("=============================");
    Console.WriteLine();

    // Zde budeme pokracovat konkretnim algoritmem

    // Vykreslovani obdelniku
    for (int i = 1; i <= height; i++)
    {
        // Zmena barvy podle cisla radku
        if (i % 2 == 0)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
        }

        // Vykresleni hvezdicek
        for (int j = 1; j <= width; j++)
        {
            Console.Write("* ");
        }

        // Prechod na novy radek
        Console.WriteLine();
    }

    // Navrat puvodni barvy konzole
    Console.ResetColor();

    // Dotaz na opakovani programu
    Console.WriteLine();
    Console.WriteLine("Pro opakovani programu stisknete klavesu a.");
    Console.WriteLine("Jakoukoliv jinou klavesou program ukoncite.");
    Console.Write("Chcete program spustit znovu? ");

    again = Console.ReadLine() ?? "";
}

Console.WriteLine("Konec programu.");
