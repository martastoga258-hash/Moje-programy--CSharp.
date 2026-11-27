namespace ConsoleApp36
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int szukanaLiczba = 2;
            int licznik = zliczWystapienia(szukanaLiczba);
            string forma = licznik == 1 ? "raz" : "razy";

            Console.WriteLine($"Liczba {szukanaLiczba} występuje {licznik} {forma}.");
        }

        private static readonly int[] tab = { 1, 2, 2, 3, 2 };

        private static int zliczWystapienia(int szukanaLiczba)
        {
            int licznik = 0;

            for (int i = 0; i < tab.Length; i++)
            {
                if (tab[i] == szukanaLiczba)
                {
                    licznik++;
                }
            }

            return licznik;
        }
    }         // public void ZnadzIWypiszNajwieksza()

           // Sprawdzenie, czy tablica  (np . pole o nazwie 'dane')  nie jest pusta lub nullem 
        // if (dane == nul || dane.Length == 0)

               // Console.WriteLine("Tablica jest pusta.");
               // return;


          // Przechodzimy przez  pozostałe elementy tablicy
       // for (int i = 1; i < dane.Length; i++)

            // if (dane[i] > najwieksza)

           
           //     najwieksza = dane[i];


          // Wypisanie wyniku na ekranie
       // Console.WriteLine($"Największa liczba w tablicy to: {najwieksza}");
}