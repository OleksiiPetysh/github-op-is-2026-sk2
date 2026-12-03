
// Promenna pro opakovani programu
string again = "a";

// Ridici cyklus programu
while (again.ToLower() == "a")
{
    // Vymazani konzole
    Console.Clear();

    // Hlavicka programu
    Console.WriteLine("*****************************************");
    Console.WriteLine("********* Vykreslovani obrazcu **********");
    Console.WriteLine("*****************************************");
    Console.WriteLine("************ Oleksii Petysh *************");
    Console.WriteLine("*****************************************");
    Console.WriteLine();
    Console.WriteLine();

    // Nacteni sirky obrazce
    Console.Write("Zadejte sirku obrazce: ");
    int width;
    

    // while | Повторяет код, пока условие выполняется 
    // Console.ReadLine() | Считывает то, что ввёл пользователь 
    // int.TryParse() | Проверяет, можно ли преобразовать ввод в целое число 
    // out width | Записывает полученное число в переменную width 
    // ! | Означает отрицание (НЕ) |
    // || | Означает ИЛИ 
    // width <= 0 | Проверяет, меньше ли число или равно нулю 
    while (!int.TryParse(Console.ReadLine(), out width) || width <= 0)
    {
        Console.Write("Zadejte kladne cele cislo: ");
    }

    // Nacteni vysky obrazce
    Console.Write("Zadejte vysku obrazce: ");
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

    // Vyber obrazce
    Console.WriteLine("Vyberte obrazec:");
    Console.WriteLine("1 - Obdelnik");
    Console.WriteLine("2 - Pravouhly trojuhelnik");
    Console.WriteLine("3 - Obraceny trojuhelnik");
    Console.WriteLine("4 - Rovnoramenny trojuhelnik");

    Console.Write("Vase volba: ");
    int choice;

    while (!int.TryParse(Console.ReadLine(), out choice) ||
           choice < 1 || choice > 4)
    {
        Console.Write("Zadejte cislo od 1 do 4: ");
    }

    // Zde budeme pokracovat konkretnim algoritmem

// Pokud uzivatel vybere obrazec cislo 1, vykreslime obdelnik.
if (choice == 1)
    {
    
    // for	Начинает цикл
    // int	Тип данных — целое число
    // i	Переменная-счётчик цикла
    // = 1	Начинаем считать с 1
    // i <= height	Повторяем, пока i меньше или равно высоте
    // i++	После каждого повторения увеличиваем i на 1

    // Vnejsi cyklus pocita radky podle vysky.
    for (int i = 1; i <= height; i++)
    {
        // Vnitrni cyklus pocita hvezdicky podle sirky.
        for (int j = 1; j <= width; j++)
        {
            // Vypise hvezdicku na stejnem radku.
            Console.Write("* ");
        }

        // Prejde na novy radek.
        Console.WriteLine();
    }
}

    // Pokud uzivatel vybere obrazec cislo 2, vykreslime trojuhelnik.

    else if (choice == 2)
    {
        // Vnejsi cyklus pocita radky podle vysky.
        for (int i = 1; i <= height; i++)
        {
            // Vnitrni cyklus vypisuje tolik hvezdicek, kolik je aktualni cislo radku.
            for (int j = 1; j <= i; j++)
            {
                // Vypise hvezdicku na stejnem radku.
                Console.Write("* ");
            }

            // Prejde na novy radek.
            Console.WriteLine();
        }
    }

    // Vykresleni obraceneho trojuhelniku
// Pokud uzivatel vybere obrazec cislo 3, vykreslime obraceny trojuhelnik.
else if (choice == 3)

//int i = height — начинаем с максимальной высоты.
//i >= 1 — цикл работает, пока i не станет меньше 1.
//i-- — уменьшает i на 1 после каждой строки.

    {
    // Vnejsi cyklus pocita radky od vysky smerem k jedne.
    for (int i = height; i >= 1; i--)
    {
        // Vnitrni cyklus vypisuje hvezdicky podle aktualni hodnoty i.
        for (int j = 1; j <= i; j++)
        {
            // Vypise hvezdicku na stejnem radku.
            Console.Write("* ");
        }

        // Prejde na novy radek.
        Console.WriteLine();
    }
}

    // Vykresleni rovnoramenného trojuhelniku
// Pokud uzivatel vybere obrazec cislo 4, vykreslime rovnoramenny trojuhelnik.
else if (choice == 4)
{
    // Vnejsi cyklus pocita radky podle vysky.
    for (int i = 1; i <= height; i++)
    {
        // Vnitrni cyklus vypisuje mezery pred hvezdickami.
        for (int j = 1; j <= height - i; j++)
        {
            Console.Write("  ");
        }

        // Vnitrni cyklus vypisuje hvezdicky podle vzorce 2 * i - 1.
        for (int j = 1; j <= 2 * i - 1; j++)
        {
            Console.Write("* ");
        }

        // Prejde na novy radek.
        Console.WriteLine();
    }
}

    // Dotaz na opakovani programu
    Console.WriteLine();
    Console.WriteLine("Pro opakovani programu stisknete klavesu a.");
    Console.WriteLine("Jakoukoliv jinou klavesou program ukoncite.");
    Console.Write("Chcete program spustit znovu? ");

    again = Console.ReadLine() ?? "";
}

Console.WriteLine("Konec programu.");
