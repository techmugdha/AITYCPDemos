namespace _05Demo_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Demo 01
            //DerivedClass dObj = new DerivedClass();
            //dObj.M1();
            //BaseClass bObj = new DerivedClass();
            //bObj.M1(); 
            #endregion

            AdvMath advMath = new AdvMath();
            advMath.Add(2, 3);
            advMath.Sub(20, 3);
            advMath.Mult(20, 3);
        }
    }
    public class BaseClass
    {
        //public  void M1()
        //{
        //    Console.WriteLine("M1 from Base Class");
        //}
        public virtual void M1()
        {
            Console.WriteLine("M1 from Base Class");
        }
    }
    public class DerivedClass:BaseClass
    {
        // Shadowing Concept
        //public new void M1()
        //{
        //    Console.WriteLine("M1 from Derived Class");
        //}
        public override void M1()
        {
            Console.WriteLine("M1 from Derived Class");
        }
    }

    public class CMath
    {
        public virtual void Add(int x, int y)
        {
            int sum = x + y;
            //string ip = string.Format("Addition = {0}",sum);
            //Console.WriteLine(ip);
            Console.WriteLine("Addition = {0}", sum);
            Console.WriteLine($"Addition = {sum}");
        }
        public void Sub(int x, int y)
        {
            Console.WriteLine($"Sub = {x -y }");
        }
        public virtual void M1()
        {
            Console.WriteLine("M1 from CMath");
        }
    }
    public class AdvMath:CMath
    {
        public override void M1()
        {
            Console.WriteLine("Adv Math M1()");
        }
        public override void Add(int x, int y)
        {
            Console.WriteLine($"Addition = {x + y + 1000}");
        }
        public void Mult(int x, int y)
        {
            Console.WriteLine($"Mult = {x * y}");
        }
    }

}
