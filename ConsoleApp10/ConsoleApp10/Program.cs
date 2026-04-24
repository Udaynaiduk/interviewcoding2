namespace ConsoleApp10
{
    internal class Program
    {
        static void Main(string[] args)
        {

            
            Console.WriteLine("Hello, World!");
            asd a= new asd();
            Shape shape = a;
            shape.Area();

            child praent = new child(1,"uday");
            praent.id = 2;
            
            emp e = new emp(1, "uday");
            Console.WriteLine(e.name());
            Type type = typeof(praent);
            var obj = Activator.CreateInstance(type, true);
            type.GetMethod("show").Invoke(obj, null);

            praent aad = new child(1, "u");
            aad.show();

            aadw aadw = new aadw();
            aadw[0] = 100;
            Console.WriteLine(aadw[0]);

            singleton singleton = singleton.get_Instance;
            singleton.Print("hello");
            aa();


        }
        public static void aa()
        {
            TimeSpan timeSpan = new TimeSpan(0, 0,336);
            Console.WriteLine(timeSpan);

        }
    }
    

    public class emp
    {
        public int id { get; set; }
         public string name { get; set; }
       public emp(int id, string name)
        {
            this.id = id;
            this.name = name;
        }
    }

    public class aadw
    {
        int[] data = new int[10];
        public int this[int id] 
        {   get { return data[id]; }
            set { data[id] = value; }
        }

    }

    public  static class ex
    {
        static ex()
        {
            Console.WriteLine("static constructor");

        }

        public static string name(this emp e)
        {
                return e.name;
        }

    }


    
    public class praent
    {
        static praent()
        {
            Console.WriteLine("static constructor");
        }
        private praent()
        {
            Console.WriteLine("private constructer");

        }
        public praent(int id)
        {
            Console.WriteLine   ("praent");
            this.id = id;
        }
        public void show()
        {
            Console.WriteLine("Hell");
        }
       
        public int id {  get; set; }
    }

    public class child : praent
    {
        public string name { get; set; }
        public child(int id, string name) : base(id)
        {
            Console.WriteLine("child");
            this.name = name;
        }
        public void show()
        {
            Console.WriteLine("show");
        }
    }
    public class asd9
    {
        private int _id;
        public int id
        {
            set
            {
                _id = value;
            }
        }
        public string name { get; }
        public readonly int _area;

    }
    public class in2a : in2
    {
         void in1.shwo()
        {
            throw new NotImplementedException();
        }

         void in2.shwo()
        {
            throw new NotImplementedException();
        }
    }
    public abstract class Shape
    {
        public virtual  double Area()
        {
            Console.WriteLine("shape");

            return 0;
        }

        public abstract double Perimeter();
    }

    public abstract class Abs2: Shape
    {
        public override double Area()
        {
            Console.WriteLine("ab2");
            return 0;
        }
        public abstract void show();
    }

    public class asd : Abs2
    {
        public override double Perimeter()
        {
            return 0;
        }

        public override void show()
        {
            Console.WriteLine("shw");
        }
    }

    public interface in1
    {
        void shwo();
    }

    public interface in2 : in1
    {
        void shwo();
    }


}
