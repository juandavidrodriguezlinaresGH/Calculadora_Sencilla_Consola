using System;
using System.Collections.Generic;
using System.Data.Odbc;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace taca
{
    class Program
    {
        static void Main(string[] args)
        {
            menu();
        }

       static void suma()
        {
            int n1, n2, sumar;
            Console.WriteLine("Bienvenido al programa para sumar dos numero");
            Console.ReadLine();
            Console.WriteLine("Ingrese primer numero");
            n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese segundo numero");
            n2 = int.Parse(Console.ReadLine());
            sumar = n1 + n2;
            Console.WriteLine("La suma es"   +    sumar);
            preguntar();
            


        }
         
        static void resta()
        {
            int n1, n2, restar;
            Console.WriteLine("Bienvenido al programa para restar dos numero");
            Console.ReadLine();
            Console.WriteLine("Ingrese primer numero");
            n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese segundo numero");
            n2 = int.Parse(Console.ReadLine());
            restar = n1 - n2;
            Console.WriteLine("La resta es"  +  restar);
            preguntar();

        }


        static void multi()
        {
            int n1, n2, m;
            Console.WriteLine("Bienvenido al programa para multiplicar dos numero");
            Console.ReadLine();
            Console.WriteLine("Ingrese primer numero");
            n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese segundo numero");
            n2 = int.Parse(Console.ReadLine());
            m = n1 * n2;
            Console.WriteLine("La multiplicacion es" + m);
            preguntar();
        }
        static void divi()
        {
            int n1, n2, d;
            Console.WriteLine("Bienvenido al programa para dividit dos numero");
            Console.ReadLine();
            Console.WriteLine("Ingrese primer numero");
            n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese segundo numero");
            n2 = int.Parse(Console.ReadLine());
           
           
            if (n2==0)
            {

                Console.WriteLine("No se puede dividir por 0");
                preguntar();
            }
            else {
                d = n1 / n2;
                Console.WriteLine("La division es " + d);
                preguntar();
            }

            

        }
        static void menu()
        {
            int opcion;
            Console.WriteLine("programa calculadora");
            Console.ReadLine();
            Console.WriteLine("seleccione una opcion");
            Console.WriteLine("1. suma");
            Console.WriteLine("2 resta");
            Console.WriteLine("3. multiplicacion");
            Console.WriteLine("4. Divison");
            Console.WriteLine(" 5.salir");
            opcion = int.Parse(Console.ReadLine());
            Console.Clear();
             
            
            switch (opcion)
            {
                case 1:
                    suma();
                    break;
                case 2:
                    resta();
                    break;
                case 3: multi();
                    break;
                case 4: divi();
                    break;
                case 5: Console.WriteLine("saliendo...");
                    break;
                default:
                    Console.WriteLine("seleccione una opcion correcta");
                    
                    menu();
                    break;
            }


            
        }

        static void preguntar()
        {
            Console.WriteLine("Desea realizar otra operacion (S/N)");
            string respuesta = Console.ReadLine().ToUpper();
            
     
            if (respuesta=="S")
            {
                Console.Clear();
                menu();
            }
            else if(respuesta=="N")
            {
                Console.WriteLine("Saliendo");
            }
            else
            {
              
                try
                {
                    respuesta = Console.ReadLine().ToUpper();
                }
                catch(Exception)
                {
                    Console.WriteLine("opcion invalida ingrese 'S'para continuar o 'N' para salir");
                    Console.Clear();
                    preguntar();
                }
            }
        }


    }






    }

