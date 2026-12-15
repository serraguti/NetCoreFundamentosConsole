using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace LibreriasNetCore
{
    public class Director: Empleado
    {
        //SOBRESCRIBIMOS EL METODO DE VACACIONES
        public new int GetDiasVacaciones()
        {
            Debug.WriteLine("Vacaciones Director");
            return 30;
        }

        public Director() 
        {
            Debug.WriteLine("Constructor Director vacío");
            this.SalarioMinimo += 200;
        }
    }
}
