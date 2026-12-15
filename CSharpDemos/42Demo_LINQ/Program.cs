using System.Net;
using System.Xml.Linq;

namespace _42Demo_LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Emp> allEmps = new List<Emp>() {
                new Emp(){ Id = 11, Name="Ganesh", Address="Pune"},
                new Emp(){ Id = 12, Name="Prathamesh", Address="Mumbai"},
                new Emp(){ Id = 13, Name="Suresh", Address="Patna"},
                new Emp(){ Id = 14, Name="Jignesh", Address="Malad"},
                new Emp(){ Id = 15, Name="Sarvesh", Address="Padharpur"},
                new Emp(){ Id = 16, Name="Mahesh", Address="Pune"},
                new Emp(){ Id = 17, Name="Dinesh", Address="Mulund"},
                new Emp(){ Id = 18, Name="Vighnesh", Address="Panji"},
                new Emp(){ Id = 19, Name="Nagesh", Address="MP"},
                new Emp(){ Id = 20, Name="Rupesh", Address="UP"},
            };

            #region C# function code 

            //Console.WriteLine("Enter a city: ");
            //string city = Console.ReadLine().ToLower();

            //Func<Emp,bool> del = emp => emp.Address.ToLower().StartsWith(city);

            //var filteredEmpData = new List<Emp>();

            //foreach (var emp in allEmps)
            //{
            //    if (del(emp))
            //    {
            //        filteredEmpData.Add(emp);
            //    }
            //}

            //foreach (var emp in filteredEmpData)
            //{
            //    emp.GetEmpDetails();
            //}
            #endregion


            #region LINQ with built - in Extention Methods
            //Console.WriteLine("Enter a city: ");
            //string city = Console.ReadLine().ToLower();

            //var filteredEmpData = allEmps.Where(emp => emp.Address.ToLower().StartsWith(city)).Select(emp => emp);

            //foreach (var emp in filteredEmpData)
            //{
            //    emp.GetEmpDetails();
            //}
            #endregion


            #region LINQ : Language Intergrated Query
            //// LINQ To Collection
            //Console.WriteLine("Enter a city: ");
            //string city = Console.ReadLine().ToLower();

            ////var filteredEmpData = (from emp in allEmps
            ////                       select emp);

            //// Lazy - Loading / Delayed Execution of LINQ Queries:
            ////LINQ queries will get fired when you will start using it.
            ////// This is just declaration of LINQ Query
            ////var filteredEmpData = (from emp in allEmps
            ////                       where emp.Address.ToLower().StartsWith(city)
            ////                       select emp);

            //// This is just declaration of LINQ Query and firing LINQ with .ToList() method
            //var filteredEmpData = (from emp in allEmps
            //                       where emp.Address.ToLower().StartsWith(city)
            //                       select emp).ToList();

            //allEmps.Add(new Emp() { Id = 21, Name = "Shivesh", Address = "Punjab" });

            ////// This is just usage of LINQ Query
            //foreach (var emp in filteredEmpData)
            //{
            //    emp.GetEmpDetails();
            //}
            #endregion

            #region LINQ : with Holder Class
            //// LINQ To Collection
            //Console.WriteLine("Enter a city: ");
            //string city = Console.ReadLine().ToLower();

            //var filteredEmpData = (from emp in allEmps
            //                       where emp.Address.ToLower().StartsWith(city)
            //                       select new Holder() {HName=emp.Name, HAddress=emp.Address }).ToList();


            //foreach (var emp in filteredEmpData)
            //{
            //    emp.GetEmpDetails();
            //}
            #endregion

            #region LINQ : with Holder Class
            // LINQ To Collection
            //Console.WriteLine("Enter a city: ");
            //string city = Console.ReadLine().ToLower();

            //var filteredEmpData = (from emp in allEmps
            //                       where emp.Address.ToLower().StartsWith(city)
            //                       select new { A_Name = emp.Name, A_Address = emp.Address }).ToList();

            //foreach (var t in filteredEmpData)
            //{
            //    Console.WriteLine($"Name: {t.A_Name}, Address: {t.A_Address}");
            //}

            //-------------------------------------------

            // Tuples
            //var filteredEmpData = (from emp in allEmps
            //                    where emp.Address.ToLower().StartsWith(city)
            //                    select (emp.Name,emp.Address)).ToList();


            //        foreach (var emp in filteredEmpData)
            //        {
            //            Console.WriteLine($"Name: {emp.Name}, Address: {emp.Address}");
            //        }
            #endregion

            int[] arr = { 1,5,2,8,3,6,4,10,9};
            var numbers = (from no in arr
                          
                           where (no % 2 ==0) orderby no descending
                                
                           select no);

            foreach (var no in numbers)
            {
                Console.WriteLine(no);
            }
        }
    }
    public class Holder
    {
        public string HName { get; set; }
        public string HAddress { get; set; }
        public void GetEmpDetails()
        {
            Console.WriteLine($"Name: {HName}, Address: {HAddress}");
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
}
