namespace _06Demo_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Emp empObj = new Emp();
            SpecialEmp emp = new SpecialEmp("It", 33, "Bob","Pune");
            emp.WrapperMEthodForDisplay();
        }
    }
    public class Emp
    {
        // Fields
        public int _Id;
        public string _Name;
        public string _Address;

        // Constructors
        public Emp() // Parameterless ctor
        {
            _Id = 1;
            _Name ="Test";
            _Address = "Mumbai";
        }
        public Emp(int id , string nm)
        {
            _Id = id;
            _Name = nm;
        }
        public Emp(int id, string nm, string add)
        {
            _Id = id;
            _Name = nm;
            _Address = add;
        }
        public Emp(string nm, string add)
        {
            _Name = nm;
            _Address = add;
        }

        public void Display()
        {
            Console.WriteLine("Display");
        }
    }

    public class SpecialEmp : Emp 
    {
        public string _Dept;

        // Ctor MApping /  ctor Channing
        public SpecialEmp(string dept, int id, string n, string a) :base(id,n,a)
        {
            _Dept = dept;
        }

        public void WrapperMEthodForDisplay()
        {
            //base.Display();
            Display();
        }
    }
}
