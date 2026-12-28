using System;
using System.Linq;

namespace _37Demo_CShapFeatures
{
    public delegate bool MyDelegate(int no);
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Normal Call to Check Method
            //int no = 2;
            //bool result = Check(no);
            //if (result)
            //{
            //    Console.WriteLine($"{no} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is less than 10");
            //}
            #endregion

            #region Using MyDelegate
            //MyDelegate del = new MyDelegate(Check);
            //int no = 2;
            //bool result = del(no);
            //if (result)
            //{
            //    Console.WriteLine($"{no} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is less than 10");
            //}
            #endregion

            #region Anonymous Type Methods
            //MyDelegate del = delegate (int num)
            //                                {
            //                                    return num > 10;
            //                                };
            //int no = 22;
            ////bool result = del(no);
            ////if (result)
            //if (del(no))
            //{
            //    Console.WriteLine($"{no} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is less than 10");
            //}

            //MyDelegate del2 = delegate (int num)
            //{
            //    return num % 2 == 0;
            //};
            //int no1 = 22;
            //if (del2(no1))
            //{
            //    Console.WriteLine($"{no1} is Even");
            //}
            //else
            //{
            //    Console.WriteLine($"{no1} is Odd");
            //}
            #endregion

            #region Predicate delegate 
            //Predicate<int> del = delegate (int num)
            //{
            //    return num > 10;
            //};
            //int no = 22;
            //if (del(no))
            //{
            //    Console.WriteLine($"{no} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is less than 10");
            //}

            //Predicate<int> del2 = delegate (int num)
            //{
            //    return num % 2 == 0;
            //};
            //int no1 = 22;
            //if (del2(no1))
            //{
            //    Console.WriteLine($"{no1} is Even");
            //}
            //else
            //{
            //    Console.WriteLine($"{no1} is Odd");
            //}
            #endregion

            #region Delegate with Lambda Expression
            //// => goes to operator
            //MyDelegate del = num => num > 10;

            //int no = 22;
            //if (del(no))
            //{
            //    Console.WriteLine($"{no} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is less than 10");
            //}
            //// Predicate is in-built delegate which always points to a method which checks some condition and returns true/ false - boolean kind of output
            //Predicate<int> del2 = num=> num % 2 == 0;
            //int no1 = 22;
            //if (del2(no1))
            //{
            //    Console.WriteLine($"{no1} is Even");
            //}
            //else
            //{
            //    Console.WriteLine($"{no1} is Odd");
            //}
            #endregion

            #region Extention Methods
            //// Extending in-built Data Types functionalities by writting specific classes using below Rules:
            //// To create Extension menthod:
            //// 1. Declare a static class
            //// 2. Declare a static method
            //// 3. Write 'this' keyword in front of that paramaeter which datatype functionality you want to extend!
            //// 4. Please NOte: this should always be a first parameter to the method.
            //// 5. We can pass other parametrs after this paarameter.
            ///

            #region ConvertToList Method
            //string[] days = {"MOn", "Tue", "Wed", "Thu" };

            //List<string> lstDays = days.ConvertToList();
            //foreach (var day in lstDays)
            //{
            //    Console.WriteLine(day);
            //}

            //int[] nums = { 1,2,3,4,5 };

            //List<int> lstnums = nums.ConvertToList();
            //foreach (var no in lstnums)
            //{
            //    Console.WriteLine(no);
            //} 
            #endregion


            #region MySelect / MyWhere methods

            Emp[] allEmps = new Emp[] {
            new Emp(){ Id=1,Name="Ganesh",Address="Pune" },
             new Emp(){ Id=2,Name="Suresh",Address="Panji" },
              new Emp(){ Id=3,Name="Ramesh",Address="Patna" },
              new Emp(){ Id=4,Name="Jignesh",Address="Mumbai" },
              new Emp(){ Id=5,Name="Prathmesh",Address="Goa" },
            };

            List<Emp> lstempsCollection = allEmps.MySelect();
            //foreach (var emp in lstempsCollection)
            //{
            //    emp.GetEmpDetails();
            //}

           //var FiletredEmpData =  lstempsCollection.MyWhere();

            var FiletredEmpData = allEmps.MySelect().MyWhere();
            foreach (var emp in FiletredEmpData)
            {
                emp.GetEmpDetails();
            }

            //allEmps.MySelect().MyWhere()
            #endregion
            #endregion

            //static bool Check(int num)
            //{
            //    return num > 10;
            //}
            static bool CheckForEven(int num)
            {
                return num % 2 == 0;
            }
        }
        
    }
    public class Emp
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public void GetEmpDetails()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Address: {Address}");
        }
    }
    public static class MyExtensionClass
    {
        //public static T MySum<T>(this IEnumerable<T> arr) 
        //{
        //}
        public static List<T> ConvertToList<T>(this IEnumerable<T> arr)
        {
            List<T> lst = new List<T>();
            foreach (var item in arr)
            {
                lst.Add(item);
            }

            return lst;
        }

        public static List<T> MySelect<T>(this IEnumerable<T> arr)
        {
            List<T> lst = new List<T>();
            foreach (var item in arr)
            {
                lst.Add(item);
            }

            return lst;
        }

        public static List<Emp> MyWhere(this List<Emp> arr)
        {
            List<Emp> lst = new List<Emp>();
            Console.WriteLine("Enter city name: ");
            string city = Console.ReadLine();
            foreach (var emp in arr)
            {
                //if (emp.Address.ToLower().StartsWith("p"))
                //if(emp.Address.ToLower() == city)
                if (emp.Address.ToLower().StartsWith(city.ToLower()))
                {
                    lst.Add(emp);
                }
            }

            return lst;
        }

    }
}

