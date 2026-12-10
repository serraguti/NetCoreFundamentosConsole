using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace NetCoreFundamentos
{
    internal class Class04ReverseString
    {
        public static string ReverseString(string input)
        {
            Stopwatch krono = new Stopwatch();
            krono.Start();
            int longitud = input.Length;
            for (int i = 0; i < longitud; i++)
            {
                //recuperamos el ultimo caracter
                char letra = input[longitud - 1];
                //eliminamos el ultimo caracter del string
                input = input.Remove(longitud - 1, 1);
                //añadimos el caracter en la posicion i del bucle
                input = input.Insert(i, letra.ToString());
            }
            krono.Stop();
            Console.WriteLine("Tiempo de ejecución: " + krono.ElapsedMilliseconds + " ms");
            return input;
        }

        public static string ReverseStringBuilder(string input)
        {
            Stopwatch krono = new Stopwatch();
            StringBuilder sb = new StringBuilder(input);
            krono.Start();
            int longitud = sb.Length;
            for (int i = 0; i < longitud; i++)
            {
                //recuperamos el ultimo caracter
                char letra = sb[longitud - 1];
                //eliminamos el ultimo caracter del string
                sb = sb.Remove(longitud - 1, 1);
                //añadimos el caracter en la posicion i del bucle
                sb = sb.Insert(i, letra.ToString());
            }
            krono.Stop();
            Console.WriteLine("Tiempo de ejecución: " + krono.ElapsedMilliseconds + " ms");
            return sb.ToString();
        }
    }
}
