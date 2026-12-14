namespace _40Demo_GarbageCollector
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Demo demo = new Demo();
            //demo.Greet("Hugh Jackman");
            //demo.Dispose();

            // using block
            using (Demo demo = new Demo())
            {
                Console.WriteLine(GC.GetGeneration(demo));
                demo.Greet("Hugh Jackman");
            }

            Console.WriteLine(GC.MaxGeneration.ToString());
            GC.Collect(2);
        }
    }
    public class Demo : IDisposable
    {
        //~ Demo()
        //{
        //    Console.WriteLine("Destructor gets called..");
        //}

        public void Greet(string name)
        {
            Console.WriteLine($"Hello, {name}");
        }
        public void Dispose()
        {
            Console.WriteLine("Despose() gets called..");
            GC.SuppressFinalize(this);
        }
    }
}
