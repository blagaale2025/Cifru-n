using System;

namespace Cifru__n
{
    internal class Program
    {
        class CifruCezar
        {
            // Criptare cu +n
            public static string Criptare(string text, int n)
            {
                string rezultat = "";
                int deplasare = n % 26;

                foreach (char c in text)
                {
                    if (c >= 'A' && c <= 'Z')
                    {
                        char litera = (char)(c + deplasare);
                        if (litera > 'Z')
                            litera = (char)(litera - 26);

                        rezultat += litera;
                    }
                    else if (c >= 'a' && c <= 'z')
                    {
                        char litera = (char)(c + deplasare);
                        if (litera > 'z')
                            litera = (char)(litera - 26);

                        rezultat += litera;
                    }
                    else
                    {
                        rezultat += c;
                    }
                }

                return rezultat;
            }

            // Decriptare cu -n
            public static string Decriptare(string text, int n)
            {
                string rezultat = "";
                int deplasare = n % 26;

                foreach (char c in text)
                {
                    if (c >= 'A' && c <= 'Z')
                    {
                        char litera = (char)(c - deplasare);
                        if (litera < 'A')
                            litera = (char)(litera + 26);

                        rezultat += litera;
                    }
                    else if (c >= 'a' && c <= 'z')
                    {
                        char litera = (char)(c - deplasare);
                        if (litera < 'a')
                            litera = (char)(litera + 26);

                        rezultat += litera;
                    }
                    else
                    {
                        rezultat += c;
                    }
                }

                return rezultat;
            }


            public static void Criptanaliza(string textCifrat)
            {
                for (int cheie = 0; cheie <= 25; cheie++)
                {
                    string varianta = Decriptare(textCifrat, cheie);
                    Console.WriteLine($"Cheie {cheie}: {varianta}");
                }
            }
        }

        static void Main()
        {
            Console.Write("Text: ");
            string text = Console.ReadLine();

            Console.Write("n (0..25): ");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine();

            string textCriptat = CifruCezar.Criptare(text, n);
            Console.WriteLine($"Criptat (+{n}): {textCriptat}");
        }
    }
}