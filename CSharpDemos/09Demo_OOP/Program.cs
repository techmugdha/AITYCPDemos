namespace _09Demo_OOP
{
    // SRP: Single Responsibility PRinciple
    // DRY : Do Not Repeat Yourself
    // Factory Design Pattern
    // Why Interface:
    // 1. Template
    // 2. Forcefull Implementation
    // 3. To avoid TypeCasting realted overloads
    internal class Program
    {
        // Buissness Presentation Logic / UI Logic
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Enter your Database Choice: 1. MySql, 2. Oracle, 3. SqlServer");
                int dbChoice = Convert.ToInt32(Console.ReadLine());

                DataBaseFactory factory = new DataBaseFactory();
                IDatabase obj = factory.GetSomeDatabase(dbChoice);

                if (obj != null)
                {
                    Console.WriteLine("Which Db operation you want to perfom? : 1. Insert, 2. Update, 3. Delete");
                    int opChoice = Convert.ToInt32(Console.ReadLine());

                    switch (opChoice)
                    {
                        case 1:
                            obj.Insert();
                            break;
                        case 2:
                            obj.Update();
                            break;
                        case 3:
                            obj.Delete();
                            break;
                        default:
                            Console.WriteLine("Invalid Db Operation Choice");
                            break;
                    }
                }


                Console.WriteLine("Do you want to constine? y/n");
                string ynChoice = Console.ReadLine().ToLower();
                if (ynChoice == "n")
                {
                    break;
                }
            }
        }



    }
    public interface IDatabase
    {
        void Insert();
        void Update();
        void Delete();
    }
    // Factory Design Pattern : A Class / a method which produces other class objects
    public class DataBaseFactory // Factory Class
    {
        public IDatabase GetSomeDatabase(int dbchoice) // Factory Method
        {
            IDatabase obj = null;
            switch (dbchoice)
            {
                case 1:
                    obj = new MySqlDb();
                    break;
                case 2:
                    obj = new OracleDb();
                    break;
                case 3:
                    obj = new SqlServerDb();
                    break;
                default:
                    obj = null;
                    break;
            }
            return obj;
        }
    }

    // Single Responsibility Principle: SRP
    public class MySqlDb : IDatabase
    {
        public void Insert()
        {
            Console.WriteLine("Records inserted in MySql done");
        }

        // DRY PRinciple: Do Not Repeat YourSelf Principle
        public void Update()
        {
            Console.WriteLine("Records updated in MySql done");
        }
        public void Delete()
        {
            Console.WriteLine("Records deleted in MySql done");
        }
    }

    // Single Responsibility Principle: SRP
    public class OracleDb : IDatabase
    {
        public void Insert()
        {
            Console.WriteLine("Records inserted in Oracle done");
        }

        // DRY PRinciple: Do Not Repeat YourSelf Principle
        public void Update()
        {
            Console.WriteLine("Records updated in Oracle done");
        }
        public void Delete()
        {
            Console.WriteLine("Records deleted in Oracle done");
        }
    }
    // Single Responsibility Principle: SRP
    public class SqlServerDb : IDatabase
    {
        public void Insert()
        {
            Console.WriteLine("Records inserted in SqlServer done");
        }

        // DRY PRinciple: Do Not Repeat YourSelf Principle
        public void Update()
        {
            Console.WriteLine("Records updated in SqlServer done");
        }
        public void Delete()
        {
            Console.WriteLine("Records deleted in SqlServer done");
        }
    }
}
