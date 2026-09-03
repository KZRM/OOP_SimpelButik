using CarRental;
using Spectre.Console;

class Opgave6
{



    /// <summary>
    /// UML: https://mermaid.live/edit#pako:eNq1Vl1v2jAU_SuW90KXgIAAhQh1UqEP1dqqKtUepkjIJC5YTWzkOG1Z2_8-27GdBGi1PfQFcT_POdfXhlcYswTDEMYpyvM5QWuOsogmhONYEEbB_XlEI6qjYIY4eI0oANMpWuWCo1icnSm7LQ1C12DJ8ZqogCq9KbIV5o3wiiOaNDyZRE-1h1AhTZJitMbakeCYZCgFywSRdHfLSVz6V4xJJ8nvMBVYd_smibVMx0MGPjAhje4sjewDBWtQfWAhK8QT1d8zJXdH1dnouRVnHddWm6dAritpnsWZN5R5WtllTZi32LDnc5ST-JI-sNaJ4a5DKkt6nhhJjC0KTlsKiuJng2bj79Uh_kK0PMRy4ilDyQxtUUzE7mfZWWZ80TTLhCbkiZvQ1R6VGulb-YHpGnO3giX7HCMxYwUVukk960sVONiK_KJiUuM9K3LBMmw5262nKMMNR8LJE-b5lUSgOT5yc7YbRmt-zza2MlVHJ-VYNxesdWos943hZO35B5Rs_LbOqCZZ7aUcWSl4jgS-JxmWJyUQF8ps-H-AJaaJc5t5S69gskl1590cl7H5VrqR8qDSuLzDMSZbsZAdVSavm-7KoLTlSDlOfnVQtr-vXzvZ2wd7jRt9yxG6jou6Sq9SeVGJ9JzI-4ZGd6SOS-mVLGalQk9BGi6HN1_tvONhhlpua_05MOCNE9vTZ154WYn5A4px-cRrcLttAr-II0_LRSbvyZFm_1K7yPL_rlSzmb612_pNCwHiT2poztt4NKqwHXMEexEEU5kYwW6n810aZndD8FhIDmWrz9JWRE5yb3yf5vNirTjslUzfOp1jwwsBybYpztTvAf-o7mBwB1XQh2tOEhgKXmAfSu0SSppQjziCYiOTIxjKrwnijxGU45U1W0R_M5bZMs6K9QaGDyjNpVVsE7lf5v-CS9EE9CsIw6CrW8DwFb7AsH3a63fGo-FpPwh63clg2PfhDob9oDMJeoPeqD_sDwfDyfjdh380aK8TjEenk25_MAzGk1E3CHyICsEWOxqXeO9_AUaIDCQ
    /// </summary>

    public static void Run()
    {
        while (true)
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(
                new Rule("[bold yellow]Opgave 6 - SjællandBil[/]").Centered());

            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Vælg en handling:")
                    .AddChoices(
                        "Kør demonstration",
                        "Tilbage"));

            switch (choice)
            {
                case "Kør demonstration":
                    RunDemonstration();
                    break;

                case "Tilbage":
                    return;
            }
        }
    }

    static void RunDemonstration()
    {
        AnsiConsole.Clear();
        AnsiConsole.Write(
            new Rule("[bold]Demonstration af udlejning[/]").Centered());

        Car passengerCar = new PassengerCar(
            "AB12345",
            "Toyota",
            "Corolla",
            120000,
            450m,
            5);

        Car van = new Van(
            "CD67890",
            "Ford",
            "Transit",
            80000,
            650m,
            1200);

        CarRental.Customer firstCustomer = new CarRental.Customer(
            "Anna Jensen",
            "12345678",
            "20112233");

        CarRental.Customer secondCustomer = new CarRental.Customer(
            "Peter Hansen",
            "87654321",
            "40556677");

        AnsiConsole.MarkupLine($"\n[bold]Biler:[/] {passengerCar.ShowBasicInfo()}");
        AnsiConsole.WriteLine(van.ShowBasicInfo());

        Rental firstRental = new Rental(
            DateTime.Today.AddDays(-3),
            firstCustomer,
            passengerCar,
            new EmailReceiptSender());

        firstRental.SendReceipt();

        try
        {
            new Rental(
                DateTime.Today,
                secondCustomer,
                passengerCar,
                new SmsReceiptSender());
        }
        catch (InvalidOperationException ex)
        {
            AnsiConsole.MarkupLine($"[yellow]Forventet fejl:[/] {ex.Message}");
        }

        decimal firstPrice = firstRental.ReturnCar(
            DateTime.Today,
            120125);

        AnsiConsole.MarkupLine(
            $"[green]Personbilen er afleveret. Pris: {firstPrice:0.00} kr.[/]");

        Rental secondRental = new Rental(
            DateTime.Today,
            secondCustomer,
            van,
            new SmsReceiptSender());

        secondRental.SendReceipt();

        decimal secondPrice = secondRental.ReturnCar(
            DateTime.Today,
            80080);

        AnsiConsole.MarkupLine(
            $"[green]Varevognen er afleveret. Pris: {secondPrice:0.00} kr.[/]");

        WaitForInput();
    }

    static void WaitForInput()
    {
        AnsiConsole.MarkupLine(
            "\n[grey]Tryk Enter for at gå tilbage...[/]");

        Console.ReadLine();
    }
}
