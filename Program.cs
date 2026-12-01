using System;
class Program
{
    static void Main ()
    {//začatek i dysplej
       Console.WriteLine("    SMART QUIZ    ");
       Console.WriteLine("INFORMAČNÍ SYSTÉMY");
      
        // Registrace 
        Console.Write("Zadejte sve jmeno: ");
        string? jmeno = Console.ReadLine(); // přidán dotazník pro povolení null hodnoty, odkaz na CS8600

        Console.WriteLine();
        Console.WriteLine("Vitejte, " + jmeno + " ve vzdelavacim kvizu!");
// hlavní menu 
string volba = "";//ptoměnna
 while (volba != "6")// Opakovani hlavniho menu
        {   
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

            if (volba == "1")
            {
                Console.WriteLine("Spoustime novy kviz!");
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

    