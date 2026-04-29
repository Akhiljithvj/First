using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;

namespace First.Models
{
    public class EmployeeRepository
    {
        private readonly string _connectionString;

        public EmployeeRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Employee> GetAll()
        {
            var employee = new List<Employee>();

            using SqlConnection con = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("SELECT * FROM Employee",con);
            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();

            while(reader.Read())
            {
                employee.Add(new Employee
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Name = reader["Name"].ToString(),
                    Email = reader["Email"].ToString(),
                    Department = reader["Department"].ToString(),
                    Salary = Convert.ToDecimal(reader["Salary"])
                });
            }
            return employee;
        }

        public Employee Get(int id)
        {
            Employee employee = null;

            using SqlConnection con = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("SELECT * FROM Employee WHERE Id= @Id", con);
            cmd.Parameters.AddWithValue("Id", id);
            con.Open();

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                employee = new Employee
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Name = reader["Name"].ToString(),
                    Email = reader["Email"].ToString(),
                    Department = reader["Department"].ToString(),
                    Salary = Convert.ToDecimal(reader["Salary"])
                };
            }
            return employee;
        }

        public void AddEmployee(Employee model)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            string query = @"INSERT INTO Employee (Name, Email, Department, Salary)
                             VALUES (@Name, @Email, @Department, @Salary)";
            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Name", model.Name);
            cmd.Parameters.AddWithValue("@Email", model.Email);
            cmd.Parameters.AddWithValue("@Department", model.Department);
            cmd.Parameters.AddWithValue("@Salary", model.Salary);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void UpdateEmployee(Employee model)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            string query = @"UPDATE Employee
                             SET Name = @Name,
                                 Email = @Email,
                                 Department = @Department,
                                 Salary = @Salary
                             WHERE Id = @Id";
            using SqlCommand cmd = new SqlCommand (query, con);
            cmd.Parameters.AddWithValue("@Id",model.Id);
            cmd.Parameters.AddWithValue("@Name", model.Name);
            cmd.Parameters.AddWithValue("@Email", model.Email);
            cmd.Parameters.AddWithValue("@Department", model.Department);
            cmd.Parameters.AddWithValue("@Salary", model.Salary);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("DELETE FROM Employee WHERE Id = @Id", con);
            cmd.Parameters.AddWithValue("@Id", id);
            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
