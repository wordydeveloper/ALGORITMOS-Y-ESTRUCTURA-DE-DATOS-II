using System;

class Program
{
    static void Main(string[] args)
    {
        int[] numeros = { 1, 2, 3, 4, 5 };
        int inf, sup, mitad, dato;
        bool encontrado = false;

        Console.Write("Digite el numero a buscar: ");
        dato = int.Parse(Console.ReadLine());

        inf = 0;
        sup = numeros.Length - 1;

        while (inf <= sup)
        {
            mitad = (inf + sup) / 2;

            if (numeros[mitad] == dato)
            {
                encontrado = true;
                Console.WriteLine("El numero se encontro en la pos: " + mitad);
                break;
            }
            else if (numeros[mitad] > dato)
            {
                sup = mitad - 1;
            }
            else
            {
                inf = mitad + 1;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("El numero NO se encontro");
        }

        Console.ReadKey();
    }
}