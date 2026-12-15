using _44Demo_Connected.Models;
using Microsoft.Data.SqlClient;
using System;

namespace _44Demo_Connected.DataAccessLayer
{
    // Database Context : DAL : Data Access Layer
    // + Buissness Logic / Implementation Layer
    public class CdacDbContext
    {
        string conStr = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=CdacDb;Integrated Security=True";

        public List<Emp> GetAllEmps()
        {
            List<Emp> emps = new List<Emp>();

            using (SqlConnection con = new SqlConnection(conStr))
            {
                //con.ConnectionString = conStr;
                con.Open();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = "SELECT * FROM Emp";
                    cmd.CommandType = System.Data.CommandType.Text;

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        emps.Add(new Emp()
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            Address = reader["Address"].ToString(),
                        });
                    }
                }
            }

            return emps;
        }

        public Emp GetEmpById(int id)
        {
            Emp emp = null;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                //con.ConnectionString = conStr;
                con.Open();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = $"SELECT * FROM Emp where Id = {id}";
                    cmd.CommandType = System.Data.CommandType.Text;

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        emp = new Emp()
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            Address = reader["Address"].ToString(),
                        };
                    }
                }
            }

            return emp;
        }

        public int AddEmp(Emp empObj)
        {
            int noOfRowsAffected = 0;
            using (SqlConnection con = new SqlConnection(conStr))
            {
                //con.ConnectionString = conStr;
                con.Open();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = $"insert into Emp values({empObj.Id},'{empObj.Name}','{empObj.Address}')";
                    cmd.CommandType = System.Data.CommandType.Text;

                    noOfRowsAffected = cmd.ExecuteNonQuery();
                }
            }

            return noOfRowsAffected;
        }

        public int EditEmp(Emp empObj, int empId)
        {
            int noOfRowsAffected = 0;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                //con.ConnectionString = conStr;
                con.Open();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = $" update Emp set Name ='{empObj.Name}', Address='{empObj.Address}'  where Id={empId}";
                    cmd.CommandType = System.Data.CommandType.Text;

                    noOfRowsAffected = cmd.ExecuteNonQuery();
                }
            }

            return noOfRowsAffected;
        }

        public int DeleteEmp(int idToBeDeleted)
        {
            int noOfRowsAffected = 0;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                //con.ConnectionString = conStr;
                con.Open();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = $" delete from Emp where Id={idToBeDeleted}";
                    cmd.CommandType = System.Data.CommandType.Text;

                    noOfRowsAffected = cmd.ExecuteNonQuery();
                }
            }

            return noOfRowsAffected;
        }

        public void InsertDepartment(string deptName)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = "InsertDepartment";
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DepartmentName", deptName);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void InsertEmployee(string empName, int deptId)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = "InsertEmployee";
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmployeeName", empName);
                    cmd.Parameters.AddWithValue("@DepartmentId", deptId);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void GetEmployeeByDeptId(int id)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = "GetEmployeeByDepartment";
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DepartmentId", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine($"Id: {Convert.ToInt32(reader["EmployeeId"])}, Name: {reader["EmployeeName"].ToString()}");
                        }
                    }
                }
            }
        }
    }
}
