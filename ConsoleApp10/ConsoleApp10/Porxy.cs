using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp10
{
    interface  message
    {
        void send(string msg);
    }

    public class myclas : message
    {
        public void send(string msg)
        {
            Console.WriteLine(msg);
            
        }
    }

    public class proxy : message
    {
        private myclas myclas;
        public void send(string msg)
        {
            
            if (myclas == null)
            {
                myclas = new myclas();
            }
            myclas.send(msg);
        }
    }
}
