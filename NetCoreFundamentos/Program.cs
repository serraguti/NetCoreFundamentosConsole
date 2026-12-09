using NetCoreFundamentos;

Console.WriteLine("Hello, Worldooooo!");
//TENEMOS TIPOS DE DATOS Y TODO SON CLASES
//UNA CLASE ESTA COMPUESTA POR PROPIEDADES Y METODOS.
//TENEMOS POO
//TIPOS DE DATO
Console.WriteLine("Inicio de programa");
Console.WriteLine("Introduzca día: ");
int dia = int.Parse(Console.ReadLine());
Console.WriteLine("Introduzca mes: ");
int mes = int.Parse(Console.ReadLine());
Console.WriteLine("Introduzca año: ");
int anyo = int.Parse(Console.ReadLine());
string diaSemana = Class02DiaSemana.GetDiaSemana(dia, mes, anyo);
Console.WriteLine("El día de la semana es: " + diaSemana);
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



int numero = 0;
string texto = "Hola miercoles";
//las conversiones son obligatorias
//numero = Convert.ToInt32(texto); //esto nos va a dar error porque no se puede convertir un texto a numero
texto = numero.ToString(); //esto si se puede convertir un numero a texto
float numeroDecimal = 4.5f;
numero = (int)numeroDecimal;
if (numero >= 0)
{
    Console.WriteLine("Positivo");
}else if (numero <= 0)
{
    Console.WriteLine("Negativo");
}
else { 
    Console.WriteLine("Cero");
}
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine("Valor de i: " + i);
}
Console.WriteLine("Fin de programa");