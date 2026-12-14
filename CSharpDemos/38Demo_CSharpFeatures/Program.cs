using System.Collections;

namespace _38Demo_CSharpFeatures
{
    //public delegate void MyDel();
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Custom Collection , ForeEach Implementation, IEnumerable
            //ArrayList arr = new ArrayList();
            //foreach (var item in arr)
            //{

            //}
            ////arr.Add(10);
            ////arr.Add(20);
            //MyCustomCollectionClass obj = new MyCustomCollectionClass();
            //obj.AddElement(10);
            //obj.AddElement(20);
            //obj.AddElement(30);

            ////ArrayList arr = obj.GetElements;
            ////for (int i = 0; i < obj.GetElements.Count; i++)
            ////{
            ////    Console.WriteLine(arr[i]);
            ////}
            ////foreach (var item in obj.GetElements)
            ////{
            ////    Console.WriteLine(item);
            ////}

            ////MyClass myClass = new MyClass();
            ////foreach (var day in myClass)
            ////{
            ////    Console.WriteLine(day);
            ////} 
            #endregion

            #region Predicate

            //Predicate<int> _Even = x => x % 2 == 0;
            //Predicate<int> _Odd = x=> x % 2 != 0;
            //int num = 22;
            //Console.WriteLine($"No : {num} is Odd = {_Odd(num)}, is Even ={_Even(num)}");

            #endregion

            #region Action Delegate
            //Action acton = delegate ()
            //                {
            //                    Console.WriteLine("Hi there!");
            //                };

            //Action actionDel = () => {
            //    Console.WriteLine("Hello");
            //    Display();
            //};
            //actionDel();

            //Action actionDel2 = new Action(Display);
            //actionDel2();
            #endregion

            #region Func<> Delegate
            Func<string> func1 = new Func<string>(Show);
            string str = func1();
            Console.WriteLine(str);

            Func<int, int, int> func2 = new Func<int, int, int>(Sample);
            Console.WriteLine(func2(10,20));

            Func<int, int, bool> func3 = (n1, n2) =>  (n1 + n2) > 20;

            Console.WriteLine(func3(10, 20));
            #endregion
        }
        static void Display()
        {
            Console.WriteLine("Hi there!");
        }
        static string Show()
        {
            return "SHow method output";
        }
        static int Sample(int p1, int p2)
        {
            return p1+p2;
        }
    }

    public class MyClass:IEnumerable
    {
        private string[] days = new string[] { "Mon","Tue","Wed", "Sun"};

        // Helps to create Iterator internally
        public IEnumerator GetEnumerator()
        {
            for (int i = 0; i < days.Length; i++)
            {
                string day = days[i];// 0, 1, 2, 3
                yield return day;
            }
        }
    }
    public class MyCustomCollectionClass
    {
        private ArrayList arr = new ArrayList();

        public ArrayList GetElements
        {
            get { return arr; }
        }

        public void AddElement(object value)
        {
            arr.Add(value);
        }
    }
}
