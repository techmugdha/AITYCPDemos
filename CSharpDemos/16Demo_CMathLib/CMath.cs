namespace _16Demo_CMathLib
{
    // This is One .Net Assembly
    public class CMath
    {
        // Access Modifiers

        // Public: this is accessible within the same assembly as well as outside assembly
        public void Add(int x, int y)
        {
            Console.WriteLine($"CMath Add = {x + y}");
        }

        // Private: this is accessible within the same class and no where else
        private void Sub(int x, int y)
        {
            Console.WriteLine($"CMath Sub = {x - y}");
        }
        // Protected: this is accessible within the inherited hierachy as well as outside assembly but only within the inherited hierachy
        protected void Mult(int x, int y)
        {
            Console.WriteLine($"CMath Mult = {x * y}");
        }
        // Intenal : only within same assembly, just like public method without inheritance
        internal void Div(int x, int y)
        {
            Console.WriteLine($"CMath Div = {x / y}");
        }

        //protected internal - like public/ internal with the same assembly (can be called without inheritance ), but outside assembly like protected i.e. only within inherited hierarchy
        protected internal void Square(int x)
        {
            Console.WriteLine($"CMath Square = {x * x}");
        }
    }

    public class Test
    {
        CMath obj = new CMath();
        public void WrapperTest()
        {
            obj.Square(5);
            obj.Div(4, 2);
            obj.Add(6, 6);
        }
    }
    
}
