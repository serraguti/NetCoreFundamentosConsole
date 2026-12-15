using NetCoreFundamentos;
using TextCopy;
using LibreriasNetCore;

Console.WriteLine("Hello, Worldooooo!");
Empleado empleado = new Empleado();
empleado.Nombre = "Becario";
empleado.Apellidos = "Net Core";
Director dire = new Director();
dire.Nombre = "Director";
dire.Apellidos = "Net Core";
Console.WriteLine(empleado.GetNombreCompleto());
Console.WriteLine("Vacaciones empleado: " + empleado.GetDiasVacaciones());
Console.WriteLine("--------------------------------");
Console.WriteLine(dire.GetNombreCompleto());
Console.WriteLine("Vacaciones director: " + dire.GetDiasVacaciones());


Console.WriteLine("Salario empleado: " + empleado.GetSalarioMinimo());
Console.WriteLine("--------------------------------");
Console.WriteLine(dire.GetNombreCompleto());
Console.WriteLine("Salario director: " + dire.GetSalarioMinimo());

List<Empleado> empleados = new List<Empleado>();
empleados.Add(new Empleado() { Nombre = "Empleado 1", Apellidos = "Apellido 1" });
empleados.Add(new Empleado() { Nombre = "Empleado 2", Apellidos = "Apellido 2" });
empleados.Add(new Empleado() { Nombre = "Empleado 3", Apellidos = "Apellido 3" });
empleados.Add(new Director() { Nombre = "Director 1", Apellidos = "Apellido 4" });

foreach (Empleado emp in empleados)
{
    Console.WriteLine(emp.GetNombreCompleto());
}


//empleado.Nombre = "Esclavo";

//Persona persona = new Persona();
//persona[0] = "Valor 1";
//persona[1] = "Valor 2";
//persona.Nombre = "Alumno";
//persona.Apellidos = "Net Core";
//persona.Edad = 26;
//persona.Genero = TipoGenero.Mujer;
//persona.Nacionalidad = Paises.Francia;
//persona.Genero = (TipoGenero)1;
//Console.WriteLine(persona.GetNombreCompleto());

//Console.WriteLine("Nombre: " + persona.Nombre);
//Console.WriteLine("Apellidos: " + persona.Apellidos);
//Console.WriteLine("Edad: " + persona.Edad);
//Console.WriteLine("Género: " + persona.Genero);

////Debemos crear primero el domicilio
////persona.Domicilio = new Direccion();

//persona.Domicilio.Calle = "Calle Falsa 123";
//persona.Domicilio.Ciudad = "Madrid";
//persona.Domicilio.CodigoPostal = 28080;
//Console.WriteLine("Domicilio: " + persona.Domicilio.Calle 
//    + ", " + persona.Domicilio.Ciudad + ", " + persona.Domicilio.CodigoPostal);

//Console.WriteLine("Introduzca un texto: ");
////string texto = Console.ReadLine();
//string texto = ClipboardService.GetText();
//string resultado = Class04ReverseString.ReverseString(texto);
//Console.WriteLine(resultado);
//Console.WriteLine(resultado);
//string resultado = Class04ReverseString.ReverseStringBuilder(texto);
//Console.WriteLine(resultado);
//TENEMOS TIPOS DE DATOS Y TODO SON CLASES
//UNA CLASE ESTA COMPUESTA POR PROPIEDADES Y METODOS.
//TENEMOS POO
//TIPOS DE DATO
//Class03ClasesNetCore.ExecClaseDateTime();
//Class03ClasesNetCore.ExecClassChar();
//Class03ClasesNetCore.ExecClassString();
//Console.WriteLine("Inicio de programa");
//Console.WriteLine("Introduzca día: ");
//int dia = int.Parse(Console.ReadLine());
//Console.WriteLine("Introduzca mes: ");
//int mes = int.Parse(Console.ReadLine());
//Console.WriteLine("Introduzca año: ");
//int anyo = int.Parse(Console.ReadLine());
//string diaSemana = Class02DiaSemana.GetDiaSemana(dia, mes, anyo);
//Console.WriteLine("El día de la semana es: " + diaSemana);
//Class01Prueba.MensajePrueba();
//Console.WriteLine("Dame tu nombre: ")
//string nombre = Console.ReadLine();
////podemos llamar a nuestro método en la clase Class01Prueba y pasarle un parametro
//string respuesta = Class01Prueba.MensajeBienvenida(nombre);
//Console.WriteLine(respuesta);
//Console.WriteLine("Dame numero 1: ");
//int num1 = int.Parse(Console.ReadLine());
//Console.WriteLine("Dame número 2: ");
//int num2 = int.Parse(Console.ReadLine());
//int suma = Class01Prueba.SumarNumeros(num1, num2);
//Console.WriteLine("La suma de los números es: " + suma);



//int numero = 0;
//string texto = "Hola miercoles";
////las conversiones son obligatorias
////numero = Convert.ToInt32(texto); //esto nos va a dar error porque no se puede convertir un texto a numero
//texto = numero.ToString(); //esto si se puede convertir un numero a texto
//float numeroDecimal = 4.5f;
//numero = (int)numeroDecimal;
//if (numero >= 0)
//{
//    Console.WriteLine("Positivo");
//}else if (numero <= 0)
//{
//    Console.WriteLine("Negativo");
//}
//else { 
//    Console.WriteLine("Cero");
//}
//for (int i = 1; i <= 10; i++)
//{
//    Console.WriteLine("Valor de i: " + i);
//}
Console.WriteLine("Fin de programa");