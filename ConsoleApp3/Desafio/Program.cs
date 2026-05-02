using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        string texto = "Este es mi correo electrónico: juan_perez.23@gmail.com. Por favor, envíeme un correo con sus comentarios.";

        string patron = @"[a-zA-Z0-9._-]+@[a-zA-Z.]+\.com";

        MatchCollection coincidencias = Regex.Matches(texto, patron);

        Console.WriteLine("Correos encontrados:");

        foreach (Match match in coincidencias)
        {
            Console.WriteLine(match.Value);
        }
    }
}