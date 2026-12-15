using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace GIK299_L2_Labbgrupp5
{
    internal class Temperaturanalys
    {
        // Privat array som lagrar temperaturerna i maj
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
        public int RaknaMedelTemp()
        {
            // Variabel som håller summan av alla temperaturer
            int summaMedelTemp = 0;

            // Loopar igenom arrayen
            for (int i = 0; i < _temperatur.Length; i++)
            {
                // Lägger till varje temperatur i summan
                summaMedelTemp += _temperatur[i];
            }
            // Returnerar summan delad med antalet temperaturer
            return summaMedelTemp / _temperatur.Length;
        }

        // Hämtar högsta temperaturen och vilken dag den inträffade
        public int HamtaHogstaTemp(out int dagHogst)
        {
            // Börjar med att anta att första temperaturen är den högsta
            int hogstaTemp = _temperatur[0];
            // Första temperaturen motsvarar dag 1
            dagHogst = 1;

            // Går igenom resten av temperaturerna
            for (int i = 1; i < _temperatur.Length; i++)
            {
                // Kontrollerar om den aktuella temperaturen är högre än den sparade högsta temperaturen
                if (_temperatur[i] > hogstaTemp)
                {
                    // Uppdaterar högsta temperaturen om ett högre värde hittats
                    hogstaTemp = _temperatur[i];
                    // Sparar vilken dag temperaturen inträffade
                    dagHogst = 1 + 1;
                }
            }
            //Returnerar den högsta temperaturen
            return hogstaTemp;
        }

        // Hämtar lägsta temperaturen och vilken dag den inträffade
        public int HamtaLagstaTemp(out int dagLagst)
        {
            // Börjar med att anta att första temperaturen är den lägsta
            int lagstaTemp = _temperatur[0];
            // Första temperaturen motsvarar dag 1
            dagLagst = 1;

            // Går igenom resten av temperaturerna
            for (int i = 1; i < _temperatur.Length; i++)
            {
                // Kontrollerar om den aktuella temperaturen är lägre än den sparade högsta temperaturen
                if (_temperatur[i] < lagstaTemp)
                {
                    // Uppdaterar lägsta temperaturen om ett lägre värde hittats
                    lagstaTemp = _temperatur[i];
                    // Sparar vilken dag temperaturen inträffade
                    dagLagst = i + 1;
                }
            }
            //Returnerar den lägsta temperaturen
            return lagstaTemp;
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
            // Felmeddelande om användaren skriver något utanför ramen
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("Ogiltigt datum, försök igen!");
                Console.ResetColor();
            }
        }

        // En metod som får fram den vanligaste förekommande temperaturen i maj
        public int HamtaVanligasteTemp()
        {
            // Skapar två variabler
            int vanligasteTemp = _temperatur[0];
            int mestForekommande = 0;
            // Väljer vilken temperatur vi ska undersöka i arrayen
            for (int i = 0; i < _temperatur.Length; i++)
            {
                // Deklarerar en variabel som antar värdet 0
                int antal = 0;
                // Räknar mest förekommande temperaturer i arrayen
                for (int jamfor = 0; jamfor < _temperatur.Length; jamfor++)
                {
                    // Jämför två temperaturer
                    if (_temperatur[i] == _temperatur[jamfor])
                    {
                        antal++;
                    }
                }
                // Om antal från loopen är större än antal i mestForekommande ersätts det med nya värden
                if (antal > mestForekommande)
                {
                    mestForekommande = antal;
                    vanligasteTemp = _temperatur[i];
                }
            }
            // Returnerar den vanligaste temperaturen i maj
            return vanligasteTemp;
        }


    }
}
