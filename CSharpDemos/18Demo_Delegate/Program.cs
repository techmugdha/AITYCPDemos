namespace _18Demo_Delegate
{
    public delegate void MyDelegate();
    public delegate void MyDelegate2(string nm);
    public delegate bool MyDelegate3(int num);
    internal class Program
    {
        static void Main(string[] args)
        {
            // Normal way to call a method
            M1();

            // Using delegate invoking a method
            MyDelegate delObj = new MyDelegate(M1);
            MyDelegate del2 = new MyDelegate(M2);

            delObj.Invoke();
            del2();

            Greet("Hugh Jackman");

            MyDelegate2 del3 = new MyDelegate2(Greet);
            del3.Invoke("Hugh Jackman");
            del3("Hugh Jackman");

            Demo demo = new Demo();
            MyDelegate3 del4 = new MyDelegate3(demo.IsEven);
            Console.WriteLine($"isEven = {del4(10)}");
            
            MyDelegate del5 = new MyDelegate(Demo.Display);
            del5();

            MyDelegate del6 = M2;
            del6();
        }
        static void M1()
        {
            Console.WriteLine("Hello");
        }
        static void M2()
        {
            Console.WriteLine("Bye");
        }
        static void Greet(string name)
        {
            Console.WriteLine($"Hi there!, How are you {name}?");
        }
    }

    public class Demo
    {
        public bool IsEven(int num)
        {
            return num % 2 == 0;
        }

        public static void Display()
        {
            Console.WriteLine("Display");
        }
    }
}
