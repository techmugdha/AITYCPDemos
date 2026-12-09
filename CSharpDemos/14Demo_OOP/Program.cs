namespace _14Demo_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Enter your Database Choice: 1. MySql, 2. Oracle, 3. SqlServer");
                int dbChoice = Convert.ToInt32(Console.ReadLine());

                DataBaseFactory factory = new DataBaseFactory();
                Database obj = factory.GetSomeDatabase(dbChoice);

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
    public abstract class Database
    {
        protected Logger _logger = null;
        protected Database()
        {
            _logger = Logger.GetLogger();
        }
        protected abstract void DoInsert();
        protected abstract void DoUpdate();
        protected abstract void DoDelete();
        protected abstract string GetDatabaseName();

        // Wrapper Methods
        public void Insert()
        { 
            DoInsert();
            _logger.Log($"{GetDatabaseName()} : Insert Op Done!");
        }
        public void Update()
        {
            DoUpdate();
            _logger.Log($"{GetDatabaseName()} : Update Op Done!");
        }

        public void Delete()
        { 
            DoDelete();
            _logger.Log($"{GetDatabaseName()} : Delete Op Done!");
        }
      
    }
    // Factory Design Pattern : A Class / a method which produces other class objects
    public class DataBaseFactory // Factory Class
    {
        public Database GetSomeDatabase(int dbchoice) // Factory Method
        {
            Database obj = null;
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
    public class MySqlDb : Database
    {
        //private Logger _logger = null;
        //public MySqlDb()
        //{
        // _logger = Logger.GetLogger();
        //}
        protected override string GetDatabaseName()
        {
            return "MySql";
        }
        protected override void DoInsert()
        {
            Console.WriteLine("Records inserted in MySql done");
            //_logger.Log("MySql : Insert Op Done!");
        }

        // DRY PRinciple: Do Not Repeat YourSelf Principle
        protected override void DoUpdate()
        {
            Console.WriteLine("Records updated in MySql done");
            //_logger.Log("MySql : Update Op Done!");
        }
        protected override void DoDelete()
        {
            Console.WriteLine("Records deleted in MySql done");
           // _logger.Log("MySql : Delete Op Done!");
        }
    }

    // Single Responsibility Principle: SRP
    public class OracleDb : Database
    {
        //private Logger _logger = null;
        //public OracleDb()
        //{
        //    _logger = Logger.GetLogger();
        //}

        protected override string GetDatabaseName()
        {
            return "Oracle";
        }
        protected override void DoInsert()
        {
            Console.WriteLine("Records inserted in Oracle done");
            //_logger.Log("Oracle : Insert Op Done!");
        }

        // DRY PRinciple: Do Not Repeat YourSelf Principle
        protected override void DoUpdate()
        {
            Console.WriteLine("Records updated in Oracle done");
            //_logger.Log("Oracle : Update Op Done!");
        }
        protected override void DoDelete()
        {
            Console.WriteLine("Records deleted in Oracle done");
            //_logger.Log("Oracle : Delete Op Done!");
        }
    }
    // Single Responsibility Principle: SRP
    public class SqlServerDb : Database
    {
        //private Logger _logger = null;
        //public SqlServerDb()
        //{
        //    _logger = Logger.GetLogger();
        //}
        protected override string GetDatabaseName()
        {
            return "SqlServer";
        }
        protected override void DoInsert()
        {
            Console.WriteLine("Records inserted in SqlServer done");
            //_logger.Log("SqlServer : Insert Op Done!");
        }

        // DRY PRinciple: Do Not Repeat YourSelf Principle
        protected override void DoUpdate()
        {
            Console.WriteLine("Records updated in SqlServer done");
            //_logger.Log("SqlServer : Update Op Done!");
        }
        protected override void DoDelete()
        {
            Console.WriteLine("Records deleted in SqlServer done");
            //_logger.Log("SqlServer : Delete Op Done!");
        }
    }

    public class Logger
    {
        // Fileds
        // Singleton Design Pattern - Single Object per application
        private static Logger _logger = new Logger();
        //private static Logger _logger2 = new Logger();
        //private static Logger _logger3 = new Logger();

        // Ctors
        private Logger()
        {
            //code 
            // we need to write a code which holds txt file creation logic
            Console.WriteLine("Logger object gets created...");
        }

        public static Logger GetLogger()// Factory Method
        {
            return _logger;
        }

        public void Log(string message)
        {
            Console.WriteLine($"Logged -- {message} at {DateTime.Now.ToString()}");
        }
    }
}
