namespace GIK299_L2_Labbgrupp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Vi gjorde en array för att det är ett bestämt antal element.
            int[] temperatur = { 26, 22, 16, 15, 14, 12, 14, 17, 16, 15, 12, 9, 7, 10, 15, 12, 14, 16, 17, 21, 18, 22, 23, 23, 21, 21, 15, 18, 22, 20, 23 };
            
            // Deklarerar en variabel
            bool korProgram = true;

            // Välkomstmeddelande
            Console.WriteLine("--------------------------------- Välkommen till programmet Disas temperaturanalys ---------------------------------");
            Console.WriteLine();

            // En while-loop som håller igång programmet
            while (korProgram)
            {
                // Meny
                Console.WriteLine("\t\t\t\t\t---------- HUVUDMENY ----------");
                Console.WriteLine("");
            


            // Skapar en variabel som kan anropa metoder från klassen 
            Temperaturanalys manad = new Temperaturanalys(temperatur);
            // Skriver ut temperaturen för varje dag i maj
            manad.SkrivUtVarjeDag();

            // Skapar en variabel som kan anropar metoden räknaMedelTemp och skriver sedan ut
            int medelTemp = manad.RaknaMedelTemp();
            Console.WriteLine($"Medeltemperaturen i maj var {medelTemp:F1} °C");

            // Hämtar och skriver ut den högsta temperaturen och dagen 
            int dagHogst;
            int hogstaTemp = manad.HamtaHogstaTemp(out dagHogst);
            Console.WriteLine($"Högsta temperaturen var {hogstaTemp:F1} °C den {dagHogst} maj");

            // Hämtar och skriver ut den lägsta temperaturen och dagen
            int dagLagst;
            int lagstaTemp = manad.HamtaLagstaTemp(out dagLagst);
            Console.WriteLine($"Lägsta temperaturen var {lagstaTemp:F1} °C den {dagLagst} maj");

            // Skapar en variabel som anropar metoden räknaMedianTemp och skriver sedan ut 
            int medianTemp = manad.RaknaMedianTemp();
            Console.WriteLine($"Mediantemperaturen i maj var {medianTemp:F1}°C");

            // Skriver ut temperaturerna i stigande ordning
            manad.SorteraStigande();
            // Skriver ut temperaturerna i fallande ordning 
            manad.SorteraFallande();

            // Ber användaren om ett tröskelvärde
            Console.Write("Ange tröskelvärde: ");
            // Läser in svaret och konverterar till en int
            int troskelvarde = int.Parse(Console.ReadLine());
            // Anropar temperaturerna över angett tröskelvärde
            manad.FiltreraTemperatur(troskelvarde);

            // Ber användaren om valt datum
            Console.Write("Ange ett datum: ");
            // Läser in svaret och konverterar till en int
            int valdDag = int.Parse(Console.ReadLine());
            // Anropar vald dag + dagen innan och efter
            manad.SkrivUtValdDag(valdDag);

            // Skapar en variabel som anropar metoden och skriver ut vanligaste förekommande temperaturen i maj
            int vanligasteTemp = manad.HamtaVanligasteTemp();
            Console.WriteLine($"Den vanligaste förekommande temperaturen i maj var {vanligasteTemp}°C");

            }

        }
    }
}
