namespace _36Demo_CSharpFeatures
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Partial Class
            //CMath cmath = new CMath();
            // cmath.Add(2, 3);
            // cmath.Sub(10, 2); 
            #endregion

            #region Nullable Types 
            //int x = 100;
            //Console.WriteLine(x.GetType().ToString());

            //// value types can not be assigned with null, we get exception at compile time
            //// y is of Nullable type (? is sort hand syntax)

            //int? y = null;
            //Console.WriteLine(y.GetType().ToString());

            //Nullable<int> num = null;
            //Nullable<int> no = 1000;

            //double? salary = null;
            #endregion

            #region Collection Initializer
            //int[] arr = new int[30];
            //arr[0] = 1;
            //arr[1] = 2;
            //arr[2] = 3;
            //arr[3] = 4;
            //arr[4] = 5;

            //int[] arr = new int[] {1,2,3,4,5,6 };
            //int[] numbers = {1,2,3,4,5,6,7,8 };
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.WriteLine(numbers[i]);
            //}
            #endregion

            #region Auto - Properties
            //Emp emp = new Emp();
            //emp.Id = 1;
            //emp.Name = "Ron";
            //emp.Dept = "IT";
            //emp.Salary = 5000000;
            //Console.WriteLine($"{emp.Salary} - {emp.Name}");
            #endregion

            #region Object Initializer
            // Instead of writting overloaded ctors mannually, you ask compiler to gerate the code base on {} object initializer syntax.

            //Emp emp1 = new Emp() { Id = 11 , Name = "Hugh Jackman"};
            //Console.WriteLine($"Id: {emp1.Id}, Name= {emp1.Name}");

            //Emp emp2 = new Emp() {Name = "Hugh Jackman" , Salary = 234567};
            //Console.WriteLine($"Salary: {emp2.Salary}, Name= {emp2.Name}");

            #endregion

            #region Implicit Type + Anonymous Types(Class without names)

            // Limitations of var type: 
            // var is always local scope variable
            // var can not be declared without initialization.
            // because var - implicite types gets defination at compile time only.
            // var can not be used as parameter type to a method
            // for e.g :  public void Add(var x, var y) - not allowed
            // var can not be used as return type of a method

            // Anonymous Types
            //Emp emp = new Emp() { Id = 11, Name = "Hugh Jackman", Dept ="IT"};
            //Console.WriteLine(emp.GetType().ToString());

            //var emp1 = new Emp() { Id = 11, Name = "Hugh Jackman", Dept = "IT" };
            //Console.WriteLine(emp1.GetType().ToString());

            //var emp2 = new Emp() {Name="Ron", Id = 11 };
            //Console.WriteLine(emp2.GetType().ToString());

            //var v1 = new { Name = "Ron", Id = 11 };
            //Console.WriteLine(v1.GetType().ToString());

            //var v2 = new { Name = "Jack", Id = 111 };
            //Console.WriteLine(v2.GetType().ToString());

            //var v3 = new { Id = 1111, Name = "Bill" };
            //Console.WriteLine(v3.GetType().ToString());

            //var v4 = new { Id = 11.211, Name = "Bill" };
            //Console.WriteLine(v4.GetType().ToString());
            //var x = "50";

            //List<string> days = new List<string>(){ "Mon", "Tue", "Wed"};
            //foreach (var day in days)
            //{
            //    Console.WriteLine(day);
            //}

            // Anonymous Types : Object Initializer, Implicit Type, Auto-Properties 
            //var v5 = new { Id = 2, Address = "Pune", Pincode = 411041 };

            #endregion

            //int[] array = { 1, 2, 3 ,2, 6, 1};
            
            //int maxNo = array.Max();
            //Console.WriteLine(maxNo);

            //int sum = array.Sum();
            //Console.WriteLine(sum);

            //string[] words = { "one", "blue", "sum"};

            //string strMax = words.Max();
            //Console.WriteLine(strMax);

            //int strSum = words.Sum(); // This is wrong

            //-------------------------------------------

            //Demo demo = new Demo();
            //var list = demo.MyToList(array);
            //foreach (int no in list)
            //{
            //    Console.WriteLine(no);
            //}

            //----------------------------------

            //Demo demo = new Demo();

            Console.WriteLine("Enter your email id: ");
            string? email = Console.ReadLine();

            //if (CheckForValidEmail(email))
            //if (demo.CheckForValidEmail(email))
            //if (Demo.CheckForValidEmail(email,10))
            if (email.CheckForValidEmail(10))
            {
                Console.WriteLine("Valid Email Id");
            }
            else
            {
                Console.WriteLine("InValid Email Id");
            }

            int[] numbers = { 1, 2, 3, 4, 5 };
            List<int> nos = numbers.MyToList();
            foreach (var item in nos)
            {
                Console.WriteLine(item);
            }
        }

       
    }

    public static class Demo
    {
        public static List<int> MyToList(this int[] arr)
        {
            List<int> lst = new List<int>();

            for (int i = 0; i < arr.Length; i++)
            {
                lst.Add(arr[i]);
            }

            return lst;
        }

        public static bool CheckForValidEmail(this string emailid, int x)
        {
            Console.WriteLine(x);
            // some operation
            //if (emailid.Contains("@"))
            return emailid.Contains("@");
        }
    }
    public class Emp
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Dept { get; set; }
        public double? Salary { get; set; }

        #region Overloaded Ctors.
        //public Emp()
        //{

        //}
        //public Emp(string dept, double sal)
        //{
        //    Dept = dept;
        //    Salary = sal;
        //}
        //public Emp(int id ,string nm, string dept, double sal)
        //{
        //    Id = id;
        //    Name = nm;
        //    Dept = dept;
        //    Salary = sal;
        //} 
        #endregion
    }
}
