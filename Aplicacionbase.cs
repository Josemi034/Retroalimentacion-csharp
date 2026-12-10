using System;
using System.Collections.Generic;
using System.Text;

namespace AplicacionBase
{
    public class Programa
    {
        static void Main(string[] args)
        {
            //Esta es la funcion principal del programa
            // Aqui inicia la aplicación

            //Variables necesarias
            float a = 0.0f;
            float b = 0.0f;
            float resultado = 0.0f;
            string valor = "";
            int opcion = 0;

            // Mostramos el menu
            Console.WriteLine("1 - Suma");
            Console.WriteLine("2 - Resta");
            Console.WriteLine("3 - Division");
            Console.WriteLine("4 - Multiplicación");
            Console.Write("Que operaciones deseas hacer:");

            valor = Console.ReadLine();
            opcion = Convert.ToInt32(valor);

            // pedimos el nuevo;
            Console.Write("Dame el primer numero: ");
            valor = Console.ReadLine();
            a = Convert.ToInt32(valor);
            // Pedimos el otro numero
            Console.Write("Dame el segundo numero: 4");
            valor = Console.ReadLine();
            b = Convert.ToInt32(valor);

            // verificamos todas las respuesta 
            if (opcion == 1)
                resultado = a + b;
            else if (opcion == 2)
                resultado = a - b;
            else if (opcion == 3 && b != 0)
                resultado = a / b;
            else if (opcion == 4)
                resultado = a * b;
            Console.WriteLine("El resultado es: {0}", resultado);
        }
    }
}