using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Threading
{
    internal class Example7
    {
        public static void Example()
        {
            Initial();
        }

        static void Initial()
        {
            for (int i = 0; i < 100; i++)
            {
                // Has the problem of sharing i between all threads including the main one.
                // Because of this some values of i get skipped, and others get printed more than once.
                Thread t = new Thread(() => Console.WriteLine(i));
                t.Start();
            }
        }

        static void Solution()
        {
            for (int i = 0; i < 100; i++)
            {
                // Solves the problem by creating a new variable per each loop iteration, that then gets
                // allocated into an instance of a class in the heap when captured by the lambda.
                int n = i;
                Thread t = new Thread(() => Console.WriteLine(n));
                t.Start();
            }
        }
    }
}
