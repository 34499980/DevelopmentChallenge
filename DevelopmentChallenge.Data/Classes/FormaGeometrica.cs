/******************************************************************************************************************/
/******* ¿Qué pasa si debemos soportar un nuevo idioma para los reportes, o agregar más formas geométricas? *******/
/******************************************************************************************************************/

/*
 * TODO: 
 * Refactorizar la clase para respetar principios de la programación orientada a objetos.
 * Implementar la forma Trapecio/Rectangulo. 
 * Agregar el idioma Italiano (o el deseado) al reporte.
 * Se agradece la inclusión de nuevos tests unitarios para validar el comportamiento de la nueva funcionalidad agregada (los tests deben pasar correctamente al entregar la solución, incluso los actuales.)
 * Una vez finalizado, hay que subir el código a un repo GIT y ofrecernos la URL para que podamos utilizar la nueva versión :).
 */

using DevelopmentChallenge.Data.Classes.FormasImpresion;
using DevelopmentChallenge.Data.Formas;
using DevelopmentChallenge.Data.Interfaces;
using DevelopmentChallenge.Data.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DevelopmentChallenge.Data.Classes
{
    public abstract class FormaGeometrica
    {
        #region Formas

        public const int Cuadrado = 1;
        public const int TrianguloEquilatero = 2;
        public const int Circulo = 3;
        public const int Trapecio = 4;

        #endregion

        #region Idiomas

        public const int Castellano = 1;
        public const int Ingles = 2;

        #endregion

        private readonly decimal _lado;

       

        public FormaGeometrica(int tipo, decimal ancho)
        {
            _lado = ancho;
        }

        public static string Imprimir(List<Forma> formas, string idioma)
        {
            var sb = new StringBuilder();
            MessageProvider message = new MessageProvider();

            if (!formas.Any())
            {
               sb.Append(message.GetTranslation("EmptyList", idioma));
               
            }
            else
            {
                var cuadradoImpresion = new CuadradoImpresion();
                var circuloImpresion = new CirculoImpresion();
                var trianguloEquilateroImpresion = new TrianguloEquilateroImpresion();
                var trapecioImpresion = new TrapecioImpresion();

                sb.Append(message.GetTranslation("ShapesReport", idioma));   

                for (var i = 0; i < formas.Count; i++)
                {                     
                    if (formas[i].GetType().Name == Constants.FormasNames.Cuadrado.ToString())
                    {
                        cuadradoImpresion.cantidad++;
                        cuadradoImpresion.area += formas[i].CalcularArea();
                        cuadradoImpresion.perimetro += formas[i].CalcularPerimetro();
                    }
                    if (formas[i].GetType().Name == Constants.FormasNames.Circulo.ToString())
                    {
                        circuloImpresion.cantidad++;
                        circuloImpresion.area += formas[i].CalcularArea();
                        circuloImpresion.perimetro += formas[i].CalcularPerimetro();
                    }
                    if (formas[i].GetType().Name == Constants.FormasNames.TrianguloEquilatero.ToString())
                    {
                        trianguloEquilateroImpresion.cantidad++;
                        trianguloEquilateroImpresion.area += formas[i].CalcularArea();
                        trianguloEquilateroImpresion.perimetro += formas[i].CalcularPerimetro();
                    }
                    if (formas[i].GetType().Name == Constants.FormasNames.Trapecio.ToString())
                    {
                        trapecioImpresion.cantidad++;
                        trapecioImpresion.area += formas[i].CalcularArea();
                        trapecioImpresion.perimetro += formas[i].CalcularPerimetro();
                    }
                }
                if (cuadradoImpresion.cantidad > 0) sb.Append(cuadradoImpresion.ObtenerLinea(idioma));
                if (circuloImpresion.cantidad > 0) sb.Append(circuloImpresion.ObtenerLinea(idioma));
                if (trianguloEquilateroImpresion.cantidad > 0) sb.Append(trianguloEquilateroImpresion.ObtenerLinea(idioma));
                if (trapecioImpresion.cantidad > 0) sb.Append(trapecioImpresion.ObtenerLinea(idioma));

                // FOOTER
                sb.Append(message.GetTranslation("Total", idioma));
                sb.Append(cuadradoImpresion.cantidad + circuloImpresion.cantidad + trianguloEquilateroImpresion.cantidad + trapecioImpresion.cantidad + " " + message.GetTranslation("Shapes", idioma) + " ");
                sb.Append(message.GetTranslation("Perimeter", idioma) + (cuadradoImpresion.perimetro + trianguloEquilateroImpresion.perimetro + circuloImpresion.perimetro + trapecioImpresion.perimetro).ToString("#.##") + " ");
                sb.Append(message.GetTranslation("Area", idioma) + (cuadradoImpresion.area + circuloImpresion.area + trianguloEquilateroImpresion.area + trapecioImpresion.area).ToString("#.##"));

            }

           

            return sb.ToString();
        }           

      
    }
}
