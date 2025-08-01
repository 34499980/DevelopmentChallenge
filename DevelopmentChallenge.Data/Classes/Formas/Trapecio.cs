using DevelopmentChallenge.Data.Classes;
using DevelopmentChallenge.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevelopmentChallenge.Data.Formas
{
    public class Trapecio : Forma
    {
        private readonly decimal _ladoMayor;
        private readonly decimal _ladoMenor;
        private readonly decimal _altura;
        public Trapecio()
        {

        }
        public Trapecio(decimal ladoMayor, decimal ladoMenor, decimal altura)
        {
            _altura = altura;
            _ladoMayor = ladoMayor;
            _ladoMenor = ladoMenor;
        }

        public override decimal CalcularArea()
        {
            return (_ladoMayor + _ladoMenor) * _altura / 2;
        }

        public override decimal CalcularPerimetro()
        {
            return _ladoMayor + _ladoMenor + _altura * 2;
        }
    }
}
