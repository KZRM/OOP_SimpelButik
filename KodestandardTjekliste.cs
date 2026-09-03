using System;
using Spectre.Console;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(new Rule("[bold yellow]OOP Opgaver[/]").Centered());

            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Vælg en opgave:")
                    .AddChoices(
                        "Opgave 1 - Butik",
                        "Opgave 2 - Skolebibliotek",
                        "Opgave 3 - Collections og Exceptions",
                        "Opgave 4 - Arv og polymorfi",
                        "Opgave 6 - UML og løs kobling",
                        "Afslut"));

            switch (choice)
            {
                case "Opgave 1 - Butik":
                    Opgave1.Run();
                    break;

                case "Opgave 2 - Skolebibliotek":
                    Opgave2.Run();
                    break;

                case "Opgave 3 - Collections og Exceptions":
                    Opgave3.Run();
                    break;

                case "Opgave 4 - Arv og polymorfi":
                    Opgave4.Run();
                    break;

                case "Opgave 6 - UML og løs kobling":
                    Opgave6.Run();
                    break;

                case "Afslut":
                    return;
            }
        }
    }
}
