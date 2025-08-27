using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Threading
{
    internal class Example2
    {
        static void WorkerThreadMethod()
        {
            Console.WriteLine("[WorkerThreadMethod] Worker thread started");
        }

        public static void Example()
        {
            Console.WriteLine("[Example] Creating worker thread");

            Thread t = new Thread(WorkerThreadMethod);
            t.Start();

            Thread.Sleep(1); // We sleep for 1 ms (This is enough to force a context change)

            Console.WriteLine("[Example] Have requested the start of worker thread");

            // Wait for user
            Console.ReadLine();
        }
    }
}
