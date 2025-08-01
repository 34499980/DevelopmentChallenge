using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevelopmentChallenge.Data.Interfaces
{
    public interface IMostrarFormas
    {
        string ObtenerLinea(int cantidad, decimal area, decimal perimetro, string idioma);
        string TraducirForma(int cantidad, string idioma);
    }
}
