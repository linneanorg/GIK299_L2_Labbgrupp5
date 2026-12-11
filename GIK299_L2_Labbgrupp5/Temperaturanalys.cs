using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace GIK299_L2_Labbgrupp5
{
    internal class Temperaturanalys
    {
        // Privat array som lagrar temperaturerna i maj
        private double[] _temperatur;

        // Konstruktor som tar emot temperaturarrayen och sparar den i objektet
        public Temperaturanalys(double[] temperatur)
        {
            _temperatur = temperatur;
        }

        // Skriver ut temperaturen för varje dag i maj
        public void SkriverUtVarjeDag()
        {
            // Loopar igenom alla temperaturer i arrayen
            for (int i = 0; i < _temperatur.Length; i++)
            {
                // Skriver ut datum och dagens temperatur
                Console.WriteLine($"{i + 1} maj var det {_temperatur[i]} °C");
            }

        }

        // Räknar ut medeltemperaturen för maj
        public double RaknarMedelTemp()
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

        // Hämtar högsta temperaturen och vilken dag den inträffade
        public double HamtarHogstaTemp(out int dagHogst)
        {
            // Börjar med att anta att första temperaturen är den högsta
            double hogstaTemp = _temperatur[0];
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
        public double HamtarLagstaTemp(out int dagLagst)
        {
            // Börjar med att anta att första temperaturen är den lägsta
            double lagstaTemp = _temperatur[0];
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
        public double RaknarMedianTemp()
        {
            // Skapar en ny array för att sortera temperaturerna
            double[] sorteradTemp = new double[_temperatur.Length];
            // Kopierar temperaturerna till den nya arrayen
            Array.Copy(_temperatur, sorteradTemp, _temperatur.Length);
            // Sorterar temperaturerna i storleksordning
            Array.Sort(sorteradTemp);
            // Returnerar det mittersta värdet i den sorterade arrayen
            return sorteradTemp[sorteradTemp.Length / 2];
        }

        // En metod som sorterar i stigande ordning
        public void SorterarStigande()
        {
            // Skapar en ny array för att sortera temperaturerna
            double[] sorteradTemp = new double[_temperatur.Length];
            // Kopierar temperaturerna till den nya arrayen
            Array.Copy(_temperatur, sorteradTemp, _temperatur.Length);
            // Sorterar temperaturerna i stigande ordning
            Array.Sort(sorteradTemp);
            //Loopar igenom vår sorterade array och skriver ut temperaturerna i stigande orgning
            Console.WriteLine("Temperatur i maj i stigande ordning: ");
            for (int i = 0; i < sorteradTemp.Length; i++)
            {
                Console.Write($"{sorteradTemp[i]}°C ");
            }
            Console.WriteLine();
        }

        // En metod som sorterar i fallande ordning
        public void SorterarFallande()
        {
            // Skapar en ny array för att sortera temperaturerna
            double[] sorteradTemp = new double[_temperatur.Length];
            // Kopierar temperaturerna till den nya arrayen
            Array.Copy(_temperatur, sorteradTemp, _temperatur.Length);
            // Sorterar temperaturerna i stigande ordning
            Array.Sort(sorteradTemp);
            // Vänder ordningen till fallande
            Array.Reverse(sorteradTemp);
            // Loopar igenom vår sorterade array och skriver ut temperaturerna i fallande orgning
            Console.WriteLine("Temperatur i maj i fallande ordning: ");
            for (int i = 0; i < sorteradTemp.Length; i++)
            {
                Console.Write($"{sorteradTemp[i]}°C ");
            }
            Console.WriteLine();
        }

        // En metod som filtrerar temperaturdata då temperaturen överstiger tröskelvärdet
        public void FiltrerarTemperatur(double troskelvarde)
        {
            // En for-loop som går igenom arrayen
            for (int i = 0; i < _temperatur.Length; i++)
            {
                // En if-sats med villkor som hittar temperaturen över tröskelvärdet som angetts
                if (_temperatur[i] > troskelvarde)
                {
                    Console.WriteLine($"{i + 1} maj: {_temperatur[i]} °C");
                }
            }

        }


    }
}
