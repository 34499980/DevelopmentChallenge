using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevelopmentChallenge.Data.Providers
{
    public class MessageProvider
    {
        private IList<MessageDto> _messagesList = new List<MessageDto>();
        public MessageProvider()
        {
            //es
            _messagesList.Add(new MessageDto() { Culture = "es", Key = "EmptyList", Translation = "<h1>Lista vacía de formas!</h1>" });
            _messagesList.Add(new MessageDto() { Culture = "es", Key = "ShapesReport", Translation = "<h1>Reporte de Formas</h1>" });
            _messagesList.Add(new MessageDto() { Culture = "es", Key = "Total", Translation = "TOTAL:<br/>" });
            _messagesList.Add(new MessageDto() { Culture = "es", Key = "Shapes", Translation = "formas" });
            _messagesList.Add(new MessageDto() { Culture = "es", Key = "Perimeter", Translation = "Perimetro " });
            _messagesList.Add(new MessageDto() { Culture = "es", Key = "Area", Translation = "Area " });
            _messagesList.Add(new MessageDto() { Culture = "es", Key = "Square", Translation = "Cuadrado" });
            _messagesList.Add(new MessageDto() { Culture = "es", Key = "Squares", Translation = "Cuadrados" });
            _messagesList.Add(new MessageDto() { Culture = "es", Key = "Circle", Translation = "Círculo" });
            _messagesList.Add(new MessageDto() { Culture = "es", Key = "Circles", Translation = "Círculos" });
            _messagesList.Add(new MessageDto() { Culture = "es", Key = "Triangle", Translation = "Triángulo" });
            _messagesList.Add(new MessageDto() { Culture = "es", Key = "Triangles", Translation = "Triángulos" });
            _messagesList.Add(new MessageDto() { Culture = "es", Key = "Trapeze", Translation = "Trapecio" });
            _messagesList.Add(new MessageDto() { Culture = "es", Key = "Trapezoids", Translation = "Trapecios" });
            _messagesList.Add(new MessageDto() { Culture = "es", Key = "UnknownShape", Translation = "Forma desconocida" });
            _messagesList.Add(new MessageDto() { Culture = "es", Key = "Line", Translation = "{0} {1} | Area {2:#.##} | Perimetro {3:#.##} <br/>" });
            _messagesList.Add(new MessageDto() { Culture = "es", Key = "NotImplement", Translation = "El tipo {0} no implementa la interfaz IFormaGeometrica." });
            //en
            _messagesList.Add(new MessageDto() { Culture = "en", Key = "EmptyList", Translation = "<h1>Empty list of shapes!</h1>" });
            _messagesList.Add(new MessageDto() { Culture = "en", Key = "ShapesReport", Translation = "<h1>Shapes report</h1>" });
            _messagesList.Add(new MessageDto() { Culture = "en", Key = "Total", Translation = "TOTAL:<br/>" });
            _messagesList.Add(new MessageDto() { Culture = "en", Key = "Shapes", Translation = "shapes" });
            _messagesList.Add(new MessageDto() { Culture = "en", Key = "Perimeter", Translation = "Perimeter " });
            _messagesList.Add(new MessageDto() { Culture = "en", Key = "Area", Translation = "Area " });
            _messagesList.Add(new MessageDto() { Culture = "en", Key = "Square", Translation = "Square" });
            _messagesList.Add(new MessageDto() { Culture = "en", Key = "Squares", Translation = "Squares" });
            _messagesList.Add(new MessageDto() { Culture = "en", Key = "Circle", Translation = "Circle" });
            _messagesList.Add(new MessageDto() { Culture = "en", Key = "Circles", Translation = "Circles" });
            _messagesList.Add(new MessageDto() { Culture = "en", Key = "Triangle", Translation = "Triangle" });
            _messagesList.Add(new MessageDto() { Culture = "en", Key = "Triangles", Translation = "Triangles" });
            _messagesList.Add(new MessageDto() { Culture = "es", Key = "Trapeze", Translation = "Trapeze" });
            _messagesList.Add(new MessageDto() { Culture = "es", Key = "Trapezoids", Translation = "Trapezoids" });
            _messagesList.Add(new MessageDto() { Culture = "en", Key = "UnknownShape", Translation = "Unknown Shape" });
            _messagesList.Add(new MessageDto() { Culture = "en", Key = "Line", Translation = "{0} {1} | Area {2:#.##} | Perimeter {3:#.##} <br/>" });
            _messagesList.Add(new MessageDto() { Culture = "en", Key = "NotImplement", Translation = "The type {0} not implement IFormaGeometrica interface." });


        }
        public string GetTranslation(string key, string culture)
        {
            Func<string, string> func = (string value) => value.ToLower();
            var message = _messagesList.FirstOrDefault(x => x.Culture.Equals(culture) && x.Key.Equals(key));
            if (message == null)
                throw new Exception("ErrTranslationNotFound");

            return message.Translation;
        }
    }
}

