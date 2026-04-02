using System;

namespace ejerciciosApp.Utils;

public static class Terminal
{
    public static void Titulo(string texto)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\n==== {texto} ====");
        Console.ResetColor();
    }

    public static void Lista<T>(IEnumerable<T> items)
    {
        foreach (var item in items)
            Console.WriteLine($"  • {item}");
    }

    public static void Resultado(string etiqueta, object valor)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write($"{etiqueta}: ");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(valor);
        Console.ResetColor();
    }

    public static void Fin(string texto)
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine($"\n{texto}");
        Console.ResetColor();
    }
}