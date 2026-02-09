using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace readwritepropertyExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            employee e1 = new employee();
            Console.WriteLine("enter emloyee number");
            e1.pempid = Convert.ToInt32(Console.ReadLine());
            e1.peage = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter salary amount");
            e1.Empsal = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("emloyee id is: " + e1.pempid);
            Console.WriteLine("emp name is: " + e1.peage);
            Console.WriteLine("empsal is: " + e1.Empsal);

            Console.ReadLine();
        }
    }
}
