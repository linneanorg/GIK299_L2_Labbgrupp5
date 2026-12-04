using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace GIK299_L2_Labbgrupp5
{
    internal class Temperaturanalys
    {
        private double[] _temperatur;


        public Temperaturanalys(double[] temperatur)
        {
            _temperatur = temperatur;
        }
        public void SkrivUtVarjeDag()
        {
            for (int i = 0; i < _temperatur.Length; i++)
            {
                Console.WriteLine($"{i + 1} maj var det {_temperatur[i]} °C");
            }

        }
    
        public double RaknaMedelTemp()
        {
            double summaMedel = 0;

            for (int i = 0; i < _temperatur.Length; i++)
            {
                summaMedel += _temperatur[i];
            }
            return summaMedel / _temperatur.Length;
        }

    }
}
