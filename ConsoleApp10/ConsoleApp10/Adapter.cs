using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp10
{
    public class old
    {
        public void Area()
        {
            Console.WriteLine("Area of shape");
        }

       
      

    }

    public class newclass
    {
        private old old;
        public newclass()
        {
            old = new old();
        }

        public void Area()
        {
            old.Area();
        }

    }
}
