namespace _25Demo_FileIO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = @"D:\2026\DotNet\AITYCPDemos\CSharpDemos\25Demo_FileIO\Data\mydata1.txt";
            //string filePath1 = @"D:\2026\DotNet\AITYCPDemos\CSharpDemos\25Demo_FileIO\Data\mydata1.txt";

            Emp emp = new Emp();
            emp.Id = 11;
            emp.Name = "Hugh Jackman";

            #region StreamWriter
            //FileStream fs = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.Write);

            //StreamWriter write = new StreamWriter(fs);
            //write.WriteLine("This is File IO demo application for creating txt file");
            //write.WriteLine("\nGood Morning");
            ////write.Write(emp);

            //write.Flush();
            //write.Close();
            //fs.Close();
            //Console.WriteLine("Done");
            #endregion

            #region StreamReader
            //FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);

            //StreamReader reader = new StreamReader(fs);

            //string data = reader.ReadToEnd();

            //reader.Close();
            //fs.Close();

            //Console.WriteLine(data); 
            #endregion
        }
    }

    public class Emp
    {
        private int _Id;
        private string _Name;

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

    }
}
