using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace GIK299_L2_Labbgrupp5
{
    internal class Temperaturanalys
    {
        // Privat fält som lagrar temperaturvärden för maj
        private int[] _temperatur;

        // Konstruktor som tar emot temperaturarrayen och sparar den i objektet
        public Temperaturanalys(int[] temperatur)
        {
            _temperatur = temperatur;
        }

        // Metod som skapar en array med datumen 1-31
        private int[] SkapaDatum()
        {
            int[] datum = new int[_temperatur.Length];
            for (int i = 0; i < datum.Length; i++)
            {
                datum[i] = i + 1;
            }
            return datum;
        }

        // Skriver ut temperaturen för varje dag i maj
        public void SkrivUtVarjeDag()
        {
            // Loopar igenom alla temperaturer i arrayen
            for (int i = 0; i < _temperatur.Length; i++)
            {
                // Skriver ut datum och dagens temperatur
                Console.WriteLine($"\t{i + 1} maj var det {_temperatur[i]} °C");
            }

        }

        // Räknar ut medeltemperaturen för maj
        public double RaknaMedelTemp()
        {
            // Variabel som håller summan av alla temperaturer
            double summaMedelTemp = 0;

            // Loopar igenom arrayen
            for (int i = 0; i < _temperatur.Length; i++)
            {
                // Lägger till varje temperatur i summan
                summaMedelTemp += _temperatur[i];
            }
            // Returnerar summan delad med antalet temperaturer
            return summaMedelTemp / _temperatur.Length;
        }

        // Hämtar och skriver ut den högsta temperaturen och vilka dagar den inträffade
        public void HamtaHogstaTemp()
        {
            // Börjar med att anta att första temperaturen är den högsta
            int hogstaTemp = _temperatur[0];

            // Går igenom arrayen för att hitta den högsta temperaturen
            for (int i = 1; i < _temperatur.Length; i++)
            {
                if (_temperatur[i] > hogstaTemp)
                {
                    hogstaTemp = _temperatur[i];
                }
            }

            // Skriver ut den högsta temperturen
            Console.WriteLine($"\tHögsta temperaturen var {hogstaTemp} °C följande dagar:");

            // Går igenom arrayen igen för att hitta alla dagar med den höggsta temperaturen
            for (int i = 0; i < _temperatur.Length; i++)
            {
                if (_temperatur[i] == hogstaTemp)
                {
                    Console.WriteLine($"\t{i + 1} maj");
                }
            }
        }

        // Hämtar och skriver ut den lägsta temperaturen och vilka dagar den inträffade
        public void HamtaLagstaTemp()
        {
            // Börjar med att anta att första temperaturen är den lägsta
            int lagstaTemp = _temperatur[0];

            // Går igenom arrayen för att hitta den lägsta temperaturen
            for (int i = 1; i < _temperatur.Length; i++)
            {
                if (_temperatur[i] < lagstaTemp)
                {
                    lagstaTemp = _temperatur[i];
                }
            }

            // Skriver ut den lägsta temperturen
            Console.WriteLine($"\tLägsta temperaturen var {lagstaTemp} °C följande dagar:");
            
            // Går igenom arrayen igen för att hitta alla dagar med den lägsta temperaturen
            for (int i = 0; i < _temperatur.Length; i++)
            {
                if (_temperatur[i] == lagstaTemp)
                {
                    Console.WriteLine($"\t{i + 1} maj");
                }
            }
        }

        // Räknar ut mediantemperaturen för maj
        public int RaknaMedianTemp()
        {
            // Skapar en ny array för att sortera temperaturerna
            int[] sorteradTemp = new int[_temperatur.Length];
            // Kopierar temperaturerna till den nya arrayen
            Array.Copy(_temperatur, sorteradTemp, _temperatur.Length);
            // Sorterar temperaturerna i storleksordning
            Array.Sort(sorteradTemp);
            // Returnerar det mittersta värdet i den sorterade arrayen
            return sorteradTemp[sorteradTemp.Length / 2];
        }

        // En metod som sorterar i stigande ordning
        public void SorteraStigande()
        {
            // Skapar en ny array för att sortera temperaturerna
            int[] sorteradTemp = new int[_temperatur.Length];
            // Kopierar temperaturerna till den nya arrayen
            Array.Copy(_temperatur, sorteradTemp, _temperatur.Length);
            // Anropar SkaparDatum
            int[] datum = SkapaDatum();
            // Sorterar temperaturerna och datumen i stigande ordning
            Array.Sort(sorteradTemp, datum);
            //Loopar igenom vår sorterade array och skriver ut temperaturerna och datumen
            Console.WriteLine("\tTemperatur i maj i stigande ordning: ");
            for (int i = 0; i < sorteradTemp.Length; i++)
            {
                Console.WriteLine($"\t{datum[i]} maj: {sorteradTemp[i]}°C ");
            }
            Console.WriteLine();
        }

        // En metod som sorterar i fallande ordning
        public void SorteraFallande()
        {
            // Skapar en ny array för att sortera temperaturerna
            int[] sorteradTemp = new int[_temperatur.Length];
            // Kopierar temperaturerna till den nya arrayen
            Array.Copy(_temperatur, sorteradTemp, _temperatur.Length);
            // Anropar SkaparDatum
            int[] datum = SkapaDatum();
            // Sorterar temperaturerna och datumen i fallande ordning 
            Array.Sort(sorteradTemp, datum);
            Array.Reverse(sorteradTemp);
            Array.Reverse(datum);
            //Loopar igenom vår sorterade array och skriver ut temperaturerna och datumen
            Console.WriteLine("\tTemperatur i maj i fallande ordning: ");
            for (int i = 0; i < sorteradTemp.Length; i++)
            {
                Console.WriteLine($"\t{datum[i]} maj: {sorteradTemp[i]}°C ");
            }
            Console.WriteLine();
        }

        // En metod som filtrerar temperaturdata då temperaturen överstiger tröskelvärdet
        public void FiltreraTemperatur(int troskelvarde)
        {
            Console.WriteLine();
            // En for-loop som går igenom arrayen
            for (int i = 0; i < _temperatur.Length; i++)
            {
                // En if-sats med villkor som hittar temperaturen över tröskelvärdet som angetts
                if (_temperatur[i] > troskelvarde)
                {
                    Console.WriteLine($"\t{i + 1} maj: {_temperatur[i]} °C");
                }
            }

        }

        // En metod som skriver ut vald dag plus dagen innan och efter
        public void SkrivUtValdDag(int valdDag)
        {
            // Kontrollerar om användaren skriver ett datum som finns i maj
            if (valdDag >= 1 && valdDag <= _temperatur.Length)
            {
                // Omvandlar datumet till rätt index i arrayen
                int indexTemp = valdDag - 1;
                // Utskrift om användaren skriver 1 
                if (valdDag == 1)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine();
                    Console.WriteLine("\tDet finns ingen dag innan.");
                    Console.ResetColor();
                    Console.WriteLine($"\t{valdDag} maj {_temperatur[indexTemp]} °C");
                    Console.WriteLine($"\t{valdDag + 1} maj: {_temperatur[indexTemp + 1]} °C");
                }
                // Utskrift om användaren skriver 2-30
                else if (valdDag > 1 && valdDag < 31)
                {
                    Console.WriteLine();
                    Console.WriteLine($"\t{valdDag - 1} maj: {_temperatur[indexTemp - 1]} °C");
                    Console.WriteLine($"\t{valdDag} maj {_temperatur[indexTemp]} °C");
                    Console.WriteLine($"\t{valdDag + 1} maj: {_temperatur[indexTemp + 1]} °C");
                }
                // Utkrift om användaren skriver 31
                else if (valdDag == 31)
                {
                    Console.WriteLine();
                    Console.WriteLine($"\t{valdDag - 1} maj: {_temperatur[indexTemp - 1]} °C");
                    Console.WriteLine($"\t{valdDag} maj {_temperatur[indexTemp]} °C");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\tDet finns ingen dag efter.");
                    Console.ResetColor();
                }
            }
        }

        // En metod som hittar och skriver ut den vanligaste temperaturen i maj
        public void HamtaVanligasteTemp()
        {
            // En variabel som håller reda på den vanligaste temperaturen
            int mestForekommande = 0;

            // En loop som går igenom alla temperaturer
            for (int i = 0; i < _temperatur.Length; i++)
            {
                // Räknar hur många gånger temperaturen förekommer
                int antal = 0;
                
                for (int jamfor = 0; jamfor < _temperatur.Length; jamfor++)
                {
                    // Jämför två temperaturer
                    if (_temperatur[i] == _temperatur[jamfor])
                    {
                        antal++;
                    }
                }
                // Om antal från loopen är större än antal i mestForekommande ersätts det
                if (antal > mestForekommande)
                {
                    mestForekommande = antal;
                }
            }

            // Kontrollerar om alla temperaturer är unika
            if (mestForekommande == 1)
            {
                Console.WriteLine("\tDet finns ingen vanligast förekommande temperatur, alla dagar har olika temperaturer!");
            }
            else
            {
                Console.WriteLine($"\tDen vanligaste temperaturen förekommer {mestForekommande} gånger:");

                // Går igenom temperaturerna igen för att hitta alla med högst antal lika temperaturer
                for (int i = 0; i < _temperatur.Length; i++)
                {
                    int antal = 0;

                    for (int jamfor = 0; jamfor < _temperatur.Length; jamfor++)
                    {
                        if (_temperatur[i] == _temperatur[jamfor])
                        {
                            antal++;
                        }
                    }

                    // Kontrollerar om temperaturen förekommer lika många gånger som högsta antalet
                    if (antal == mestForekommande)
                    {
                        // Kontrollerar att temperaturen inte redan skrivits ut
                        bool tempUtskriven = false;

                        for (int jamfor = 0; jamfor < i; jamfor++)
                        {
                            if (_temperatur[i] == _temperatur[jamfor])
                            {
                                tempUtskriven = true;
                            }
                        }

                        if (!tempUtskriven)
                        {
                            Console.WriteLine($"\t{_temperatur[i]} °C");
                        }
                    }
                }
            }
        }


    }
}
