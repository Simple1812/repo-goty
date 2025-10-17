using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Biblioteca1
{
    public class cuadrado
    {
        public void area( int l)
        {
            Console.WriteLine("\nArea: " + (l * l) );
        }

        public void perimeto(int l)
        {
            Console.WriteLine("\nPerimetro: " + (l + l) );
        }
    }
}
