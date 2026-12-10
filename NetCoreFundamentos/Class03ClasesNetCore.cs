using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Drawing;

namespace NetCoreFundamentos
{
    internal class Class03ClasesNetCore
    {
        public static void ExecClaseDateTime()
        {
            
            DateTime fecha = DateTime.Now;
            Console.WriteLine("Fecha actual: " + fecha);
            Console.WriteLine("Año: " + fecha.Year);
            Console.WriteLine("Mes: " + fecha.Month);
            Console.WriteLine("Día: " + fecha.Day);
            //METODOS DE LA CLASE DATE TIME
            fecha = fecha.AddDays(31);
            Console.WriteLine("Fecha + 31 días: " + fecha);
            Console.WriteLine("Fecha larga: " + fecha.ToLongDateString());
            //METODOS STATICOS DE LA CLASE DATE TIME
            //10/12/2026
            //TENEMOS UN METODO LLAMADO IsLeapYear QUE DEVUELVE SI UN AÑO ES BISIESTO O NO
            // fecha.IsLeapYear(2035);
            //DateTime.IsLeapYear(2035);
            //UN METODO SE LLAMA SIEMPRE DESDE LA CLASE, NO DESDE EL OBJETO
            Console.WriteLine("El año 2035 es bisiesto? " + DateTime.IsLeapYear(2035));
        }

        public static void ExecClassChar()
        {
            //todos sus métodos son static, sirven para averiguar el tipo de caracter
            char letra = 'a';
            Console.WriteLine("La letra " + letra + " es un dígito? " + char.IsDigit(letra));
            Console.WriteLine("La letra " + letra + " es una letra? " + char.IsLetter(letra));
            Console.WriteLine("La letra " + letra + " es un ´símbolo? " + char.IsSymbol(letra));
            Console.WriteLine("La letra " + letra + " es ´puntuación? " + char.IsPunctuation(letra));
        }

        public static void ExecClassString()
        {
            string texto = "Net Core Navidad";
            Console.WriteLine("El texto es: " + texto);
            Console.WriteLine("El texto en mayúsculas es: " + texto.ToUpper());
            Console.WriteLine("El texto en minúsculas es: " + texto.ToLower());
            Console.WriteLine("El texto tiene " + texto.Length + " caracteres");
            Console.WriteLine("El primer caracter del texto es: " + texto[0]);
            Console.WriteLine("El último caracter del texto es: " + texto[texto.Length - 1]);
            //METODOS DE LA CLASE STRING
            //IndexOf nos devuelve la posición de un caracter o palabra dentro de un string
            int posicion = texto.IndexOf("mundo");
            Console.WriteLine("La palabra 'mundo' está en la posición: " + posicion);
            //Substring nos devuelve una parte del string a partir de una posición y una longitud
            string subTexto = texto.Substring(5, 5);
            Console.WriteLine("El subtexto es: " + subTexto);
            //Tenemos un concepto de POO llamada sobrecarga de métodos
            //un método puede tener múltiples formas y depende de sus parámetros
            //indexOf busca un caracter y nos devuelve la posición.
            int pos = texto.IndexOf("e");
            Console.WriteLine("La letra 'e' está en la posición: " + pos);  //1
            pos = texto.IndexOf("e", 3);
            Console.WriteLine("La letra 'e' está en la posición: " + pos);  //10
        }
    }
}
