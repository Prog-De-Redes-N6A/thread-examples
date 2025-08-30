using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Threading
{
    internal class Example6
    {
        static int Sum(int op1, int op2)
        {
            int result = op1 + op2;
            Console.WriteLine($"[Sum] The result of {op1} + {op2} is {result}");
            return result;
        }

        public static void HacerTrabajoPesado() {}

        public static void Example()
        {
            Console.WriteLine("[Example] About to start thread passing parameters");
            Thread t = new Thread(() => Sum(4, 8));
            t.Start();

            // Wait for user
            Console.ReadLine();
        }
    }
}
