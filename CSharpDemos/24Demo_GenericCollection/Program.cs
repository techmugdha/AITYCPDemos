using System.Collections;

namespace _24Demo_GenericCollection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region List<int>
            //List<int> lst = new List<int>();
            //lst.Add(1);
            //lst.Add(2);
            //lst.Add(3);

            //for (int i = 0; i < lst.Count; i++)
            //{
            //    Console.WriteLine(lst[i]);
            //} 
            #endregion

            Emp emp1 = new Emp();
            emp1.Id = 1;
            emp1.Name = "John";
            emp1.Address = "Pune"; 
            Emp emp2 = new Emp();
            emp2.Id = 2;
            emp2.Name = "Alice";
            emp2.Address = "Patna";

            #region List<Emp>
            //List<Emp> emps = new List<Emp>();
            //emps.Add(emp1);
            //emps.Add(emp2);
            //for (int i = 0; i < emps.Count; i++)
            //{
            //    Console.WriteLine(emps[i].GetEmpDetails());
            //} 
            #endregion

            Dictionary<int,Emp> allEmps = new Dictionary<int,Emp>();

            allEmps.Add(1, emp1);
            allEmps.Add(2, emp2);

            foreach (int key in allEmps.Keys)
            {
                Console.WriteLine(allEmps[key].GetEmpDetails());
            }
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
        public string GetEmpDetails()
        {
            return $"Id: {Id}, Name: {Name}, Address: {Address}";
        }
    }
}
