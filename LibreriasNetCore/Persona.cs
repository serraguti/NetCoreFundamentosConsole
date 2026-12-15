using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace LibreriasNetCore
{
    public enum TipoGenero
    {
        Hombre = 0,
        Mujer = 1,
        Otro = 2
    }

    public enum Paises { España, Francia, Alemania, Italia, Portugal}

    public class Persona
    {
        public Persona()
        {
            Debug.WriteLine("Constructor de la clase Persona vacio");
            this._Descripciones = new List<string>();
            //this.Domicilio = new Direccion();
            //this.Domicilio = new Direccion("Calle Falsa 123", "Madrid", 28080); 
            //this.Domicilio = new Direccion("Calle Falsa 123", "Madrid");
        }

        //public Persona(string nombre, string apellidos)
        //{
        //    Debug.WriteLine("Constructor Persona con nombre y apellidos");
        //    this.Nombre = nombre;
        //    this.Apellidos = apellidos;
        //}

        #region Propiedades

        //private string _DescriptionThis;

        //public string this[int index]
        //{
        //    get {
        //        return this._DescriptionThis;
        //    }
        //    set {
        //        Random random = new Random();
        //        int dato = random.Next(1, 500);
        //        this._DescriptionThis = "Descripción " + dato;
        //    }
        //}

        private List<string> _Descripciones;

        public string this[int index]
        {
            get
            {
                return this._Descripciones[index];
            }
            set
            {
                Random random = new Random();
                int dato = random.Next(1, 500);
                this._Descripciones.Add("Descripción " + dato);
            }
        }

        public Direccion Domicilio { get; set; }
        public Direccion DomicilioVacaciones { get; set; }

        private TipoGenero _Genero;

        public TipoGenero Genero
        {
            get { return this._Genero; }
            set
            {
                if (value != TipoGenero.Hombre
                    && value != TipoGenero.Mujer
                    && value != TipoGenero.Otro)
                {
                    throw new Exception("El valor del género no es válido");
                }
                else
                {
                    this._Genero = value;
                }
            }
        }

        public Paises Nacionalidad { get; set; }

        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        //Necesitamos una variable del mismo tipo que la propiedad
        //dicha variable siempre será privada
        private int _Edad;

        public int Edad
        {
            get
            {
                return this._Edad;
            }
            set
            {
                if (value < 0)
                {
                    throw new Exception("La edad no puede ser negativa");
                }
                else
                {
                    this._Edad = value;
                }
            }
        }

        #endregion

        #region Métodos

        public string GetNombreCompleto()
        {
            return this.Nombre + " " + this.Apellidos;
        }

        //La forma no se puede repetir
        public string GetNombreCompleto(bool orden)
        {
            return this.Apellidos + ", " + this.Nombre;
        }

        public string GetNombreCompleto(int numero)
        {
            return (this.Nombre + " " + this.Apellidos).ToUpper();
        }

        public void GetNombreCompleto(int num1, int num2)
        {
            
        }
        #endregion
    }
}
