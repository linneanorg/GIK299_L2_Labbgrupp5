using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace GIK299_L2_Labbgrupp5
{
    internal class Temperaturanalys
    {
        // Vi googlade på temperatur för varje dag i maj i Falun år 2026 och tog svaret som genererades av Googles AI.
        // Vi gjorde en array för att det var bestämt antal element.
        private int[] temperatur = { 26, 22, 16, 15, 14, 12, 14, 17, 16, 15, 12, 9, 7, 10, 15, 12, 14, 16, 17, 21, 18, 22, 23, 23, 21, 21, 15, 18, 22, 20, 23 };

        public void SkrivUtVarjeDag()
        {
            for (int i = 0; i < 31; i++)
            {
                Console.WriteLine($"{i + 1} maj var det {temperatur[i]} °C");
            }

        }

        public double RaknaMedelTemp()
        {

        }

    }
}
