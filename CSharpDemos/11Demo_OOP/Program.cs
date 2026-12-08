using System.Xml.Linq;

namespace _11Demo_OOP
{
    // Interface:
    // 4. Filteration
    // 5. Public Contract.
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Implicit Way to implement Interface
            //CMath cmath = new CMath();
            //cmath.Add(2, 3);
            //cmath.Sub(14, 5);
            //cmath.Mult(6, 7);
            #endregion

            //CMath cmath = new CMath();

            #region Explicit way of interface implementation
            //IX xobj = new CMath();
            //xobj.Add(2, 3);
            //xobj.Sub(14, 3);

            //IY yobj = new CMath();
            //yobj.Add(2, 3);
            //yobj.Mult(14, 3); 
            #endregion

            Demo demo = new Demo();
            demo.Display("Hugh Jackman");
        }
    }
    public interface ITest
    {
        void Display(string name);
        void Log (string message);
    }
    public class Demo : ITest
    {
        public void Display(string name)
        {
            Console.WriteLine($"Hello, {name}");            
        }

        void ITest.Log(string message)
        {
            Console.WriteLine($"Logged : {message}");
        }
    }
    public interface IX
    {
        void Add(int x, int y);
        void Sub(int x, int y);
    }
    public interface IY
    {
        void Add(int x, int y);
        void Mult(int x, int y);
    }
    public class CMath : IX, IY
    {
        void IX.Add(int x, int y)
        {
            Console.WriteLine($"Add = {x+y}");
        }
        void IX.Sub(int x, int y)
        {
            Console.WriteLine($"Sub = {x - y}");
        }
        void IY.Add(int x, int y)
        {
            Console.WriteLine($"Add = {x + y + 100}");
        }

        void IY.Mult(int x, int y)
        {
            Console.WriteLine($"Mult = {x * y}");
        }        
    }

    #region Implicit Way to implement Interface
    //public class CMath : IX, IY
    //{
    //    public void Add(int x, int y)
    //    {
    //        Console.WriteLine($"Add = {x+y}");
    //    }
    //    public void Sub(int x, int y)
    //    {
    //        Console.WriteLine($"Sub = {x - y}");

    //    }
    //    public void Mult(int x, int y)
    //    {
    //        Console.WriteLine($"Mult = {x * y}");
    //    }
    //} 
    #endregion
}
