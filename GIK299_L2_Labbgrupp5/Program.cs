namespace GIK299_L2_Labbgrupp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
                    // Vi googlade på temperatur för varje dag i maj i Falun år 2026 och tog svaret som genererades av Googles AI.
                    // Vi gjorde en array för att det var bestämt antal element.
        double[] temperatur = { 26, 22, 16, 15, 14, 12, 14, 17, 16, 15, 12, 9, 7, 10, 15, 12, 14, 16, 17, 21, 18, 22, 23, 23, 21, 21, 15, 18, 22, 20, 23 };

        Temperaturanalys manad = new Temperaturanalys(temperatur);
            manad.SkrivUtVarjeDag();

            double medelTemp = Temperaturanalys.RaknaMedelTemp();

            Console.WriteLine($"Medeltemperaturen i maj var {medelTemp:F1} °C");
        }
    }
}
