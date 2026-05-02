using System;

namespace CalculadoraPOO
{
    // Clase base
    class Calculadora
    {
        // Atributos
        public string Marca { get; set; }
        public string Serie { get; set; }

        // Métodos básicos
        public double Sumar(double a, double b)
        {
            return a + b;
        }

        public double Restar(double a, double b)
        {
            return a - b;
        }

        public double Multiplicar(double a, double b)
        {
            return a * b;
        }

        public double Dividir(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Error: No se puede dividir entre 0");
                return 0;
            }
            return a / b;
        }
    }

    // Subclase (Herencia)
    class CalculadoraCientifica : Calculadora
    {
        // Métodos adicionales

        public double Potencia(double baseNum, double exponente)
        {
            return Math.Pow(baseNum, exponente);
        }

        public double Raiz(double numero)
        {
            return Math.Sqrt(numero);
        }

        public double Modulo(double a, double b)
        {
            return a % b;
        }

        public double Logaritmo(double numero)
        {
            return Math.Log10(numero);
        }
    }

    // Clase principal
    class Program
    {
        static void Main(string[] args)
        {
            // Instancia de la clase base
            Calculadora calc = new Calculadora();
            calc.Marca = "Casio";
            calc.Serie = "123ABC";

            Console.WriteLine("=== Calculadora Básica ===");
            Console.WriteLine("Suma: " + calc.Sumar(10, 5));
            Console.WriteLine("Resta: " + calc.Restar(10, 5));
            Console.WriteLine("Multiplicación: " + calc.Multiplicar(10, 5));
            Console.WriteLine("División: " + calc.Dividir(10, 5));

            Console.WriteLine();

            // Instancia de la subclase
            CalculadoraCientifica calcC = new CalculadoraCientifica();
            calcC.Marca = "HP";
            calcC.Serie = "456XYZ";

            Console.WriteLine("=== Calculadora Científica ===");
            Console.WriteLine("Potencia: " + calcC.Potencia(2, 3));
            Console.WriteLine("Raíz: " + calcC.Raiz(16));
            Console.WriteLine("Módulo: " + calcC.Modulo(10, 3));
            Console.WriteLine("Logaritmo: " + calcC.Logaritmo(100));
        }
    }
}