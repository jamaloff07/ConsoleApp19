using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp19
{
    //public class Program
    //{
    //    static Mutex mutex = new Mutex();

    //    static void Main()
    //    {
    //        for (int i = 1; i <= 3; i++)
    //        {
    //            new Thread(AccessResource).Start(i);
    //        }
    //    }

    //    static void AccessResource(object id)
    //    {
    //        Console.WriteLine($"Thread {id} giris");
    //        mutex.WaitOne();
    //        Console.WriteLine($"Thread {id} is gor");
    //        Thread.Sleep(1000);
    //        Console.WriteLine($"Thread {id} bitdi");
    //        mutex.ReleaseMutex();
    //    }

    //}



    class Program
    {
        static Semaphore semaphore = new Semaphore(2, 2); 

        static void Main()
        {
            for (int i = 1; i <= 5; i++)
            {
                new Thread(AccessResource).Start(i);
            }
        }

        static void AccessResource(object id)
        {
            Console.WriteLine($"Thread {id} waiting...");
            semaphore.WaitOne(); 
            Console.WriteLine($"Thread {id} is accessing resource...");
            Thread.Sleep(1000);
            Console.WriteLine($"Thread {id} is leaving...");
            semaphore.Release(); 
        }
    }
}
