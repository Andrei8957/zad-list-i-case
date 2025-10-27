// See https://aka.ms/new-console-template for more information
Console.WriteLine("izberi opciq - ");
Console.WriteLine("1.Dobavi ocenka");
Console.WriteLine("2.Premahni ocenka");
Console.WriteLine("3.Pokaji vsichki ocenki");
Console.WriteLine("4.Sredna ocenka");
Console.WriteLine("5.Tyrsi ocenka");
Console.WriteLine("6.Izchisti vsichki ocenki");
Console.WriteLine("7.Izhod");
List<int> ocenki = new List<int>();
int izbor;
do
{
    Console.WriteLine("wywedi izbor");
     izbor = int.Parse(Console.ReadLine());

    if (izbor == 1)
    {
        Console.WriteLine("Vavedete ocenka:");
        int ocenka = int.Parse(Console.ReadLine());
        if (ocenka < 2 || ocenka > 6)
        {
            Console.WriteLine("Nevalidna ocenka. Opitvate se da vavedete ocenka mejdu 2 i 6.");
            ocenka = int.Parse(Console.ReadLine());
            while (ocenka < 2 || ocenka > 6)
            {
                Console.WriteLine("Nevalidna ocenka. Opitvate se da vavedete ocenka mejdu 2 i 6.");
                ocenka = int.Parse(Console.ReadLine());
            }
            ocenki.Add(ocenka);
        }
        else
        {
            ocenki.Add(ocenka);
        }
        }
    else if (izbor == 2)
    {
        Console.WriteLine("Vavedete ocenka za premahvane:");
        int ocenka = int.Parse(Console.ReadLine());
        ocenki.Remove(ocenka);
    }
    else if (izbor == 3)
    {
        Console.WriteLine("Vsichki ocenki:");
        for (int i = 0; i < ocenki.Count; i++)
        {
            Console.WriteLine(ocenki[i]);
        }
    }
    else if (izbor == 4)
    {
        if (ocenki.Count > 0)
        {
            double sredna = ocenki.Average();
            Console.WriteLine($"Sredna ocenka: {sredna:f2}");
        }
        else
        {
            Console.WriteLine("Nqma vavedeni ocenki.");
        }
    }
    else if (izbor == 5)
    {
        Console.WriteLine("Vavedete ocenka za tursene:");
        int ocenka = int.Parse(Console.ReadLine());
        if (ocenki.Contains(ocenka))
        {
            Console.WriteLine("Ocenka namerena.");
        }
        else
        {
            Console.WriteLine("Ocenka ne e namerena.");
        }
    }
    else if (izbor == 6)
    {
        ocenki.Clear();
        Console.WriteLine("Vsichki ocenki sa izchisteni.");
    }
} while (izbor != 7);


