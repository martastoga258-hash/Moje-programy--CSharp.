using System.Globalization;

namespace ConsoleApp42
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var bank = new Bank();

            // Przykładowe konta na start
            var k1 = bank.UtworzKonto("Jan Kowalski", 1000m);
            var k2 = bank.UtworzKonto("Anna Nowak", 500m);

            while (true)
            {
                Console.WriteLine("\n=== SYSTEM BANKOWY ===");
                Console.WriteLine("1. Załóż konto");
                Console.WriteLine("2. Wpłać środki");
                Console.WriteLine("3. Wypłać środki");
                Console.WriteLine("4. Przelew między kontami");
                Console.WriteLine("5. Sprawdź saldo");
                Console.WriteLine("6. Lista wszystkich kont");
                Console.WriteLine("0. Wyjście");
                Console.Write("Wybierz opcję: ");

                string? wybor = Console.ReadLine();

                switch (wybor)
                {
                    case "1":
                        Console.Write("Imię i nazwisko właściciela: ");
                        string? wlasciciel = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(wlasciciel))
                        {
                            Console.WriteLine("Błąd: imię i nazwisko nie może być puste.");
                            break;
                        }
                        decimal saldoStartowe = WczytajKwote("Saldo początkowe (może być 0): ", pozwalajZero: true);
                        var noweKonto = bank.UtworzKonto(wlasciciel.Trim(), saldoStartowe);
                        Console.WriteLine($"Utworzono konto nr {noweKonto.NumerKonta} dla {noweKonto.Wlasciciel}.");
                        break;

                    case "2":
                        int nrWplaty = WczytajNumerKonta();
                        decimal kwotaWplaty = WczytajKwote("Kwota wpłaty: ");
                        if (bank.Wplac(nrWplaty, kwotaWplaty))
                            Console.WriteLine("Wpłata zakończona sukcesem.");
                        else
                            Console.WriteLine("Błąd: nie znaleziono konta lub podano niepoprawną kwotę.");
                        break;

                    case "3":
                        int nrWyplaty = WczytajNumerKonta();
                        decimal kwotaWyplaty = WczytajKwote("Kwota wypłaty: ");
                        if (bank.Wyplac(nrWyplaty, kwotaWyplaty))
                            Console.WriteLine("Wypłata zakończona sukcesem.");
                        else
                            Console.WriteLine("Błąd: brak konta, zła kwota lub niewystarczające środki.");
                        break;

                    case "4":
                        Console.WriteLine("Konto źródłowe:");
                        int zrodlo = WczytajNumerKonta();
                        Console.WriteLine("Konto docelowe:");
                        int cel = WczytajNumerKonta();
                        decimal kwotaPrzelewu = WczytajKwote("Kwota przelewu: ");
                        if (bank.Przelej(zrodlo, cel, kwotaPrzelewu))
                            Console.WriteLine("Przelew wykonany.");
                        else
                            Console.WriteLine("Błąd: sprawdź numery kont, kwotę oraz saldo konta źródłowego.");
                        break;

                    case "5":
                        int nrSalda = WczytajNumerKonta();
                        var konto = bank.ZnajdzKonto(nrSalda);
                        if (konto != null)
                            Console.WriteLine($"Konto #{konto.NumerKonta} ({konto.Wlasciciel}) — Saldo: {konto.Saldo:F2} PLN");
                        else
                            Console.WriteLine("Nie znaleziono konta.");
                        break;

                    case "6":
                        bank.WyswietlWszystkieKonta();
                        break;

                    case "0":
                        Console.WriteLine("Do widzenia!");
                        return;

                    default:
                        Console.WriteLine("Nieprawidłowa opcja.");
                        break;
                }
            }
        }

        static int WczytajNumerKonta()
        {
            while (true)
            {
                Console.Write("Podaj numer konta: ");
                if (int.TryParse(Console.ReadLine(), out int nr) && nr > 0)
                    return nr;
                Console.WriteLine("Podaj poprawny numer konta (liczba całkowita).");
            }
        }

        static decimal WczytajKwote(string komunikat, bool pozwalajZero = false)
        {
            while (true)
            {
                Console.Write(komunikat);
                string? tekst = Console.ReadLine()?.Replace(',', '.');
                if (decimal.TryParse(tekst, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal kwota))
                {
                    if ((pozwalajZero && kwota >= 0) || (!pozwalajZero && kwota > 0))
                        return Math.Round(kwota, 2);
                }
                Console.WriteLine("Podaj poprawną kwotę.");
            }
        }
    }

    class KontoBankowe
    {
        public int NumerKonta { get; }
        public string Wlasciciel { get; }
        public decimal Saldo { get; private set; }

        public KontoBankowe(int numerKonta, string wlasciciel, decimal saldoPoczatkowe)
        {
            NumerKonta = numerKonta;
            Wlasciciel = wlasciciel;
            Saldo = saldoPoczatkowe;
        }

        public bool Wplac(decimal kwota)
        {
            if (kwota <= 0) return false;
            Saldo += kwota;
            return true;
        }

        public bool Wyplac(decimal kwota)
        {
            if (kwota <= 0 || kwota > Saldo) return false;
            Saldo -= kwota;
            return true;
        }
    }

    class Bank
    {
        private readonly List<KontoBankowe> _konta = new();
        private int _nastepnyNumer = 1001;

        public KontoBankowe UtworzKonto(string wlasciciel, decimal saldoPoczatkowe)
        {
            var konto = new KontoBankowe(_nastepnyNumer++, wlasciciel, saldoPoczatkowe);
            _konta.Add(konto);
            return konto;
        }

        public KontoBankowe? ZnajdzKonto(int numerKonta)
        {
            return _konta.Find(k => k.NumerKonta == numerKonta);
        }

        public bool Wplac(int numerKonta, decimal kwota)
        {
            var konto = ZnajdzKonto(numerKonta);
            return konto != null && konto.Wplac(kwota);
        }

        public bool Wyplac(int numerKonta, decimal kwota)
        {
            var konto = ZnajdzKonto(numerKonta);
            return konto != null && konto.Wyplac(kwota);
        }

        public bool Przelej(int zrodloNr, int celNr, decimal kwota)
        {
            if (zrodloNr == celNr || kwota <= 0) return false;

            var zrodlo = ZnajdzKonto(zrodloNr);
            var cel = ZnajdzKonto(celNr);

            if (zrodlo == null || cel == null) return false;
            if (!zrodlo.Wyplac(kwota)) return false;

            cel.Wplac(kwota);
            return true;
        }

        public void WyswietlWszystkieKonta()
        {
            if (_konta.Count == 0)
            {
                Console.WriteLine("Brak kont w systemie.");
                return;
            }

            Console.WriteLine("\n--- LISTA KONT ---");
            foreach (var k in _konta)
            {
                Console.WriteLine($"#{k.NumerKonta} | {k.Wlasciciel} | Saldo: {k.Saldo:F2} PLN");
            }
        }
    }
}
