using System;
using System.Collections.Generic;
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
        #region Propiedades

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
