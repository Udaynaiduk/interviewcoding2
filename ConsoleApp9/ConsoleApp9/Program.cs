using Microsoft.Data.SqlClient;
using System.Data;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ConsoleApp9
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            try
            {

                spdatatabe();
                spdata();
                data();
                Console.WriteLine("Select option 1:Paytm 2:PhonePay");
                string input = Console.ReadLine();
                FactoryProducer factoryProducer = input switch
                {
                    "1" => new PhoneFactory(),
                    "2" => new PaytmFactory(),
                    _ => throw new Exception("Invalid input")
                };
                Client client = new Client(factoryProducer);
                client.MakePayment();
                str("Hello World");
                pali("madam");
                ov("Hello World");
                swap(5, 10);
                fib(10);
                Console.WriteLine($"Factorial of 5: {fact(5)}");
                prime(5);
                ama(153);
                leap(2020);
                largest(5, 10, 3);
                int[] arr = { 5, 2, 9, 1, 5, 6 };
                sort(arr);
                Console.WriteLine("Sorted array: " + string.Join(", ", arr));
                int[] arrWithDuplicates = { 1, 2, 3, 4, 2, 5, 1 };
                duplicats(arrWithDuplicates);
                dup(arrWithDuplicates);
                secindheight(arr);
                secindlowest(arr);
                ana("listen", "silent");
                freq("hello world");
                Task.Delay(10000);
                bub(arr);
                string myString = "Original string";
                Console.WriteLine($"Before ref: {myString}");
                reff(ref myString);
                Console.WriteLine($"after" + $" ref: {myString}");
                int outValue;
                outt(out outValue);
                addasync();
                //await addasync1();
                await sd();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception caught in Main: {ex.Message}");
            }
        }


        public static void str(string name)
        {
            StringBuilder stringBuilder = new StringBuilder();
            for (int i = name.Length - 1; i >= 0; i--)
            {
                stringBuilder.Append(name[i]);

            }

            Console.WriteLine(stringBuilder.ToString().Trim());

        }

        public static void pali(string n)
        {
            int start = 0;
            int end = n.Length - 1;
            while (start < end)
            {
                if (n[start] != n[end])
                {
                    Console.WriteLine("Not a palindrome");
                    return;
                }
                start++;
                end--;
            }
            Console.WriteLine("Is a palindrome");
        }

        public static void ov(string s)
        {
            int count = 0;
            List<char> vowels = new List<char>() { 'a', 'e', 'i', 'o', 'u' };
            foreach (char ch in s.ToLower())
            {
                if (vowels.Contains(ch))
                {
                    count++;
                }
            }
            Console.WriteLine($"Number of vowels: {count}");

        }

        public static void swap(int a, int b)
        {
            Console.WriteLine($"Before swap: a = {a}, b = {b}");
            a = a + b;
            b = a - b;
            a = a - b;
            Console.WriteLine($"After swap: a = {a}, b = {b}");

        }

        public static void fib(int a)
        {
            if (a < 0)
            {
                Console.WriteLine("Please enter a positive integer.");
                return;
            }
            if (a == 0)
            {
                Console.WriteLine("Fibonacci(0) = 0");
                return;
            }
            if (a == 1)
            {
                Console.WriteLine("Fibonacci(1) = 1");
                return;
            }
            int first = 0, second = 1;
            Console.Write("Fibonacci series: ");
            for (int i = 0; i < a; i++)
            {
                Console.Write(first + " ");
                int next = first + second;
                first = second;
                second = next;
            }
        }
        public static int fact(int a)
        {
            if (a <= 1)
            {
                return 1;
            }
            return a * fact(a - 1);
        }

        public static void prime(int a)
        {
            if (a <= 1)
            {
                Console.WriteLine("Not a prime number");
                return;
            }
            for (int i = 2; i <= a; i++)
            {
                bool isPrime = true;
                for (int j = 2; j <= Math.Sqrt(i); j++)
                {
                    if (i % j == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
                if (isPrime)
                {
                    Console.Write(i + " ");
                }
            }

        }

        public static void ama(int a)
        {
            int temp = a;
            int rev = 0;
            int len = a.ToString().Length;
            while (a > 0)
            {
                int digit = a % 10;
                rev = rev + (int)Math.Pow(digit, len);
                a /= 10;
            }
            if (temp == rev)
            {
                Console.WriteLine($"{temp} is an Armstrong number.");
            }
            else
            {
                Console.WriteLine($"{temp} is not an Armstrong number.");
            }
        }

        public static void leap(int year)
        {
            if ((year % 4 == 0 && year % 100 != 0) || year % 400 == 0)
            {
                Console.WriteLine($"{year} is a leap year.");
            }
        }

        public static void largest(int a, int b, int c)
        {
            if (a >= b && a >= c)
            {
                Console.WriteLine($"{a} is the largest number.");
            }
            else if (b >= a && b >= c)
            {
                Console.WriteLine($"{b} is the largest number.");
            }
            else
            {
                Console.WriteLine($"{c} is the largest number.");
            }
        }

        public static void sort(int[] a)
        {
            for (int i = 0; i < a.Length - 1; i++)
            {
                for (int j = i + 1; j < a.Length; j++)
                {
                    if (a[i] > a[j])
                    {
                        int temp = a[j];
                        a[j] = a[i];
                        a[i] = temp;

                    }
                }
            }
        }

        public static void duplicats(int[] a)
        {
            int[] disti = new int[a.Length];
            int index = 0;
            for (int i = 0; i < a.Length; i++)
            {
                bool isDuplicate = false;
                for (int j = 0; j < index; j++)
                {
                    if (a[i] == disti[j])
                    {
                        isDuplicate = true;
                        break;
                    }
                }
                if (!isDuplicate)
                {
                    disti[index++] = a[i];
                }
            }
            Console.WriteLine("Distinct elements: " + string.Join(", ", disti.Take(index)));
        }

        public static void dup(int[] a)
        {
            HashSet<int> disticnct = new HashSet<int>();
            foreach (int num in a)
            {
                if (!disticnct.Add(num))
                {
                    Console.WriteLine($"Duplicate found: {num}");
                }
            }

        }

        public static void secindheight(int[] a)
        {
            int first = int.MinValue;
            int second = int.MaxValue;
            foreach (int num in a)
            {
                if (num > first)
                {
                    second = first;
                    first = num;
                }
                else if (num > second && num != first)
                {
                    second = num;
                }
            }
            Console.WriteLine("Second highest number: " + second);
        }
        public static void secindlowest(int[] a)
        {
            int first = int.MaxValue;
            int second = int.MaxValue;
            foreach (int num in a)
            {
                if (num < first)
                {
                    second = first;
                    first = num;
                }
                else if (num < second && num != first)
                {
                    second = num;
                }
            }
            Console.WriteLine("Second lowest number: " + second);
        }

        public static void ana(string s1, string s2)
        {
            if (s1.Length != s2.Length)
            {
                Console.WriteLine("Not anagrams");
                return;
            }
            s1.ToLower();
            s2.ToLower();
            int[] ar = new int[26];
            for (int i = 0; i < s1.Length; i++)
            {
                ar[s1[i] - 'a']++;
                ar[s2[i] - 'a']--;
            }
            foreach (var i in ar)
            {
                if (i != 0)
                {
                    Console.WriteLine("Not anagrams");
                    return;
                }
            }
            Console.WriteLine("Anagrams");
        }

        public static void freq(string a)
        {
            Dictionary<char, int> freqDict = new Dictionary<char, int>();
            foreach (var s in a)
            {
                if (freqDict.ContainsKey(s))
                {
                    freqDict[s]++;
                }
                else
                {
                    freqDict[s] = 1;
                }
            }
            foreach (var kvp in freqDict)
            {
                Console.WriteLine($"Character: {kvp.Key}, Frequency: {kvp.Value}");
            }
        }

        public static void bub(int[] a)
        {
            for (int i = 0; i < a.Length - 1; i++)
            {
                for (int j = 0; j < a.Length - 1 - i; j++)
                {
                    if (a[j] > a[j + 1])
                    {
                        int temp = a[j + 1];
                        a[j + 1] = a[j];
                        a[j] = temp;

                    }
                }
            }
            Console.WriteLine(string.Join(",", a));
        }
        public static void reff(ref string s)
        {
            s = "Modified string";
            Console.WriteLine($"Inside reff: {s}");
        }

        public static void outt(out int a)
        {
            a = 42;
            Console.WriteLine($"Inside outt: {a}");

        }

        public async static void addasync()
        {
            await Task.Delay(10000);
            Console.WriteLine("Async method completed.");
            throw new Exception("An error occurred in the async method.");
        }
        public async static Task addasync1()
        {
            await Task.Delay(10000);
            Console.WriteLine("Async method completed.");
            throw new Exception("An error occurred in the async method.");
        }
        public async static Task addasync2()
        {
            await Task.Delay(30000);
            Console.WriteLine("Async method completed.");
            throw new Exception("An error occurred in the async method.");
        }

        public static async Task sd()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            stopwatch.Start();
            Console.WriteLine("Starting async operations...");
            var task1 = addasync2();
            var task2 = addasync1();

            Task.WhenAll(task1, task2);
            stopwatch.Stop();
            Console.WriteLine($"Total time taken: {stopwatch.ElapsedMilliseconds} ms");

        }

        public static void data()
        {
            Singleton singleton = Singleton.GetInstance;
            string quey = "select * from orders";
            using (SqlCommand cmd = new SqlCommand(quey, singleton.OpenConnection()))
            {
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Console.WriteLine(reader[0]);
                }

            }
            singleton.CloseConnection();
        }

        public static void spdata()
        {
            Singleton singleton = Singleton.GetInstance;
            string quey = "test11234";
            using (SqlCommand cmd = new SqlCommand(quey, singleton.OpenConnection()))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", 1);
                cmd.Parameters.AddWithValue("@names", "Uday");
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Console.WriteLine(reader[0]);
                }
                if (reader.NextResult())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine(reader[0]);
                    }

                }
                singleton.CloseConnection();
            }


        }

        public static void spdatatabe()
        {
             DataSet dataTable=new DataSet();
            Singleton singleton = Singleton.GetInstance;
            string quey = "test11234";
            using SqlTransaction sqlTransaction= singleton.OpenConnection().BeginTransaction();
            using (SqlCommand cmd = new SqlCommand(quey, singleton.OpenConnection(), sqlTransaction))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", 1);
                cmd.Parameters.AddWithValue("@names", "Uday");
               var sqladapter=new SqlDataAdapter(cmd);
                sqladapter.Fill(dataTable);
                foreach(DataRow row in dataTable.Tables[0].Rows)
                {
                    Console.WriteLine(row[0]);
                }
                foreach (DataRow row in dataTable.Tables[1].Rows)
                {
                    Console.WriteLine(row[0]);
                }
                sqlTransaction.Commit();
                singleton.CloseConnection();
            }



        }
    }
}
