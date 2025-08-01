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
    public class Circulo : Forma
    {
        private readonly decimal _lado;
        public int _count;
        public Circulo()
        {

        }
        public Circulo(decimal lado)
        {
            _lado = lado;
        }

        public override decimal CalcularArea()
        {
            return (decimal)Math.PI * (_lado / 2) * (_lado / 2);
        }

        public override decimal CalcularPerimetro()
        {
           return (decimal)Math.PI * _lado;
        }

     
    }
}
