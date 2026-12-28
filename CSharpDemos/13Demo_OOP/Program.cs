namespace _13Demo_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {

            while (true)
            {
                Console.WriteLine("Choose Report type: 1. PDF, 2. DocX, 3. Excel, 4. XML, 5. JSON");
                int reportChoice = Convert.ToInt32(Console.ReadLine());

                ReportFactory factory = new ReportFactory();
                Report somereport = factory.GetSomeReport(reportChoice);

                somereport.GenerateReport();

                Console.WriteLine("Do you want to continue? y/n");
                string ynCh = Console.ReadLine().ToLower();
                if (ynCh == "n") { break; }
            }
        }
    }
    public class ReportFactory
    {
        public Report GetSomeReport(int ch)
        {
            Report report = null;
            switch (ch)
            {
                case 1:
                    report = new PDF();
                    break;
                case 2:
                    report = new DocX();
                    break;
                case 3:
                    report = new Excel();
                    break;
                case 4:
                    report = new XML();
                    break;
                case 5:
                    report = new JSON();
                    break;
                default:
                    report = null;
                    break;
            }
            return report;
        }
    }
    public abstract class Report
    {
        protected abstract void Parse();
        protected abstract void Validate();
        protected abstract void Save();
        public virtual void GenerateReport()
        {
            Parse();
            Validate();
            Save();
        }
    }
    public abstract class SpecialReport : Report
    {
        protected abstract void ReValidate();
        public override void GenerateReport()
        {
            Parse();
            Validate();
            ReValidate();
            Save();
        }
    }

    public class PDF : Report
    {
        protected override void Parse()
        {
            Console.WriteLine("PDF Parsed!");
        }
        protected override void Validate()
        {
            Console.WriteLine("PDF Validated!");
        }
        protected override void Save()
        {
            Console.WriteLine("PDF Saved!");
        }

    }
    public class DocX : Report
    {
        protected override void Parse()
        {
            Console.WriteLine("DocX Parsed!");
        }
        protected override void Validate()
        {
            Console.WriteLine("DocX Validated!");
        }
        protected override void Save()
        {
            Console.WriteLine("DocX Saved!");
        }

    }
    public class Excel : Report
    {
        protected override void Parse()
        {
            Console.WriteLine("Excel Parsed!");
        }
        protected override void Validate()
        {
            Console.WriteLine("Excel Validated!");
        }
        protected override void Save()
        {
            Console.WriteLine("Excel Saved!");
        }
    }

    public class XML : SpecialReport
    {
        protected override void Parse()
        {
            Console.WriteLine("XML Parsed!");
        }
        protected override void Validate()
        {
            Console.WriteLine("XML Validated!");
        }
        protected override void ReValidate()
        {
            Console.WriteLine("XML Re -Validated!");
        }
        protected override void Save()
        {
            Console.WriteLine("XML Saved!");
        }

    }
    public class JSON : SpecialReport
    {
        protected override void Parse()
        {
            Console.WriteLine("JSON Parsed!");
        }
        protected override void Validate()
        {
            Console.WriteLine("JSON Validated!");
        }
        protected override void ReValidate()
        {
            Console.WriteLine("JSON Re -Validated!");
        }
        protected override void Save()
        {
            Console.WriteLine("JSON Saved!");
        }
    }
}
