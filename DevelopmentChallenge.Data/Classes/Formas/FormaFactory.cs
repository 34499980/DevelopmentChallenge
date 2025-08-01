using DevelopmentChallenge.Data.Interfaces;
using DevelopmentChallenge.Data.Providers;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevelopmentChallenge.Data.Formas
{
    public static class FormaFactory
    {
        public static Forma CrearForma(string typeName, string idioma)
        {
            MessageProvider message = new MessageProvider();
            Type type = Type.GetType(typeName);
            if (type == null) throw new ArgumentNullException(message.GetTranslation("UnknownShape", idioma));

            object instance = Activator.CreateInstance(type);

            return (Forma)instance;

        }
    }
}
