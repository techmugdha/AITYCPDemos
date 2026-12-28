using System.Collections;

namespace _22Demo_Collection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region char [] and string
            //char[] chArr = new char[4];
            //chArr[0] = 'a';
            //String str = new String(chArr);
            //string str1 = "abcd"; 
            #endregion

            #region int[] 
            //int[] numbers = new int[3];
            //numbers[0] = 1;
            //numbers[1] = 2;
            //numbers[2] = 3;
            //for (int i = 0; i < numbers.Length; i++) 
            //{
            //    Console.WriteLine(numbers[i]);
            //} 
            #endregion

            Emp emp1 = new Emp();
            emp1.Id = 1;
            emp1.Name = "Hugh Jackman";
            emp1.Address = "New York";

            #region object[] : Array
            //object[] objArr = new object[5];
            //objArr[0] = 100; // Boxing
            //objArr[1] = "something"; // Type -Casting
            //objArr[2] = true; // Boxing
            //objArr[3] = 23.33; // Boxing
            //objArr[4] = emp1; // Type -Casting

            //for (int i = 0; i < objArr.Length; i++)
            //{
            //    //Console.WriteLine(objArr[i].GetType().ToString());
            //    //if (objArr[i].GetType().ToString() == "System.Int32")
            //    if (objArr[i] is int)
            //    {
            //        // Unbox
            //        int x = Convert.ToInt32(objArr[i]);
            //        Console.WriteLine(x);
            //    }
            //    //if (objArr[i].GetType().ToString() == "System.String")
            //    if (objArr[i] is string)
            //    {
            //        string str = objArr[i].ToString(); // Type- casting
            //        Console.WriteLine(str);
            //    }
            //    if (objArr[i] is bool)
            //    {
            //        bool b = Convert.ToBoolean(objArr[i]);
            //        Console.WriteLine(b);
            //    }
            //    if (objArr[i] is double)
            //    {
            //        double d = Convert.ToDouble(objArr[i]);
            //        Console.WriteLine(d);
            //    }
            //    //if (objArr[i].GetType().ToString() == "_22Demo_Collection.Emp")
            //    if (objArr[i] is Emp)
            //    {
            //        // Type-casting
            //        Emp e = objArr[i] as Emp;
            //        Console.WriteLine($"Id = {e.Id}, Name= {e.Name}, Address= {e.Address}");
            //    }
            //} 
            #endregion


            #region ArrayList demo : Non - Generic Collection
            //ArrayList arr = new ArrayList();
            //arr.Add(100);
            //arr.Add(emp1);
            //arr.Add(23.33);
            //for (int i = 0; i < arr.Count; i++)
            //{
            //    if (arr[i] is int)
            //    {
            //        int x = Convert.ToInt32(arr[i]);
            //        Console.WriteLine(x);
            //    }
            //    if (arr[i] is double)
            //    {
            //        double x = Convert.ToDouble(arr[i]);
            //        Console.WriteLine(x);
            //    }
            //    if (arr[i] is Emp)
            //    {
            //        Emp e = arr[i] as Emp;
            //        Console.WriteLine($"Id = {e.Id}, Name= {e.Name}, Address= {e.Address}");
            //    }
            //} 
            #endregion

            #region Hashtable : Non-Generic Collection 
            //Hashtable ht = new Hashtable();
            //ht.Add(1, 100);
            //ht.Add(2, 23.33);
            //ht.Add(3, emp1);

            //foreach (object key in ht.Keys)
            //{
            //    Console.WriteLine(key);
            //    //Console.WriteLine(ht[key]);
            //    if (ht[key] is Emp)
            //    {
            //        Emp e = ht[key] as Emp;
            //        Console.WriteLine($"{e.Name}");
            //    }
            //}
            //foreach (object val in ht.Values)
            //{
            //    if (val is Emp)
            //    {
            //        Emp e = val as Emp;
            //        Console.WriteLine($"{e.Name}");
            //    }
            //    else
            //    {
            //        Console.WriteLine(val);
            //    }

            //} 
            #endregion

            #region Stack
            //Stack st = new Stack();
            //st.Push(100);
            //st.Push(200);
            //st.Push(300);
            //int count = st.Count;
            //for (int i = 0; i < count; i++)
            //{
            //    Console.WriteLine(st.Pop());
            //} 
            #endregion

            #region Queue : Non -Generic
            //Queue queue = new Queue();
            //queue.Enqueue(100);
            //queue.Enqueue(200);
            //queue.Enqueue(300);

            //int count = queue.Count;
            //for (int i = 0; i < count; i++)
            //{
            //    Console.WriteLine(queue.Dequeue());
            //} 
            #endregion


            // Generic Collections

        }
    }
    public class Emp
    {
        private int _Id;
        private string _Name;
        private string _Address;

        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }
        public int Id
        {
            get { return _Id; }
            set { _Id = value; }
        }

    }
}
