using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommonLayer.Entiites;
using DataAccessLayer.DdConnection;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer.Repositores
{
    public class DoctorRepository
    {
        private SqlDataAccess _dbConnection;

        public DoctorRepository()
        {
            _dbConnection = new SqlDataAccess();
        }

        public DataTable GetDoctors()
        {
            DataTable doctorsTable = new DataTable();

            using (var connection = _dbConnection.GetConnection()) 
            {
                string query = "SELECT Id, FirstName, LastName FROM Doctor";

                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                doctorsTable.Load(reader);
            }

            return doctorsTable;
        }

        public void AddDoctor(Doctor doctor)
        {
            using (var connection = _dbConnection.GetConnection())
            {
                string query = "INSERT INTO Doctor VALUES(@FirstName, @LastName)";
                SqlCommand commnand = new SqlCommand(query, connection);
                commnand.Parameters.AddWithValue("@FirstName", doctor.FirstName);
                commnand.Parameters.AddWithValue("@LastName", doctor.LastName);
                connection.Open();

                commnand.ExecuteNonQuery();
            }
        }

        public void EditDoctor(Doctor doctor)
        {
            using (var connection = _dbConnection.GetConnection())
            {
                string query = "UPDATE Doctor SET FirstName = @FirstName, "+
                    "LastName = @LastName = @LastName WHERE Id = @Id";
                SqlCommand commnand = new SqlCommand(query, connection);
                commnand.Parameters.AddWithValue("@FirstName", doctor.FirstName);
                commnand.Parameters.AddWithValue("@LastName", doctor.LastName);
                commnand.Parameters.AddWithValue("@Id", doctor.Id);
                connection.Open();

                commnand.ExecuteNonQuery();
            }
        }
        public void DeleteDoctor(int id)
        {
            using (var connection = _dbConnection.GetConnection())
            {
                string query = "DELETE FROM Doctor WHERE  Id = @Id";
                SqlCommand commnand = new SqlCommand(query, connection);
                commnand.Parameters.AddWithValue("@Id", id);
                connection.Open();

                commnand.ExecuteNonQuery();
            }
        }
    }
}
