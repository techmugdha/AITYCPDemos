namespace _23Demo_Generic
{
    public delegate void MyDel<T>(T nm);
    internal class Program
    {
        static void Main(string[] args)
        {
            CMath cmath = new CMath();
            #region old code 
            //int p = 100;
            //int q = 200;
            //Console.WriteLine($"Before Swapping: P ={p}, Q={q}");
            //// ref keyword : for pass by reference
            //cmath.Swap<int>(ref p, ref q);

            //Console.WriteLine($"After Swapping: P ={p}, Q={q}");

            //string s1 = "Alice";
            //string s2 = "Tina";
            //Console.WriteLine($"Before Swapping: S1 ={s1}, S2={s2}");
            //// ref keyword : for pass by reference
            //cmath.Swap<string>(ref s1, ref s2);

            //Console.WriteLine($"After Swapping:S1 ={s1}, S2={s2}"); 
            #endregion

            #region Demo 2
            //cmath.Add<int>(2, 3);

            //cmath.Greet(100,"david","John", "Sam");
            //cmath.Greet(200,"david", "John", "Sam","Peter");
            // Optional Parameter OR Default Parameter
            //cmath.Display("Hugh Jackman");

            //cmath.Display("Hugh Jackman", "NYC");
            //// Named Parameter
            //cmath.Display(city :"NYC", name: "Hugh Jackman"); 
            #endregion

            Demo demo = new Demo();
            //MyDel<string> del = new MyDel<string> (demo.Greet);
            //del("Hugh Jackman");

            //bool b1 =demo.Display<int, string, bool, double>(10, "abcd", true, 24.44);
            //Console.WriteLine(b1);

            double a, c;
            demo.Calculate(5,out a,out c);
            Console.WriteLine($"Area = {a}, Circumference = {c}");
        }
    }
    public class CMath // Non - Generic CLass
    {
        public void Swap<T>(ref T x, ref T y) // Generic Method
        {
            T temp;
            temp = x;
            x = y;
            y = temp;
        }

        public void Add<T>(T x, T y)
        {
            dynamic x1 = x;
            dynamic y1 = y;
            Console.WriteLine($"Addition  = {x1+y1}");
        }

        public void Greet(int x, params string[] players)
        {
            Console.WriteLine(x);
            for (int i = 0; i < players.Length; i++) 
            {
                Console.WriteLine($"Hello, {players[i]}!");
            }
        }
        public void Display(string name, string city="Mumbai")
        {
            Console.WriteLine($"{name} from {city}");
        }
        // DRY
        #region old logic
        //public void Swap(ref int x,ref int y)
        //{
        //    int temp;
        //    temp = x;
        //    x = y;
        //    y = temp;
        //}
        //public void Swap(ref string x, ref string y)
        //{
        //    string temp;
        //    temp = x;
        //    x = y;
        //    y = temp;
        //} 
        #endregion
    }

    public class Demo
    {
        public void Greet<T>(T name)
        {
            Console.WriteLine($"Hi, {name}");
        }

        public R Display<P,Q,R,S>(P n1, Q n2, R n3, S n4)
        {
            return n3;
        }
        public void Details<T1, T2, T3,T4>(in T1 n1, in T2 n2, in T3 n3, T4 result)
        {
            Console.WriteLine(n2);
        }

        public void Calculate(double radius,out double area, out double circumference)
        {
             area = 3.14 * radius * radius;
             circumference = 2 * 3.14 * radius;
        }
    }
}
