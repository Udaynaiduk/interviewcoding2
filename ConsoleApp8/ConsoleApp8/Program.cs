using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ConsoleApp8
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
               

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }


        static void test(int[] array, int number)
        {
            Dictionary<int, int> keyValuePairs = new Dictionary<int, int>();
            for (int i = 0; i < array.Length; i++)
            {
                int differnce = number - array[i];
                if (keyValuePairs.ContainsKey(differnce))
                {
                    Console.WriteLine(keyValuePairs[differnce] + " " + i);
                    return;
                }
                keyValuePairs[array[i]] = i;

            }

        }
    }
}
