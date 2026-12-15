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
            //CAPTURAMOS LAS VACACIONES DE UN EMPLEADO
            int vacasempleado = base.GetDiasVacaciones();
            Debug.WriteLine("Vacaciones Director");
            return vacasempleado + 8;
        }

        public Director() 
        {
            Debug.WriteLine("Constructor Director vacío");
            this.SalarioMinimo += 200;
        }
    }
}
