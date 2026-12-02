decimal balance = 100m;
bool running = true;

while (running)
{
    Console.WriteLine("Wpisz komendę (saldo, wplata, wyplata, status, pomoc, wyjscie):");
    string command = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();

    switch (command)
    {
        case "saldo":
            Console.WriteLine($"Aktualne saldo: {balance} zł.");
            break;

        case "wplata":
            Console.WriteLine("Ile chcesz wpłacić?");
            string? depositInput = Console.ReadLine();

            if (int.TryParse(depositInput, out int depositAmount) && depositAmount > 0)
            {
                balance += depositAmount;
                Console.WriteLine($"Wpłacono {depositAmount} zł. Nowe saldo: {balance} zł.");
            }
            else
            {
                Console.WriteLine("Błędna kwota! Wpisz liczbę całkowitą większą od 0.");
            }
            break;

        case "wyplata":
            Console.WriteLine("Ile chcesz wypłacić?");
            string? withdrawalInput = Console.ReadLine();

            if (int.TryParse(withdrawalInput, out int withdrawalAmount) && withdrawalAmount > 0)
            {
                if (withdrawalAmount <= balance)
                {
                    balance -= withdrawalAmount;
                    Console.WriteLine($"Wypłacono {withdrawalAmount} zł. Nowe saldo: {balance} zł.");
                }
                else
                {
                    Console.WriteLine("Nie masz wystarczających środków na koncie.");
                }
            }
            else
            {
                Console.WriteLine("Błędna kwota! Wpisz liczbę całkowitą większą od 0.");
            }
            break;

        case "status":
            string statusMessage = balance switch
            {
                <= 0m => "Konto puste lub na minusie",
                < 100m => "Skromnie",
                >= 100m => "Jest zapas"
            };
            Console.WriteLine($"Status konta: {statusMessage}.");
            break;

        case "pomoc":
            Console.WriteLine("Dostępne komendy: saldo, wplata, wyplata, status, pomoc, wyjscie");
            break;

        case "wyjscie":
            running = false;
            Console.WriteLine("Dziękujemy i zapraszamy ponownie!");
            break;

        default:
            Console.WriteLine("Nieznana komenda! Wpisz 'pomoc', aby zobaczyć listę komend.");
            break;
    }
}