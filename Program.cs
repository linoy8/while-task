using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace school
{
    internal class Program
    {

        static void number()
        {
            Console.WriteLine("Enter a number:");
            int num = int.Parse(Console.ReadLine());
            int sum = 0;
            
            while(num > 0)
            { 
                sum += num % 10;
               
                num = num / 10;
              
              
            }
            Console.WriteLine(sum);
        }
        static void Main(string[] args)
        {
            number();
        }
    }
}
