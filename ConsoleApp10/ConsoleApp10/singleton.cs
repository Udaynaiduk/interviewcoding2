using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp10
{
    public sealed class singleton
    {
        private static Lazy<singleton> intace = new Lazy<singleton>(new singleton());
        private singleton()
        {

        }

        public static singleton get_Instance => intace.Value;

        public void Print(string message)
        {
            Console.WriteLine(message);
        }

    }
}
