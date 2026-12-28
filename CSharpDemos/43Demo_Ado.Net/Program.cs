using Microsoft.Data.SqlClient;

namespace _43Demo_Ado.Net
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Connected Architecture
            string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=CdacDb;Integrated Security=True";

            #region SELECT RECORDS
            //SqlConnection con = new SqlConnection(connectionString);

            ////string selectQuery = "SELECT * FROM Emp";

            //SqlCommand cmd = new SqlCommand();
            //cmd.Connection = con;
            //cmd.CommandText = "SELECT * FROM Emp";
            //cmd.CommandType = System.Data.CommandType.Text;

            //con.Open();

            //SqlDataReader reader = cmd.ExecuteReader();// Factory Method

            //while (reader.Read()) // -1
            //{
            //    //int id = Convert.ToInt32(reader[0]);
            //    //string? name = Convert.ToString(reader[1]);
            //    //string? address = reader[2].ToString();

            //    int id = Convert.ToInt32(reader["Id"]);
            //    string? name = Convert.ToString(reader["Name"]);
            //    string? address = reader["Address"].ToString();

            //    Console.WriteLine($"Id: {id}, Name: {name}, Address: {address}");
            //}

            //con.Close();
            #endregion

            #region INSERT Records

            //SqlConnection con = new SqlConnection(connectionString);

            //SqlCommand cmd = new SqlCommand("Insert into Emp values(3,'Hugh Jackman','NYC')",con);

            //con.Open();
            //int noOfRowsAffected = cmd.ExecuteNonQuery();
            //con.Close();

            //if (noOfRowsAffected > 0) 
            //{
            //    Console.WriteLine("Inserted record successfully!");
            //}


            #endregion

            #region Update Records

            //SqlConnection con = new SqlConnection(connectionString);

            //string updateQuery = "Update Emp set Name = 'Ganesh', Address= 'Jalgaon' where Id = 1";
            //SqlCommand cmd = new SqlCommand(updateQuery, con);

            //con.Open();
            //int noOfRowsAffected = cmd.ExecuteNonQuery();
            //con.Close();

            //if (noOfRowsAffected > 0)
            //{
            //    Console.WriteLine("Updated records successfully!");
            //}


            #endregion

            #region Delete Records

            //SqlConnection con = new SqlConnection(connectionString);

            //string updateQuery = "Delete from Emp where Id = 2";
            //SqlCommand cmd = new SqlCommand(updateQuery, con);

            //con.Open();
            //int noOfRowsAffected = cmd.ExecuteNonQuery();
            //con.Close();

            //if (noOfRowsAffected > 0)
            //{
            //    Console.WriteLine("Deleted records successfully!");
            //}

            #endregion
        }
    }
}
