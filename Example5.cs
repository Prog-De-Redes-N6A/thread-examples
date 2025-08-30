using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Threading
{
    internal class Sum
    {
        int op1;
        int op2;

        int result;
        public int Result { get { return result; } }

        public Sum(int op1, int op2)
        {
            Console.WriteLine($"[Sum] Instantiated with values of {op1} and {op2}");

            this.op1 = op1;
            this.op2 = op2;
        }

        public void Add()
        {
            Thread.Sleep(4000);
            result = op1 + op2;
        }
    }

    internal class Example5
    {
        public static void Example()
        {
            Console.WriteLine("[Example] Instantiating Sum and passing the values to add");
            Sum sum = new Sum(6, 42);

            Console.WriteLine("[Example] Starting a new thread using a Sum delegate");
            Thread sumThread = new Thread(sum.Add);
            sumThread.Start();

            // We simulate some work before blocking on the Add method's completion
            for (int i = 0; i < 10; i++)
            {
                Thread.Sleep(200);
                Console.Write(".");
            }

            Console.WriteLine("[Example] Waiting for Add to finish");
            sumThread.Join();
            Console.WriteLine($"[Example] Sum result is {sum.Result}");

            // Wait for user
            Console.ReadLine();
        }
    }
}
