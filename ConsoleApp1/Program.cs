using System;

namespace Actividad.flujo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\n ACTIVIDAD 2 FLUJO DE CONTROL PARTE 2");

            Console.WriteLine("\n EJERCICIO 1");
            Console.Write(" Ingrese la cantidad de números a procesar: ");
            int n;

            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                Console.Write("Por favor, ingrese un número entero positivo: ");
            }

            int pares = 0, impares = 0, mayoresA10 = 0, positivos = 0, negativos = 0, ceros = 0;

            for (int i = 1; i <= n; i++)
            {
                Console.Write($"Ingrese el número {i}: ");
                int numero;

                while (!int.TryParse(Console.ReadLine(), out numero))
                {
                    Console.Write("Por favor, ingrese un número entero válido: ");
                }

                if (numero % 2 == 0)
                    pares++;
                else
                    impares++;

                if (numero > 10)
                    mayoresA10++;

                if (numero > 0)
                    positivos++;
                else if (numero < 0)
                    negativos++;
                else
                    ceros++;
            }

            Console.WriteLine("\nRESULTADOS DEL EJERCICIO 1 ");
            Console.WriteLine($"Cantidad total de números ingresados: {n}");
            Console.WriteLine($"Números pares: {pares}");
            Console.WriteLine($"Números impares: {impares}");
            Console.WriteLine($"Números mayores a 10: {mayoresA10}");
            Console.WriteLine($"Números positivos: {positivos}");
            Console.WriteLine($"Números negativos: {negativos}");
            Console.WriteLine($"Ceros: {ceros}");


            Console.WriteLine("\n EJERCICIO 2 ");


            Console.WriteLine("\n1. Función de suma de dos números");
            Console.Write("Ingrese el primer número: ");
            int num1 = int.Parse(Console.ReadLine());
            Console.Write("Ingrese el segundo número: ");
            int num2 = int.Parse(Console.ReadLine());
            int suma = SumarDosNumeros(num1, num2);
            Console.WriteLine($"La suma de {num1} + {num2} = {suma}");


            Console.WriteLine("\n2. Verificación de mayoría de edad");
            Console.Write("Ingrese la edad: ");
            int edad = int.Parse(Console.ReadLine());
            string mensajeEdad = VerificarMayorEdad(edad);
            Console.WriteLine(mensajeEdad);


            Console.WriteLine("\n3. Cálculo del área de un círculo");
            Console.Write("Ingrese el radio del círculo: ");
            double radio = double.Parse(Console.ReadLine());
            double areaCirculo = CalcularAreaCirculo(radio);
            Console.WriteLine($"El área del círculo con radio {radio} es: {areaCirculo:F4}");


            Console.WriteLine("\n4. Cálculo del área de un triángulo");
            Console.Write("Ingrese la base del triángulo: ");
            double baseTriangulo = double.Parse(Console.ReadLine());
            Console.Write("Ingrese la altura del triángulo: ");
            double altura = double.Parse(Console.ReadLine());
            double areaTriangulo = CalcularAreaTriangulo(baseTriangulo, altura);
            Console.WriteLine($"El área del triángulo con base {baseTriangulo} y altura {altura} es: {areaTriangulo:F4}");


            Console.WriteLine("\n Fin del programa");

        }


        static int SumarDosNumeros(int a, int b)
        {
            return a + b;
        }


        static string VerificarMayorEdad(int edad)
        {
            if (edad >= 18)
                return $"La persona con edad {edad} es MAYOR de edad.";
            else
                return $"La persona con edad {edad} es MENOR de edad.";
        }


        static double CalcularAreaCirculo(double radio)
        {
            return Math.PI * radio * radio;
        }


        static double CalcularAreaTriangulo(double baseTri, double altura)
        {
            return (baseTri * altura) / 2;
        }
    }
}