using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace _27Demo_XMLSerialization
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = @"D:\2026\DotNet\AITYCPDemos\CSharpDemos\27Demo_XMLSerialization\Data\empData.xml";

            string filePath1 = @"D:\2026\DotNet\AITYCPDemos\CSharpDemos\27Demo_XMLSerialization\Data\empData.json";

            Emp emp = new Emp();
            emp.Id = 1;
            emp.Name = "Hugh Jackman";
            emp.Address = "NYC";

            #region write XML

            //FileStream fs = null;
            //if (File.Exists(filePath))
            //{
            //    fs = new FileStream(filePath, FileMode.Append, FileAccess.Write);
            //}
            //else
            //{
            //    fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            //}

            //Type empType = emp.GetType();
            //XmlSerializer xs = new XmlSerializer(empType);
            //xs.Serialize(fs, emp);

            //fs.Close();
            //Console.WriteLine("Done");

            #endregion

            #region Read XML

            //FileStream fs = null;
            //if (File.Exists(filePath))
            //{
            //    fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            //}
            //else
            //{
            //    Console.WriteLine("File does not exisit!");
            //}

            ////Type empType = emp.GetType();
            //XmlSerializer xs = new XmlSerializer(typeof(Emp));
            //Emp emp1 =  xs.Deserialize(fs) as Emp;

            //fs.Close();
            //emp1.GetDetails();

            #endregion

            #region write JSON

            //FileStream fs = null;
            //if (File.Exists(filePath1))
            //{
            //    fs = new FileStream(filePath1, FileMode.Append, FileAccess.Write);
            //}
            //else
            //{
            //    fs = new FileStream(filePath1, FileMode.Create, FileAccess.Write);
            //}


            //JsonSerializer.Serialize(fs, emp);

            //fs.Close();
            //Console.WriteLine("Done");

            #endregion

            #region Read JSON

            //FileStream fs = null;
            //if (File.Exists(filePath1))
            //{
            //    fs = new FileStream(filePath1, FileMode.Open, FileAccess.Read);
            //}
            //else
            //{
            //    Console.WriteLine("File does not exisit!");
            //}

            //Emp emp1 = JsonSerializer.Deserialize<Emp>(fs);
           
            //fs.Close();
            //emp1.GetDetails();

            #endregion
        }
    }
    public class Emp
    {
        private int _Id;
        private string _Name;
        private string _Address;
        public int Id
        {
            get { return _Id; }
            set { _Id = value; }
        }
        [XmlIgnore]
        [JsonIgnore]
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }
        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }
        public void GetDetails()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Address: {Address}");
        }
    }
}
