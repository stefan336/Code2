using System;
using System.Collections;
using System.Runtime.CompilerServices;

class Program
{
    static void Main()
    {

        int wybor = -1;

        while (wybor != 0)
        {
            Console.WriteLine("1 - Dodawanie");
            Console.WriteLine("2 - Odejmowanie");
            Console.WriteLine("3 - Mnozenie");
            Console.WriteLine("4 - Dzielenie");
            Console.WriteLine("0 - Wyjscie");


            wybor = int.Parse(Console.ReadLine());

            switch (wybor)
            {
                case 1:
                    Dodawanie();
                    break;

                case 2:
                    Odejmowanie();
                    break;

                case 3:
                    Mnożenie();
                    break;
                case 4:
                    Dzielenie();
                    break;

            }
        }
    }

    static int PobierzLiczbe()
    {
        Console.WriteLine("podaj liczbe");
        return int.Parse(Console.ReadLine());
    }

    static void Dodawanie()
    {
        int a = PobierzLiczbe();
        int b = PobierzLiczbe();
        int wynik = a + b;
        Console.WriteLine("twoj wynik " + wynik);
    }
    static void Odejmowanie()
    {
        int a = PobierzLiczbe();
        int b = PobierzLiczbe();
        int wynik = a - b;
        Console.WriteLine("twoj wynik " + wynik);
    }
    static void Mnożenie()
    {
        int a;
        int b;

        Console.WriteLine("Podaj liczbe a:");
        a = int.Parse(Console.ReadLine());
        Console.WriteLine("Podaj liczbe b:");
        b = int.Parse(Console.ReadLine());

        int wynik = a * b;
        Console.WriteLine("twoj wynik " + wynik);
    }
    static void Dzielenie()
    {
        int a;
        int b;

        Console.WriteLine("Podaj liczbe a:");
        a = int.Parse(Console.ReadLine());
        Console.WriteLine("Podaj liczbe b:");
        b = int.Parse(Console.ReadLine());

        int wynik = a / b;
        Console.WriteLine("twoj wynik " + wynik);
    }
}
