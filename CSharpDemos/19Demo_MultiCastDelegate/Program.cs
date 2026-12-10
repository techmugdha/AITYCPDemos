namespace _19Demo_MultiCastDelegate
{
    public delegate void MyEventHandler();
    internal class Program
    {
        static void Main(string[] args)
        {
            // Multicast Delegate
            AnnualFunction obj = new AnnualFunction();

            // Delegate bind to a method.
            MyEventHandler del = new MyEventHandler(obj.WelComeDrink);
            // += coupling operator
            del += new MyEventHandler(obj.WelCome);
            del += new MyEventHandler(obj.GuestSpeech);

            Console.WriteLine("Is Hugh Jackman here? ");
            bool hasArrived = Convert.ToBoolean(Console.ReadLine());
            if (hasArrived)
            {
                del += obj.SpecialGuestSpeech;
            }
            else
            {
                // De- coupling operator
                del -= obj.SpecialGuestSpeech;
            }

            del += obj.DancePerformances;
            del += obj.DinnerParty;
            del += obj.GoodBye;
            del += obj.Packup;

            //Invoking all methods at once
            del();

        }
    }
    public class AnnualFunction
    {
        public void WelComeDrink()
        {
            Console.WriteLine("Ye lo.. Piloo...");
        }
        public void WelCome()
        {
            Console.WriteLine("Wel-come everyone to this event!!");
        }
        public void GuestSpeech()
        {
            Console.WriteLine("Guest : Blah blah blah blah");
        }
        public void SpecialGuestSpeech()
        {
            Console.WriteLine("Special Guest : Blah blah blah blah");
        }
        public void DancePerformances()
        {
            Console.WriteLine("Dance India Dance: Hritik Dance");
        }
        public void DinnerParty()
        {
            Console.WriteLine("Khaloo.. free mai hai...");
        }
        public void GoodBye()
        {
            Console.WriteLine("Challo Ghar Jao...Bass hua .. jao.. ");
        }
        public void Packup()
        {
            Console.WriteLine("Pack -Up");
        }
    }
}
