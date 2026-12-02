# Kieszonkowe CLI (C#)

Prosta aplikacja konsolowa w C# symulująca zarządzanie saldem konta za pomocą komend tekstowych.

## Funkcje
- `saldo` – wyświetla aktualny stan konta
- `wplata` – dodaje wpłaconą kwotę do salda (z walidacją poprawności liczby)
- `wyplata` – odejmuje wypłacaną kwotę, jeśli na koncie jest wystarczająca liczba środków
- `status` – ocenia stan konta za pomocą wyrażenia `switch` (*switch expression*)
- `pomoc` – wyświetla listę dostępnych komend
- `wyjscie` – kończy działanie programu

## Czego dotyczy ćwiczenie
- pętli `while` sterowanej flagą logiczną (`bool`)
- instrukcji `switch` oraz wyrażenia `switch` (*pattern matching* z operatorami porównania)
- bezpiecznego parsowania danych wejściowych z konsoli (`int.TryParse`)
- normalizacji tekstu wejściowego (`Trim`, `ToLowerInvariant`)