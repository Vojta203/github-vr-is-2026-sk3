using System.Threading.Tasks.Dataflow;
using System.Xml.Serialization;

string again = "a";
Console.Clear();
// .ToLower() převede vstup na malá písmena, takže program bude pokračovat při zadávání malého "a" tak i velkého "A"
while(again.ToLower() == "a")
{
    Console.Clear();
    Console.WriteLine("***************************************");
    Console.WriteLine("*** Generátor - max, min + obrazec  ***");
    Console.WriteLine("***************************************");
    Console.WriteLine("************ Vojtěch Rais *************");
    Console.WriteLine("***************************************");
    Console.WriteLine("***************************************");
    Console.WriteLine();

    // Vstup pro počet hodnot
    Console.Write("Zadejte počet generovaných čísel (kladné celé číslo): ");
    int n;
    while(!int.TryParse(Console.ReadLine(), out n) || n<=0)
    {
        Console.Write("Nezadali jste celé kladné číslo! Zadejte počet čísel znovu: ");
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
        Console.Write("Nezadali jste celé číslo a nebo je číslo menší než dolní mez! Zadejte horní mez znovu: ");
    }

    
    // Rekapitulace zadaných hodnot
    Console.WriteLine();
    Console.WriteLine("====================================");
    // Proměnné vypsané vedle sebe
    Console.WriteLine($"Počet generovaných čísel: {n}; dolní mez: {lowerBound}; horní mez: {upperBound}");
    Console.WriteLine("====================================");
    Console.WriteLine();
    

    // Začátek konkrétního algoritmu

    // Deklarace pole a alokace v paměti
    int[] myRandNumbs = new int[n];

    // initializace generátoru náhodných čísel
    Random myRandNumb = new Random();

    // Random myRandNumb = new Random(50); // Pevný seed pro testování 

    Console.WriteLine("Generováná čísla: ");
    for(int i = 0; i < myRandNumbs.Length; i++)
    {
        //generování i-tého náhodného čísla
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound + 1);
        Console.Write($"{myRandNumbs[i]}; ");
    }


    int max = myRandNumbs[0];
    int min = myRandNumbs[0];
    int posMax = 0;
    int posMin = 0;
    int countMax = 1;
    int countMin = 1;
    string positionsMax = "0";
    string positionsMin = "0";

    for(int i = 1; i < n; i++)
    {
        if(myRandNumbs[i] > max)
        {
            max = myRandNumbs[i];
            posMax = i;
            countMax = 1;
            positionsMax = i.ToString();    
        }
        else if(myRandNumbs[i] == max)
        {
            countMax++;
            positionsMax += ", " + i;
        }

        if(myRandNumbs[i] < min)
        {
           min = myRandNumbs[i];
           posMin = i;
           countMin = 1;
           positionsMin = i.ToString();

        }
        else if(myRandNumbs[i] == min)
        {
            countMin++;
            positionsMin += ", " + i;
        }
    }
    

    Console.WriteLine();
    Console.WriteLine("===================================================================");
    Console.WriteLine($"Max: {max}");
    Console.WriteLine($"pozice prvního max: {posMax}");
    Console.WriteLine($"Počet maximálních hodnot: {countMax}");
    Console.WriteLine($"Pozice všech maximálních prvků: {positionsMax}");

    Console.WriteLine($"min: {min}");
    Console.WriteLine($"pozice prvního min: {posMin}");
    Console.WriteLine($"Počet minimálních hodnot: {countMin}");
    Console.WriteLine($"Pozice všech minimálních prvků: {positionsMin}");
    Console.WriteLine("===================================================================");
    Console.WriteLine();

    // Vykreslení obrazce, jehož výška i šířka je řízena hodnotou max
    
    if(max >= 3)
    {
        // bude se vykreslovat
        for(int i = 0; i < max; i++)
        {
            int spaces = 0;
            int stars = 0;
            
            // počet mezer a počet hvězdiček pro aktuální řádek
            if(i < max / 2 )
            {
                // horní polovina
                spaces = i;
                stars = max - (2 * i);
            }
            else
            {
                // dolní polovina            DU+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
                // pro dolní polovinu musím navíc řešit, zda je max liché nebo sudé
                spaces = max - 1 - i;
                stars = max - (2 * spaces);
            }
            
            // Vykreslení mezer

            for(int sp = 0; sp < spaces; sp++)
            {
            Console.Write(" ");
            }

            // Vykreslení hvězd

            for(int st = 0; st < stars; st++)
            {
            Console.Write("*");
            }
            // Po té, co vykreslíme mezery a hvězdičky musíme odřádkovat
            Console.WriteLine();
        }
    } 
    else
    {
        // NEbude se vykreslovat
        Console.WriteLine("Maximum je menší než 3 => obrazec nelze vykreslit");
    }

    // Konec konkrétního algoritmu

    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter. ");
    Console.WriteLine("Jakokouli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";
}
