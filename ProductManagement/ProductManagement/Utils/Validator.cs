using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductManagement.Utils
{
    public class Validator
    {
        public decimal ReadDecimal(string label)
        {
            decimal value;
            while (true)
            {
                Console.Write($"{label}: ");
                var input = Console.ReadLine();
                if (decimal.TryParse(input, out value)) return value;
                Console.WriteLine($"{input} is not a decimal, please enter a decimal number:");
            }
        }
        public int ReadInt(string label)
        {
            int value;
            while (true)
            {
                Console.Write($"{label}: ");
                var input = Console.ReadLine();
                if (int.TryParse(input, out value)) return value;
                Console.WriteLine($"{input} is not a int, please enter a int number:");
            }
        }
        public string ReadString(string label)
        {
            while (true)
            {
                Console.Write($"{label}: ");
                var input = Console.ReadLine();
                if(input != null && input != "") return input;
                Console.WriteLine($"{input} is empty, please enter a text:");
            }
        }
    }
}
