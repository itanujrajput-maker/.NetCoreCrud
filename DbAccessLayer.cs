using Feb19Crud.Models;
using System.Data;
using System.Data.SqlClient;

namespace Feb19Crud
{
    public class DbAccessLayer
    {
         string cs = ConnectionString.dbsc;

        public List<Employee> GetAllEmp()
        {
            List<Employee> employees = new List<Employee>();
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("GetAllEmpDetails", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Employee employee = new Employee();
                    employee.Id = Convert.ToInt32(reader["Id"]).ToString();
                    employee.Name = reader["Name"].ToString() ?? "";
                    employee.City = reader["City"].ToString() ?? "";
                    employee.Gender = reader["Gender"].ToString() ?? "";
                    employee.Designation = reader["Designation"].ToString() ?? "";
                    employees.Add(employee);

                }

            }
            return employees;
        }

        public Employee GetDetailsById(int? Id)
        {
            Employee emp = new Employee();
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("Select * from Employees where Id=@Id", con);
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@Id", Id);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    emp.Age = reader["Age"].ToString()??"";
                    emp.Name = reader["Name"].ToString()??"";
                    emp.City = reader["City"].ToString()??"";
                    emp.Designation = reader["Designation"].ToString()??"";
                    emp.Gender = reader["Gender"].ToString()??"";

                }
            }
            return emp;
        }

        public void CreateEmp(Employee emp)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("saveEmpdetails", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Age", emp.Age);
                cmd.Parameters.AddWithValue("@Name", emp.Name);
                cmd.Parameters.AddWithValue("@City", emp.City);
                cmd.Parameters.AddWithValue("@Gender", emp.Gender);
                cmd.Parameters.AddWithValue("@Designation", emp.Designation);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateEmpDetails(Employee emp)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("UpdateEmpdetails", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", emp.Id);
                cmd.Parameters.AddWithValue("@Age", emp.Age);
                cmd.Parameters.AddWithValue("@Name", emp.Name);
                cmd.Parameters.AddWithValue("@City", emp.City);
                cmd.Parameters.AddWithValue("@Gender", emp.Gender);
                cmd.Parameters.AddWithValue("@Designation", emp.Designation);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteEmp(Employee emp)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("DeleteEmp", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", emp.Id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
