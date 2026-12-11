namespace GIK299_L2_Labbgrupp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
        // Vi googlade på temperatur för varje dag i maj i Falun år 2026 och tog svaret som genererades av Googles AI.
        // Vi gjorde en array för att det är ett bestämt antal element.
        int[] temperatur = { 26, 22, 16, 15, 14, 12, 14, 17, 16, 15, 12, 9, 7, 10, 15, 12, 14, 16, 17, 21, 18, 22, 23, 23, 21, 21, 15, 18, 22, 20, 23 };

        // Skapar en variabel som kan anropa metoder från klassen 
        Temperaturanalys manad = new Temperaturanalys(temperatur);
            // Skriver ut temperaturen för varje dag i maj
            manad.SkriverUtVarjeDag();

            // Skapar en variabel som kan anropar metoden räknaMedelTemp och skriver sedan ut
            int medelTemp = manad.RaknarMedelTemp();
            Console.WriteLine($"Medeltemperaturen i maj var {medelTemp:F1} °C");

            // Hämtar och skriver ut den högsta temperaturen och dagen 
            int dagHogst;
            int hogstaTemp = manad.HamtarHogstaTemp(out dagHogst);
            Console.WriteLine($"Högsta temperaturen var {hogstaTemp:F1} °C den {dagHogst} maj");

            // Hämtar och skriver ut den lägsta temperaturen och dagen
            int dagLagst;
            int lagstaTemp = manad.HamtarLagstaTemp(out dagLagst);
            Console.WriteLine($"Lägsta temperaturen var {lagstaTemp:F1} °C den {dagLagst} maj");

            // Skapar en variabel som anropar metoden räknaMedianTemp och skriver sedan ut 
            int medianTemp = manad.RaknarMedianTemp();
            Console.WriteLine($"Mediantemperaturen i maj var {medianTemp:F1}°C");

            // Skriver ut temperaturerna i stigande ordning
            manad.SorterarStigande();
            // Skriver ut temperaturerna i fallande ordning 
            manad.SorterarFallande();

            // Ber användaren om ett tröskelvärde
            Console.Write("Ange tröskelvärde: ");
            // Läser in svaret och konverterar till en int
            int troskelvarde = int.Parse(Console.ReadLine());
            // Anropar temperaturerna över angett tröskelvärde
            manad.FiltrerarTemperatur(troskelvarde);

            // Ber användaren om valt datum
            Console.WriteLine("Ange ett datum: ");
            // Läser in svaret och konverterar till en int
            int valdDag = int.Parse(Console.ReadLine());
            // Anropar vald dag + dagen innan och efter
            manad.SkriverUtValdDag(valdDag);

        }
    }
}
