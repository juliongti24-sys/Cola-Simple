using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Filas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int final = -1, frente = -1, op, tam,dato;
            char resp = 's';

            Console.WriteLine("Ingrese el tamaño de la cola");
            tam = Convert.ToInt32(Console.ReadLine());

            int[] cola = new int[tam];



            while (resp != 'n')
            {
                Console.WriteLine("Cola Simple \n 1.Encolar \n 2. Desencolar \n 3. Mostrar \n Ingrese la opcion");
                op = Convert.ToInt32(Console.ReadLine());

                switch (op) {
                    case 1:
                        if (final == tam -1)
                        {
                            Console.WriteLine("Cola llena");
                        }
                        else
                        {
                            if (frente ==-1 && final == -1)
                            {
                                frente = 0;
                            }
                            final++;
                            Console.Write("Ingrese dato       ");
                            dato = Convert.ToInt32(Console.ReadLine());
                            cola[final] = dato;
                            Console.WriteLine("Dato ingresado correctamente");
                        }
                            break;
                    case 2:
                        if (frente == -1 && final == -1)
                        {
                            Console.WriteLine("Cola vacía");
                        }
                        else
                        {
                            frente++;
                            Console.WriteLine("dato eliminado");
                            if (frente > final) 
                            {
                                frente = -1;
                                final = -1;
                            }
                        }
                            break;
                    case 3:
                        if (frente == -1 && final == -1 && frente > final)
                        {
                            Console.WriteLine("Cola vacía");
                        }
                        else
                        {
                            for (int i = frente; i <= final; i++)
                            {
                                Console.WriteLine(cola[i]);
                            }
                        }
                        break;
                    default:
                        break; 
                }
            }

        }
    }
}
