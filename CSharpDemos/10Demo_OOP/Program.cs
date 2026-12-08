namespace _10Demo_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("choose drink : 1. COld , 2. Hot");
            int ch = Convert.ToInt32(Console.ReadLine());
            DrinkFactory factory = new DrinkFactory();
            IDrink drink = factory.GetSomeDrink(ch);
            drink.GetDrink();
        }
    }
    public class DrinkFactory
    {
        IDrink drink = null;
        public IDrink GetSomeDrink(int ch)
        {
            switch (ch)
            {
                case 1:
                    drink = new ColdDrink();
                    break;
                case 2:
                    drink = new HotDrink();
                    break;
                default:
                    drink = null;
                    break;
            }
            return drink;
        }
    }
    public interface IDrink
    {
        void GetDrink();
    }
    public class ColdDrink : IDrink
    {
        public void GetDrink()
        {
            Console.WriteLine("Enjoy your Cold Coffee!!");
        }
    }

    public class HotDrink : IDrink
    {
        public void GetDrink()
        {
            Console.WriteLine("Enjoy your Tea!!");
        }
    }
}
