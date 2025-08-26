using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_001
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string Nombre;
            Console.Write("Ingresar tu nombre");
            Nombre= Console.ReadLine().ToUpper();

            Console.WriteLine("Bienvenido" +Nombre);

            Console.ReadKey();
        }
    }
}
