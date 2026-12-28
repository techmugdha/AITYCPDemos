using Microsoft.Data.SqlClient;
using System.Data;

namespace _45Demo_Disconnected
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string conStr = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=CdacDb;Integrated Security=True";

            // DataSource: Microsoft.Data.SqlClient.dll

            #region Select Query using Disconnected Architeture
            SqlConnection con = new SqlConnection(conStr);

            //// This opens the connection, filres the query and fills the dataset/datatable with the help of SqlCommandBuilder and it also closes the connection after work done.
            //// So it is now, not a developers responsibility to open and close the databse connections manually , hence named as disconnected architecture.
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Emp", con);

            //// This property helps DataAdaptor to fetch records along with primary key schema from database and apply it on DataSet/ DataTable collection from .Net C# Side.
            da.MissingSchemaAction = MissingSchemaAction.AddWithKey;

            SqlCommandBuilder builder = new SqlCommandBuilder(da);

            DataTable dt = new DataTable("Emp");

            da.Fill(dt);

            ////foreach (var obj in dt.Rows)
            ////{
            ////    DataRow row  = obj as DataRow;  
            ////    Console.WriteLine($"Id: {row[0]}");
            ////}

            foreach (DataRow row in dt.Rows)
            {
                Console.WriteLine($"Id: {row[0]}, Name: {row[1]}, Address: {row[2]}");
            }

            #endregion


            #region Select

            //DataSet ds = new DataSet();

            //DataTable dt = new DataTable();

            //DataColumn col1 = new DataColumn("Id", typeof(int));
            //DataColumn col2 = new DataColumn("Name", typeof(string));
            //DataColumn col3 = new DataColumn("Address", typeof(string));

            //dt.Columns.Add(col1);
            //dt.Columns.Add(col2);
            //dt.Columns.Add(col3);
            //dt.PrimaryKey = new DataColumn[] { col1 };

            //SqlConnection con = new SqlConnection(conStr);
            //SqlCommand cmd = new SqlCommand("Select * from Emp", con);
            //con.Open();
            //SqlDataReader reader = cmd.ExecuteReader();
            //while (reader.Read())
            //{
            //    // At this line we are creating new row with collection of 3 datacolumn schema by asking datatable to create it.
            //    DataRow row = dt.NewRow();
            //    row[0] = Convert.ToInt32(reader["Id"]);
            //    row[1] = reader["Name"].ToString();
            //    row[2] = reader["Address"].ToString();
            //    dt.Rows.Add(row);
            //}
            //con.Close();

            //ds.Tables.Add(dt);
            //foreach (DataRow row in ds.Tables[0].Rows)
            //{
            //    Console.WriteLine($"Id: {row[0]}, Name: {row[1]}, Address: {row[2]}");
            //}

            #endregion

            #region Insert

            //DataRow newRow = dt.NewRow();

            //Console.WriteLine("Enter Id: ");
            //int id = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter name: ");
            //string nm = Console.ReadLine();
            //Console.WriteLine("Enter address: ");
            //string add = Console.ReadLine();

            //newRow[0] = id;
            //newRow[1] = nm;
            //newRow[2] = add;

            //dt.Rows.Add(newRow);

            //da.Update(dt);

            #endregion

            #region Update 
            //Console.WriteLine("Enter id to be serached: ");
            //int id = Convert.ToInt32(Console.ReadLine());

            //DataRow rowToBeEdited = dt.Rows.Find(id);

            //Console.WriteLine("Enter name: ");
            //string nm = Console.ReadLine();

            //rowToBeEdited[1] = nm;

            //Console.WriteLine("Enter address: ");
            //string add = Console.ReadLine();
            //rowToBeEdited[2] = add;

            //da.Update(dt);
            #endregion

            #region Delete 
            //Console.WriteLine("Enter id to be deleted: ");
            //int id = Convert.ToInt32(Console.ReadLine());

            //DataRow rowToBeDeleted = dt.Rows.Find(id);
            //rowToBeDeleted.Delete();

            //da.Update(dt);
            #endregion
        }
    }
}
