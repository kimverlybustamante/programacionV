using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("IMPLEMENTACION DE CONJUNTOS");

        HashSet<string> estudiantes = new HashSet<string>()
        {
            "Ana", "Carlos", "Luis"
        };

        estudiantes.Add("Maria");
        estudiantes.Remove("Carlos");

        foreach (var e in estudiantes)
        {
            Console.WriteLine(e);
        }

        Console.WriteLine("\nIMPLEMENTACION DE MAPAS");

        Dictionary<string, int> notas = new Dictionary<string, int>()
        {
            {"Ana",9},
            {"Carlos",8},
            {"Luis",10}
        };

        notas["Maria"] = 9;
        notas["Carlos"] = 10;

        foreach (var n in notas)
        {
            Console.WriteLine(n.Key + ": " + n.Value);
        }
    }
}