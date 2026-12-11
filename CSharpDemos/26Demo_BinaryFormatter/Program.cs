using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace _26Demo_BinaryFormatter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = @"D:\2026\DotNet\AITYCPDemos\CSharpDemos\25Demo_FileIO\Data\empData.txt";

            Emp emp = new Emp();
            emp.Id = 11;
            emp.Name = "Hugh Jackman";
            emp.Address = "NYC";

            #region Write 

            //FileStream fs = null;
            //if (File.Exists(filePath))
            //{
            //    fs = new FileStream(filePath, FileMode.Append, FileAccess.Write);
            //}
            //else
            //{
            //    fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            //}

            //BinaryFormatter bf = new BinaryFormatter();
            //bf.Serialize(fs, emp);

            //fs.Close();

            //Console.WriteLine("Done");

            #endregion

            #region Read
            //FileStream fs = null;
            //if (File.Exists(filePath))
            //{
            //    fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            //}
            //else
            //{
            //    Console.WriteLine("File does not exist!");
            //}

            //BinaryFormatter bf = new BinaryFormatter();
            //Emp emp1 = bf.Deserialize(fs) as Emp;

            //fs.Close();

            //emp1.GetEmpDetails();
            #endregion

        }
    }

    [Serializable]
    public class Emp
    {
        private int _Id;
        [NonSerialized]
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
        public void GetEmpDetails()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Address: {Address}");
        }
    }
}
