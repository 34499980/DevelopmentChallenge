using DevelopmentChallenge.Data.Interfaces;
using DevelopmentChallenge.Data.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevelopmentChallenge.Data.Classes.FormasImpresion
{
    public class TrapecioImpresion: IMostrarFormas
    {
        public  int cantidad;
        public  decimal area;
        public  decimal perimetro;
     
        public TrapecioImpresion()
        {

        }
     
        public  string ObtenerLinea(string idioma)
        {
            MessageProvider message = new MessageProvider();
            var linea = message.GetTranslation("Line", idioma);
            return String.Format(linea, cantidad, TraducirForma(cantidad, idioma), area, perimetro);
        }

        public  string TraducirForma(int cantidad, string idioma)
        {
            var message = new MessageProvider();
            return message.GetTranslation(cantidad > 1 ? "Trapezoids" : "Trapeze", idioma);
        }

    }
}
