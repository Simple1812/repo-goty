using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Biblioteca1;

namespace Semana9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            triangulo t = new triangulo();
            cuadrado c = new cuadrado();
            int opc1, opc2;
            string conti; 

            do
            {
                menu1();

                do
                {
                    Console.WriteLine("Ingrese una opcion: ");
                    opc1 = int.Parse(Console.ReadLine());
                    if (opc1 < 0 | opc1 > 4) 
                    Console.WriteLine("Error. Ingrese la opcion correcta");
                    else break;
                } while (true);

                switch (opc1)
                {
                    case 0: return;
                    case 1: 

                        opc2 = menu2();

                        switch (opc2)
                        {
                            case 1: t.area(); break;
                            case 2: t.perimetro(); break;
                            default: Console.WriteLine("Opcion no valida, "); break;
                        }

                        break;

                    case 2:

                        opc2 = menu2();

                        Console.Write("\nIngrese lado: ");
                        int l = int.Parse(Console.ReadLine());

                        switch (opc2)
                        {
                            case 1: break;
                            case 2: break;
                            default: Console.WriteLine("\nOpcion no valida. "); break;
                        }

                        break;

                    case 3: break;
                    case 4: break;



                }

                do
                {
                    Console.Write("¿Deseas continuar? (s/n): ");
                        conti = Console.ReadLine();

                    if (conti != "s" & conti != "n")
                        Console.WriteLine("Error. Ingrese nuevamente 's' o ´n´.\n");
                    else break;
                } while (true);

            } while (conti == "s");
        }


        static void menu1()
        {
            Console.WriteLine("Bienvenidos al calculo de areas y perimetros\n ");
            Console.WriteLine("*************** Menu de opciones **************");
            Console.WriteLine("          1. Triangulo                         ");
            Console.WriteLine("          2. Cuadrado                          ");
            Console.WriteLine("          3. Rectangulo                        ");
            Console.WriteLine("          4. Trapecio                          ");
            Console.WriteLine("          0. Salir                             ");
            Console.WriteLine("***********************************************");
        }
        static int menu2()
        {
            Console.WriteLine("*** seleccione cálculo ***");
            Console.WriteLine("*       1. Área          *");
            Console.WriteLine("*       2. Perimetro     *");
            Console.WriteLine("**************************");

            Console.WriteLine("Ingrese opcion: ");
            int opc = int.Parse(Console.ReadLine());
            return opc;

        }
    }
}
