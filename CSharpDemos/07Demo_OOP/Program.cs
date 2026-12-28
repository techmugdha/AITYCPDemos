using System.ComponentModel.DataAnnotations;

namespace _07Demo_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Emp emp = new Emp();
            Console.WriteLine("Enter is Active Emp?: ");
            emp.IsActive = Convert.ToBoolean(Console.ReadLine());
            //if (ip)
            //{
            //    emp.IsActive = true;
            //}

            //Console.WriteLine("Enter Id: ");
            //emp.Id = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine(emp.Id);

            //Console.WriteLine("Enter name : ");
            //emp.Name = Console.ReadLine();
            //if (emp.Name != null)
            //{
            //    Console.WriteLine(emp.Name);
            //}
            //else
            //{
            //    Console.WriteLine("Name should be Hugh Jackman Only");
            //}


            //Console.WriteLine("Enter address : ");
            //emp.Address = Console.ReadLine();
            //Console.WriteLine(emp.Address);

            //int id = Convert.ToInt32(Console.ReadLine());
            //emp.Id = id;
            //int empid = emp.Id;
            //Console.WriteLine(empid);



            #region Old way to call getter, setters
            //emp.set_Id(id);
            //emp.set_Name(nm);
            //emp.set_Address(add);
            //Console.WriteLine(emp.get_Id());
            //Console.WriteLine(emp.get_Name());
            //Console.WriteLine(emp.get_Address()); 
            #endregion

        }
    }
    public class Emp
    {
        // Fields
        private int _Id;
        private string _Name;
        private string _Address;
        private bool _IsActive;// only setter
        private string[] _Projects = new string[] { "UIProj", "WebProj" };// only getter 
        //private MyClass _MyClass;

        //public MyClass MyClassObj
        //{
        //    get { return new MyClass(); }
        //}

        #region Getter, Setter Old Way
        //public void set_Id(int id) 
        //{
        //   _Id = id;
        //}
        //public int get_Id() 
        //{
        //    return _Id;
        //}
        //public void set_Name(string nm)
        //{
        //    _Name = nm;
        //}
        //public string get_Name()
        //{
        //    return _Name;
        //}
        //public void set_Address(string add)
        //{
        //    _Address = add;
        //}
        //public string get_Address()
        //{
        //    return _Address;
        //} 
        #endregion

        // Property / Properties: Instead of we writting getter and setter methods mannually, compiler generates same methods internally by analyzing property block, at the time of compilation. So that we can have more readable UI/ claen code.
        // Syntax:
        //AccessModifier DataType PropertyName
        //{
        //    set 
        //    {
        //        _PrivateMemeber = value;
        //    }
        //    get 
        //    {
        //        return _PrivateMemeber;
        //    }
        //}

        #region Properties
        public int Id
        {
            set
            {
                _Id = value;
            }
            get
            {
                return _Id;
            }
        }

        public string Name
        {
            set
            {
                if (value == "Hugh Jackman")
                {
                    _Name = value;

                }
                else
                {
                    _Name = null;
                }
            }
            get
            {
                return $"Mr./Mrs. {_Name}";
            }
        }
        public string Address
        {
            set { _Address = value; }
            get { return _Address; }
        }

        public bool IsActive
        {
            set
            {
                _IsActive = value;
                if (_IsActive)
                {
                    for (int i = 0; i < _Projects.Length; i++)
                    {
                        Console.WriteLine(Projects[i]);
                    }
                }
            }
        }
        public string[] Projects
        {
            get { return _Projects; }
        }
        #endregion

    }
    public class MyClass
    {

    }

}
