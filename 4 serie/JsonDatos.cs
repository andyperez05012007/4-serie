using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace _4_serie
{
    public class Datospersonales
    {
        public static void Datos()
        {
            Datos datos = new Datos()
            {
                Nombre = "Andy Emanuel Perez Mayen",
                Carne = "1790-25-24578",
                DPI = 3087918270608,
                FechaNacimiento = "19/04/2006"
            };

            string Json = JsonSerializer.Serialize(datos, new JsonSerializerOptions { WriteIndented = true });
            string Ruta = @"C:\Users\Office\source\repos\4 serie\4 serie\Datos.json";
            File.WriteAllText(Ruta, Json);
        }
    }
}
