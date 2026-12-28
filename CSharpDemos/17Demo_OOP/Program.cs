using _16Demo_CMathLib;

namespace _17Demo_OOP
{
    // This is another .Net Assembly
    internal class Program
    {
        static void Main(string[] args)
        {
            CMath cmath = new CMath();
            cmath.Add(2, 3);
        }
    }

    public class Demo:CMath
    {
        public void Wrapper()
        {
            base.Add(2, 3);
            base.Mult(2, 2);
            base.Square(4);
        }
    }
}
