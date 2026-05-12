using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmapleProjectForJenkins
{
    internal class Program
    {
        void Add()
        {
            int a = 10, b = 20;
            int c = a + b;
            Console.WriteLine("addition" + c);
        }
        static void Main(string[] args)
        {
            Program p = new Program();
            p.Add();
        }
    }
}
