
using System;

class Program
{
    static void Main()
    {
        // Zacatek a displej
        Console.WriteLine("    SMART QUIZ    ");
        Console.WriteLine("INFORMACNI SYSTEMY");

        // Registrace
        Console.Write("Zadejte sve jmeno: ");
        string jmeno = Console.ReadLine() ?? "";

        Console.WriteLine();
        Console.WriteLine("Vitejte, " + jmeno + " ve vzdelavacim kvizu!");

        // Hlavni menu
        string volba = "";

        // Opakovani hlavniho menu, pokud uzivatel nezada volbu "6" pro ukonceni programu
        while (volba != "6")
        {
            Console.WriteLine();
            Console.WriteLine("HLAVNI MENU");
            Console.WriteLine("[1]. Spustit novy kviz");
            Console.WriteLine("[2]. Vyber kategorie");
            Console.WriteLine("[3]. Vyber obtiznosti");
            Console.WriteLine("[4]. Historie vysledku");
            Console.WriteLine("[5]. Statistiky");
            Console.WriteLine("[6]. Ukoncit program");

            Console.WriteLine();
            Console.Write("Vyberte moznost (1-6): ");

            volba = Console.ReadLine() ?? "";

            // Spusteni noveho kvizu
            if (volba == "1")
            {
                int score = 0;//přidavame počitadlo bodů

                Console.WriteLine();
                Console.WriteLine("=== NOVY KVIZ ===");

                Console.WriteLine("[1]. Co je CPU?");
                Console.WriteLine("A) Procesor");
                Console.WriteLine("B) Operacni pamet");
                Console.WriteLine("C) Pevny disk");

                Console.Write("Vase odpoved: ");
                string odpoved = Console.ReadLine() ?? "";//чтобы программа не получила значение null, если пользователь ничего не ввёл, а вместо этого сохранила пустую строку ""

                if (odpoved.ToUpper() == "A")//"a" == "a" возвращает true
                {
                    Console.WriteLine("Spravne!");
                    score = score + 1;//přidáváme bod za správnou odpověď, a ukládáme ho do proměnné score
                }
                else
                {
                    Console.WriteLine("Spatne. Spravna odpoved je A) Procesor.");
                }

// Druha otazka
Console.WriteLine();
Console.WriteLine("[2]. Co je RAM?");
Console.WriteLine("A) Procesor");
Console.WriteLine("B) Operacni pamet");
Console.WriteLine("C) Pevny disk");

Console.Write("Vase odpoved: ");
string odpoved2 = Console.ReadLine() ?? "";

if (odpoved2.ToUpper() == "B")
{
    Console.WriteLine("Spravne!");
    score = score + 1;
}
else
{
    Console.WriteLine("Spatne. Spravna odpoved je B) Operacni pamet.");
}

                // Vysledek kvizu
                Console.WriteLine();
                Console.WriteLine("Vas vysledek: " + score + " bodu");
            }
            else if (volba == "2")
            {
                Console.WriteLine("Vyberte kategorii kvizu.");
            }
            else if (volba == "3")
            {
                Console.WriteLine("Vyberte obtiznost kvizu.");
            }
            else if (volba == "4")
            {
                Console.WriteLine("Historie vysledku.");
            }
            else if (volba == "5")
            {
                Console.WriteLine("Statistiky uzivatele.");
            }
            else if (volba == "6")
            {
                Console.WriteLine("Dekujeme za hrani. Nashledanou!");
            }
            else
            {
                Console.WriteLine("Neplatna volba. Zkuste to znovu.");
            }
        }
    }
}