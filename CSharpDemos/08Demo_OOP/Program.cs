namespace _08Demo_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AdvMath math = new AdvMath();
            //math.WrapperToAdd(1, 5);
        }
    }
    //public sealed class CMath
    public class CMath
    {
        public virtual void Add(int x, int y)
        {
            Console.WriteLine(x + y);
        }
    }
    public class AdvMath :CMath
    {
        public sealed override void Add(int x, int y)
        {
            Console.WriteLine(x + y + 100);
        }
        //public void WrapperToAdd(int x, int y)
        //{
        //    CMath cmath = new CMath();
        //    cmath.Add(1, 2);
        //    //base.Add(x, y);
        //}
    }
    public class SpecialMath:AdvMath
    {
        //public override void Add(int x, int y)
        //{
        //    Console.WriteLine(x + y + 1000);
        //}
    }
}
