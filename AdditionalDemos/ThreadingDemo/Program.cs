using System.Diagnostics;

namespace ThreadingDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region By default Threads are nameless
            //Thread t = Thread.CurrentThread;
            //t.Name = "Main Thread";
            //Console.WriteLine(t.ManagedThreadId);
            //Console.WriteLine(t.Name);
            #endregion

            #region Normal Method calls without Threads
            //Method1();
            //Method2();
            //Method3();
            #endregion


            #region Custom Threads and ThreadStart Delegate 
            //Thread t1 = new Thread(Method1) { Name = "th 01" };
            //Thread t2 = new Thread(Method2) { Name = "th 02" };
            //Thread t3 = new Thread(Method3) { Name = "th 03" };

            //t1.Start();
            //t2.Start();
            //t3.Start();

            //ThreadStart ts = new ThreadStart(() =>
            //{
            //    Console.WriteLine("Method Call...");
            //});
            //Thread t4 = new Thread(ts);
            //t4.Start();
            #endregion


            #region isAlive and Join Method
            //Console.WriteLine("Main method execution started");

            //Thread t5 = new Thread(Program.F1);
            //t5.Start();
            //Thread t6 = new Thread(Program.F2);
            //t6.Start();

            //if (t5.Join(2000))
            //{
            //    Console.WriteLine("F1 execution complete");
            //}

            //t6.Join();
            //Console.WriteLine("F2 execution complete");

            //if (t5.IsAlive)
            //{
            //    Console.WriteLine("F1 execution is still going on");
            //}
            //else
            //{
            //    Console.WriteLine("F1 execution is complete");
            //}

            //Console.WriteLine("Main method execution complete");
            #endregion

            #region Nomal Method Call : Time taken = 10607727 
            //Time taken = 10607727            
            //Stopwatch watch = new Stopwatch();
            //watch.Start();
            //for (int i = 0; i < 10; i++)
            //{
            //    DoSomeThingComplex();
            //}
            //watch.Stop();
            //Console.WriteLine("Time taken = {0}", watch.ElapsedTicks); 
            #endregion

            #region Thread : Time taken = 3343747
            //Time taken = 3343747

            //Stopwatch watch = new Stopwatch();
            //watch.Start();
            //for (int i = 0; i < 10; i++)
            //{
            //    Thread t1 = new Thread(new ThreadStart(DoSomeThingComplex));
            //    t1.Start();
            //    //Console.WriteLine("Current Thread ID:{0}",Thread.CurrentThread.ManagedThreadId);
            //}
            //watch.Stop();
            //Console.WriteLine("Time taken = {0}", watch.ElapsedTicks);
            #endregion

         #region Explicit Parallel Programming - Multiple Tasks : Time taken = 132554
            //Time taken = 132554
            //Stopwatch watch = new Stopwatch();
            //watch.Start();
            //for (int i = 0; i < 10; i++)
            //{
            //    Task t1 = new Task(new Action(DoSomeThingComplex));

            //    t1.Start();
            //    Console.WriteLine("Current Task ID:{0}", t1.Id.ToString());
            //}
            //watch.Stop();
            //Console.WriteLine("Time taken = {0}", watch.ElapsedTicks);
            #endregion

            #region Parallel.Foreach - Implicit Parallel Prog.
            ////TPl - Task Parallel Library
            ////Time taken = 775247
            //int[] arr = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //Stopwatch watch = new Stopwatch();
            //watch.Start();
            ////foreach (var item in arr)
            ////{
            ////    //Time taken = 123939
            ////    Console.WriteLine($"Number : {item}, Thread Id: {Thread.CurrentThread.ManagedThreadId}");
            ////}
            //Parallel.ForEach(arr, (number) =>
            //{
            //    Console.WriteLine($"Number : {number}, Task Id: {Task.CurrentId}, Thread Id: {Thread.CurrentThread.ManagedThreadId}");
            //});
            //watch.Stop();
            //Console.WriteLine("Time taken = {0}", watch.ElapsedTicks);
            #endregion

            #region Parallel LINQ

            //List<Emp> allEmployees = new List<Emp>() {
            // new Emp(){ ID =11,Name ="Jignesh", Address ="Patna"},
            // new Emp(){ ID =12,Name ="Prathamesh", Address ="Nashik"},
            // new Emp(){ ID =13,Name ="Devendra", Address ="Nagpur"},
            // new Emp(){ ID =14,Name ="Kalpesh", Address ="Kerla"},
            // new Emp(){ ID =15,Name ="kushendra", Address ="Indore"}
            //};

            //var result = (from emp in allEmployees.AsParallel()
            //              where emp.Address.StartsWith("N")
            //              select emp).ToList();

            //foreach (var emp in result)
            //{
            //    Console.WriteLine($"Name: {emp.Name}, Address: {emp.Address}");
            //}
            #endregion

        }
        static void F1()
        {
            Console.WriteLine("F1 method execution started");
            Thread.Sleep(5000);
            Console.WriteLine("method F1 is awake");
            Console.WriteLine("F1 execution complete");
        }
        static void F2()
        {
            Console.WriteLine("F2 method execution started");
        }
        static void Method1()
        {
            Console.WriteLine("Method1 Started using {0}", Thread.CurrentThread.Name);

            for (int i = 0; i <= 5; i++)
            {
                Console.WriteLine("Method1 - Count: {0}", i);
                //Thread.Sleep(500);
            }

            Console.WriteLine("Method1 Ended using {0}", Thread.CurrentThread.Name);
        }

        static void Method2()
        {
            Console.WriteLine("Method2 Started using {0}", Thread.CurrentThread.Name);

            for (int i = 0; i <= 5; i++)
            {
                Console.WriteLine("Method2 - Count: {0}", i);
                if (i == 2)
                {
                    Console.WriteLine("Execution code started");
                    Thread.Sleep(5000);
                    Console.WriteLine("Execution code completed");
                }
            }

            Console.WriteLine("Method2 Ended using {0}", Thread.CurrentThread.Name);
        }
        static void Method3()
        {
            Console.WriteLine("Method3 Started using {0}", Thread.CurrentThread.Name);

            for (int i = 0; i <= 5; i++)
            {
                Console.WriteLine("Method3 - Count: {0}", i);
            }

            Console.WriteLine("Method3 Ended using {0}", Thread.CurrentThread.Name);
        }

        public static void DoSomeThingComplex()
        {
            for (int i = 0; i < 100000; i++)
            {
                for (int j = 0; j < 1000; j++)
                {
                    //Nothing here..
                }
            }
        }
    }
    public class Emp
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
    }
}
