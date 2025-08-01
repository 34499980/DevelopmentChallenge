using DevelopmentChallenge.Data.Classes;
using DevelopmentChallenge.Data.Interfaces;
using DevelopmentChallenge.Data.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevelopmentChallenge.Data.Formas
{
    public class Cuadrado : Forma
    {
        private decimal _lado;
        public Cuadrado()
        {

        }
        public Cuadrado(decimal lado)
        {
            _lado = lado;
        }
        public override decimal CalcularArea()
        {
            return _lado * _lado;
        }

        public override decimal CalcularPerimetro()
        {
            return _lado * 4;

        }
        public override void SetLado(decimal lado)
        {
            _lado = lado;
        }


    }
}
