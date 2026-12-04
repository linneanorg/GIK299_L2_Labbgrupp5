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
        public void SkrivUtVarjeDag()
        {
            // Loopar igenom alla temperaturer i arrayen
            for (int i = 0; i < _temperatur.Length; i++)
            {
                // Skriver ut datum och dagens temperatur
                Console.WriteLine($"{i + 1} maj var det {_temperatur[i]} °C");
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

        // Räknar ut mediantemperaturen för maj
        public double MedianTemp()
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


    }
}
