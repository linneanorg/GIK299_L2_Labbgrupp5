namespace GIK299_L2_Labbgrupp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
        // Vi googlade på temperatur för varje dag i maj i Falun år 2026 och tog svaret som genererades av Googles AI.
        // Vi gjorde en array för att det är ett bestämt antal element.
        double[] temperatur = { 26, 22, 16, 15, 14, 12, 14, 17, 16, 15, 12, 9, 7, 10, 15, 12, 14, 16, 17, 21, 18, 22, 23, 23, 21, 21, 15, 18, 22, 20, 23 };

        // Skapar en variabel som kan anropa metoder från klassen 
        Temperaturanalys manad = new Temperaturanalys(temperatur);
            // Skriver ut temperaturen för varje dag i maj
            manad.SkrivUtVarjeDag();

            // Skapar en variabel som kan anropar metoden räknaMedelTemp och skriver sedan ut
            double medelTemp = manad.RaknaMedelTemp();
            Console.WriteLine($"Medeltemperaturen i maj var {medelTemp:F1} °C");

            // Skapar en variabel som kan anropar metoden räknaMedianTemp och skriver sedan ut 
            double medianTemp = manad.MedianTemp();
            Console.WriteLine($"Mediantemperaturen i maj var {medianTemp:F1}°C");


        }
    }
}
