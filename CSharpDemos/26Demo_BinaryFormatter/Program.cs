using System;
using System.Collections;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace _26Demo_BinaryFormatter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = @"D:\2026\DotNet\AITYCPDemos\CSharpDemos\25Demo_FileIO\Data\empData.txt";

            string filePath2 = @"D:\2026\DotNet\AITYCPDemos\CSharpDemos\25Demo_FileIO\Data\randomdata.txt";

            Emp emp = new Emp();
            emp.Id = 11;
            emp.Name = "Hugh Jackman";
            emp.Address = "NYC";

            Books books = new Books();
            books.Title = "Lets us C++";
            books.BookName = "YC";

            ArrayList arr = new ArrayList();
            arr.Add(emp);
            arr.Add(books);

            #region Write 

            //FileStream fs = null;
            //if (File.Exists(filePath2))
            //{
            //    fs = new FileStream(filePath2, FileMode.Append, FileAccess.Write);
            //}
            //else
            //{
            //    fs = new FileStream(filePath2, FileMode.Create, FileAccess.Write);
            //}

            //BinaryFormatter bf = new BinaryFormatter();
            //bf.Serialize(fs, arr);

            //fs.Close();

            //Console.WriteLine("Done");

            #endregion

            #region Read
            FileStream fs = null;
            if (File.Exists(filePath2))
            {
                fs = new FileStream(filePath2, FileMode.Open, FileAccess.Read);
            }
            else
            {
                Console.WriteLine("File does not exist!");
            }

            BinaryFormatter bf = new BinaryFormatter();
            ArrayList lst = bf.Deserialize(fs) as ArrayList;

            fs.Close();

            for (int i = 0; i < lst.Count; i++)
            {
                if (lst[i] is Emp)
                {
                    Emp e = lst[i] as Emp;
                    e.GetEmpDetails();
                }
                if (lst[i] is Books)
                {
                    Books bk = lst[i] as Books;
                    Console.WriteLine($"Title : {bk.Title}, Author: {bk.BookName}");
                }
            }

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
    [Serializable]
    public class Books
    {
        private string _Title;
        private string _BookName;

        public string BookName
        {
            get { return _BookName; }
            set { _BookName = value; }
        }

        public string Title
        {
            get { return _Title; }
            set { _Title = value; }
        }

    }
}
