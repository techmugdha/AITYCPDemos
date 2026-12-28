using Microsoft.Data.SqlClient;

namespace _09Demo_ConnectedADoNET.Models
{
    public class CDacDbContext
    {
        private readonly string? _connectionString;
        public CDacDbContext(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("myConStr");
        }

        public List<Emp> SelectEmpRecords()
        {
            List<Emp> employees = new List<Emp>();

            using(SqlConnection con = new SqlConnection(_connectionString))
            { 
                con.Open();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = "SELECT * FROM Emp";
                    cmd.CommandType = System.Data.CommandType.Text;

                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read()) 
                    {
                        employees.Add(new Emp() { 
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            Address = reader["Address"].ToString(),
                        });
                    }
                }
            }
                return employees;
        }
    }
}
