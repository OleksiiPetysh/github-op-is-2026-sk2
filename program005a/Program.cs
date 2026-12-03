using System.Text;

Console.Clear();
string again = "a";
// .ToLower() převede vstup na malá písmena, takže program bude pokračovat při zadávání "a" tak i "A"
while(again.ToLower() == "a" )
{
    Console.WriteLine();
    Console.Clear();
    Console.WriteLine("******************************************");
    Console.WriteLine("**** Generátor - max a min + obrazec *****");
    Console.WriteLine("******************************************");
    Console.WriteLine("************** Oleksii Petysh ************");
    Console.WriteLine("******************************************");
    Console.WriteLine("******************************************");

    // Vstup pro počet generovaných čísel
    Console.Write("Zadejte počet generovaných (kladné celé číslo): ");
    int n;
    while(!int.TryParse(Console.ReadLine(), out n) || n<=0 )
    {
        Console.Write("Nezadali jste celé kladné celé číslo! Zadejte počet čísel znovu: ");
    }

    // Vstup pro dolní mez
    Console.Write("Zadejte dolní mez (celé číslo): ");
    int lowerBound;
    while(!int.TryParse(Console.ReadLine(), out lowerBound))
    {
        Console.Write("Nezadali jste celé číslo! Zadejte dolní mez znovu: ");
    }

    // Vstup pro horní mez
    Console.Write("Zadejte horní mez (celé číslo větší nebo rovno hodnotě pro dolní mez): ");
    int upperBound;
    while(!int.TryParse(Console.ReadLine(), out upperBound) || upperBound < lowerBound)
    {
        Console.Write("Nezadali jste celé číslo nebo je horní mez menší než dolní mez! Zadejte horní mez znovu: ");
    }

  
    // Rekapitulace zadaných hodnot
    Console.WriteLine();
    Console.WriteLine("==================================");
    // Výpis zadaných hodnot do jednoho řádku
    Console.WriteLine($"Počet generovaných čísel: {n}; Dolní mez: {lowerBound}; Horní mez: {upperBound}");
    Console.WriteLine("==================================");
    Console.WriteLine();

// Deklarace pole a alokace v paměti
int[] myRandNumbs = new int[n];

// Inicializace generátoru náhodných čísel
Random myRandNumb = new Random();

// Generování čísel
Console.WriteLine("Generovaná čísla: ");

for (int i = 0; i < myRandNumbs.Length; i++)
{
    myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound + 1);
    Console.Write($"{myRandNumbs[i]}; ");
}

// Hledání maximální a minimální hodnoty
int max = myRandNumbs[0];
int min = myRandNumbs[0];

int posMax = 0;
int posMin = 0;

for (int i = 0; i < n; i++)
{
    if (myRandNumbs[i] > max)
    {
        max = myRandNumbs[i];
        posMax = i;
    }

    if (myRandNumbs[i] < min)
    {
        min = myRandNumbs[i];
        posMin = i;
    }
}

// Výpis výsledků
Console.WriteLine();
Console.WriteLine();
Console.WriteLine("========== VÝSLEDKY ==========");
Console.WriteLine($"Maximální číslo: {max}");
Console.WriteLine($"Pozice maxima: {posMax + 1}");
Console.WriteLine($"Minimální číslo: {min}");
Console.WriteLine($"Pozice minima: {posMin + 1}");
Console.WriteLine("==============================");

// Vykreslení obrazce - přesýpací hodiny

Console.WriteLine();
Console.WriteLine("Obrazec:");
Console.WriteLine();

// Vykreslení obrazce - přesýpací hodiny

int size = upperBound;

Console.WriteLine();
Console.WriteLine("Obrazec:");
Console.WriteLine();

// Vnější cyklus - jednotlivé řádky
for (int i = 0; i < size; i++)
{
    int stars;

    // Horní část obrazce
    if (i < size / 2)
    {
        stars = size - 2 * i;
    }
    // Dolní část obrazce
    else
    {
        stars = size - 2 * (size - 1 - i);
    }

    // Výpočet mezer
    int spaces = (size - stars) / 2;

    // Vykreslení mezer
    for (int j = 0; j < spaces; j++)
    {
        Console.Write("  ");
    }

    // Vykreslení hvězdiček
    for (int j = 0; j < stars; j++)
    {
        Console.Write("* ");
    }

    Console.WriteLine();
}


        // Konec jádra konkrétního algoritmu


        // Dotaz směrem k uživateli na opakování
        Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter. ");
    Console.WriteLine("Jakokouli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";

}   