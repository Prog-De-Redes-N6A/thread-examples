using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Threading
{
    internal class Example4
    {
        static void WorkerThreadMethod1()
        {
            Console.WriteLine("[WorkerThreadMethod1] Secondary worker thread 1 started");
            Console.WriteLine("[WorkerThreadMethod1] Counting slowly from 1 to 10");

            for (int i = 1; i <= 10; i++)
            {
                for (int j = 0; j < 100; j++)
                {
                    Console.Write(".");
                }

                Console.Write($"{i}");
            }

            Console.WriteLine("[WorkerThreadMethod1] Secondary worker thread 1 finished");
        }

        static void WorkerThreadMethod2()
        {
            Console.WriteLine("[WorkerThreadMethod2] Secondary worker thread 2 started");
            Console.WriteLine("[WorkerThreadMethod2] Counting slowly from 11 to 20");

            for (int i = 11; i <= 20; i++)
            {
                for (int j = 0; j < 100; j++)
                {
                    Console.Write(".");
                }

                Console.Write($"{i}");
            }

            Console.WriteLine("[WorkerThreadMethod2] Secondary worker thread 2 finished");
        }

        public static void Example()
        {
            Console.WriteLine("[Example] Creating secondary worker threads");

            Thread t1 = new Thread(WorkerThreadMethod1);
            Thread t2 = new Thread(WorkerThreadMethod2);

            t1.Priority = ThreadPriority.Highest;
            t2.Priority = ThreadPriority.Lowest;

            t1.Start();
            t2.Start();
        }
    }
}
