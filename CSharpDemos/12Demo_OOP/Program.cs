namespace _12Demo_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IDemo obj = new MyClass();
            obj.Show();
            obj.Log("done");
        }
    }
    public interface IDemo
    {
        void Show();
        public void Log(string msg)
        {
            Console.WriteLine(msg);
        }
    }
    public class MyClass :IDemo
    {
        public void Show()
        {
            Console.WriteLine("Show: public : IDemo");
        }
        public void Log(string msg)
        {
            Console.WriteLine($"Log: {msg}");
        }
    }
}
