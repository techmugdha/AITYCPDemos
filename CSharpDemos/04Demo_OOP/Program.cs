namespace _04Demo_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Input, Output and Type convertion
            //Console.WriteLine("Enter a 1st number: ");
            //int n1 = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("Enter a 2nd number: ");
            //int n2 = Convert.ToInt32(Console.ReadLine());

            //int sum = n1 + n2;
            //string op= string.Format("Sum = {0}",sum);

            //Console.WriteLine(op);
            //Console.WriteLine($"Addition = {sum}"); 
            #endregion

            #region Data Types Demo1

            //int x = 10;
            //double d = 23.33;
            //string str = "something";
            //char ch = 'a';
            //bool isTrue = true;
            //Console.WriteLine($"X = {x}, d = {d}");
            //string op2= string.Format("X ={0} , d={1}, ch ={2}, isTrue ={3}",x,d,ch,isTrue);
            //Console.WriteLine(op2);

            #endregion

            #region Data Types input from user
            //Console.WriteLine("Enter double no: ");
            //double d1 = Convert.ToDouble(Console.ReadLine());
            //Console.WriteLine("Enter your name: ");
            //string ip = Console.ReadLine();
            //Console.WriteLine("Enter true or false: ");
            //bool input = Convert.ToBoolean(Console.ReadLine());
            //Console.WriteLine($"{d1}, {ip}, {input}");
            #endregion

            #region Boxing, Unboxing, Type Casting

            //double d3 = 33.456;

            //int num = Convert.ToInt32(d3); // type casting: value to value type
            //Type d3_type = d3.GetType();

            //Console.WriteLine(d3_type);
            //Console.WriteLine(num.GetType().ToString());

            //// Boxing:  value types getting boxed into reference types
            //object obj = num;// value to Refernce type convertion
            //Console.WriteLine(obj);
            //Console.WriteLine(obj.GetType().ToString());

            //string str = "abcd";
            //// TYpe casting: Reference to reference types
            //object obj2 = str;
            //Console.WriteLine(obj2);
            //Person person = new Person();
            //object obj4 = person;// TYpe casting: Reference to reference types

            ////Person p1 = (Person)obj4;
            //Person p1 = obj4 as Person;


            //// Unboxing: reference type to value type
            //int num2 = Convert.ToInt32(obj);
            #endregion

            #region Inheritance

            Emp emp = new Emp();
            emp.Show();
            emp.M1("Bob");

            Person person = new Emp();
            person.Show();
            #endregion
        }
    }

    public class Person
    {
        public void M1()
        {
            Console.WriteLine("Person : M1");

        }
        public void Show()
        {
            Console.WriteLine("PErson: show()");
        }
    }
    public class Emp: Person
    {
        // Shadowing
        public new void Show()
        { 
            Console.WriteLine("Emp: show()");
        }

        public void M1(string name)
        {
            Console.WriteLine($"Emp : M1 {name}");

        }
    }
}
