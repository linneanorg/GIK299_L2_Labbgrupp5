using System.ComponentModel.Design;
using System.Threading.Tasks.Dataflow;

namespace GIK299_L2_Labbgrupp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Vi gjorde en array för att det är ett bestämt antal element.
            int[] temperatur = { 26, 22, 16, 15, 14, 12, 14, 17, 16, 15, 12, 9, 7, 10, 15, 12, 14, 16, 17, 21, 18, 22, 23, 23, 21, 21, 15, 18, 22, 20, 23 };

            
            // Skapar en variabel som kan anropa metoder från klassen 
            Temperaturanalys manad = new Temperaturanalys(temperatur);
            // Deklarerar en variabel
            bool korProgram = true;

            // Välkomstmeddelande
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("--------------------------------- Välkommen till programmet Disas temperaturanalys ---------------------------------");
            Console.ResetColor();
            Console.WriteLine();

            // En while-loop som håller igång programmet
            while (korProgram)
            {
                // Meny
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine("\t\t\t\t\t---------- HUVUDMENY ----------");
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("1. Lista över temperaturdata i maj");
                Console.WriteLine("2. Medeltemperaturen i maj");
                Console.WriteLine("3. Den dag i maj med högst temperatur och grader");
                Console.WriteLine("4. Den dag i maj med lägst temperatur och grader");
                Console.WriteLine("5. Mediantemperatur i maj");
                Console.WriteLine("6. Temperaturer i stigande ordning");
                Console.WriteLine("7. Temperaturer i fallande ordning");
                Console.WriteLine("8. Filtrera temperaturdata utefter angivet tröskelvärde");
                Console.WriteLine("9. Få vald dags temperatur samt dagen före och efter");
                Console.WriteLine("10. Vanligast förekommande temperaturen i maj");
                Console.WriteLine("0. Avsluta");
                Console.WriteLine();
                Console.Write("Välj ett alternativ: ");
                // Deklarerar en variabel och lägger i valet i den
                string menyVal = Console.ReadLine();
                Console.WriteLine();

                // Om användarens input går att omvandla till ett menyval sparas det i variabeln val.
                // Finns ävan vädet med i enum körs if-satsen
                if (Enum.TryParse(menyVal, out Meny val) && Enum.IsDefined(val))
                {
                    // En switch-sats som kontrollerar menyvalet
                    switch (val)
                    {
                        case Meny.ListaVarjeDag:
                            // Skriver ut temperaturen för varje dag i maj
                            manad.SkrivUtVarjeDag();
                            break;

                        case Meny.Medeltemp:
                            // Skapar en variabel som kan anropar metoden räknaMedelTemp och skriver sedan ut
                            int medelTemp = manad.RaknaMedelTemp();
                            Console.WriteLine($"Medeltemperaturen i maj var {medelTemp:F1} °C");
                            break;

                        case Meny.HogstTemp:
                            // Hämtar och skriver ut den högsta temperaturen och dagen 
                            int dagHogst;
                            int hogstaTemp = manad.HamtaHogstaTemp(out dagHogst);
                            Console.WriteLine($"Högsta temperaturen var {hogstaTemp:F1} °C den {dagHogst} maj");
                            break;

                        case Meny.LagstTemp:
                            // Hämtar och skriver ut den lägsta temperaturen och dagen
                            int dagLagst;
                            int lagstaTemp = manad.HamtaLagstaTemp(out dagLagst);
                            Console.WriteLine($"Lägsta temperaturen var {lagstaTemp:F1} °C den {dagLagst} maj");
                            break;

                        case Meny.MedianTemp:
                            // Skapar en variabel som anropar metoden räknaMedianTemp och skriver sedan ut 
                            int medianTemp = manad.RaknaMedianTemp();
                            Console.WriteLine($"Mediantemperaturen i maj var {medianTemp:F1}°C");
                            break;

                        case Meny.SorteraStigande:
                            // Skriver ut temperaturerna i stigande ordning
                            manad.SorteraStigande();
                            break;

                        case Meny.SorteraFallande:
                            // Skriver ut temperaturerna i fallande ordning 
                            manad.SorteraFallande();
                            break;

                        case Meny.Troskelvarde:
                            // Ber användaren om ett tröskelvärde
                            Console.Write("Ange tröskelvärde: ");
                            // Läser in svaret och konverterar till en int
                            int troskelvarde = int.Parse(Console.ReadLine());
                            // Anropar temperaturerna över angett tröskelvärde
                            manad.FiltreraTemperatur(troskelvarde);
                            break;

                        case Meny.ValdDag:
                            // Ber användaren om valt datum
                            Console.Write("Ange ett datum: ");
                            // Läser in svaret och konverterar till en int
                            int valdDag = int.Parse(Console.ReadLine());
                            // Anropar vald dag + dagen innan och efter
                            manad.SkrivUtValdDag(valdDag);
                            break;

                        case Meny.VanligastTemp:
                            // Skapar en variabel som anropar metoden och skriver ut vanligaste förekommande temperaturen i maj
                            int vanligasteTemp = manad.HamtaVanligasteTemp();
                            Console.WriteLine($"Den vanligaste förekommande temperaturen i maj var {vanligasteTemp}°C");
                            break;

                        case Meny.Avsluta:
                            // Avslutningsmeddelande
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.WriteLine("\tTack för att du använde vårt program Disas temperaturanalys :)");
                            Console.ResetColor();
                            Console.WriteLine("\tHej då!");
                            korProgram = false;
                            break;

                    }
                }
                // Om användaren skriver något utöver våra val kommer felmeddelande
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Ogiltigt val. Försök igen!");
                    Console.ResetColor();
                }

            }

        }
    }

}