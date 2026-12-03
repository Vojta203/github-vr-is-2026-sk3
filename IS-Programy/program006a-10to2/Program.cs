string again = "a";
Console.Clear();
// .ToLower() převede vstup na malá písmena, takže program bude pokračovat při zadávání malého "a" tak i velkého "A"
while(again.ToLower() == "a")
{
    Console.Clear();
    Console.WriteLine("****************************************");
    Console.WriteLine("**** Generátor - max, min + obrazec ***");
    Console.WriteLine("****************************************");
    Console.WriteLine("************ Tomáš Žižka ***************");
    Console.WriteLine("****************************************");
    Console.WriteLine("****************************************");
    Console.WriteLine();

    // Vstup pro počet generovaných čísel
    Console.Write("Zadejte počet generovaných čísel (kladné celé číslo): ");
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

    // Deklarace pole a jeho alokace v paměti
    int[] myRandNumbs = new int[n];

    // Inicializace generátoru náhodných čísel
    Random myRandNumb = new Random();
    // Random myRandNumb = new Random(50); // Pevný seed pro testovací účely (vždy stejná čísla)

    Console.WriteLine("Generovaná čísla: ");
    for(int i = 0; i < myRandNumbs.Length; i++ )
    {
        // Generování i-tého náhodného čísla
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound+1);
        Console.Write($"{myRandNumbs[i]}; ");
    }
    
    // Začátek konkrétního algoritmu

    int max = myRandNumbs[0];
    int min = myRandNumbs[0];
    int posMax = 0;
    int posMin = 0;

    for(int i = 1; i < n; i++)
    {
        if(myRandNumbs[i] > max)
        {
            max = myRandNumbs[i];
            posMax = i;
        }

        if(myRandNumbs[i] < min)
        {
            min = myRandNumbs[i];
            posMin = i;
        }
    }

    Console.WriteLine();
    Console.WriteLine("===================================");
    Console.WriteLine($"Max: {max}");
    Console.WriteLine($"Pozice prvního max: {posMax}");
    Console.WriteLine($"Min: {min}");
    Console.WriteLine($"Pozice prvního min: {posMin}");
    Console.WriteLine("===================================");
    Console.WriteLine();

    // převod do dvojkové soustavy


    //ošetření speciálních příkladů
    if (max == 0)
    {
        Console.WriteLine($"Binární zápis maxima ({max}):0");
    }
    else if(max < 0)
    {
        Console.WriteLine("Maximum je záporné - převod do binární soustavy není možné.");
    }
    else
    {
        //hlavní část - maximum můžeme převést do binární soustavy
        int tempMax = max;

        //pole pro jednotlivé zbytky (jehož velikost bude závislá na použitém datovém typu)
        int[] remainders = new int[32];
        int count = 0;

        while (tempMax > 0)
        {
            // zbytek po dělení 2
            remainders[count] = tempMax % 2;

            // celočíselné dělení
            tempMax = tempMax / 2;


            // zvětšení počítadla
            count++;

        }

        // výpis zbytků v opačném pořadí
        Console.WriteLine($"Binární zápis maxima ({max}): ");
        for(int i = count -1; i >= 0; i-- )
        {
            Console.Write(remainders[i]);
        }
        
        Console.WriteLine();
        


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