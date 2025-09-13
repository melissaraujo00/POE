using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommonLayer.Entities;
using DataAccessLayer.DBConnection;

namespace DataAccessLayer.Repositories
{
    public  class CategoryRepository
    {
        private SqlDataAccess _dbConnection;

        public CategoryRepository()
        {
            _dbConnection = new SqlDataAccess();
        }

        //Metodos
        public DataTable GetCategory()
        {
            DataTable categoryTable = new DataTable();

            using (var connection = _dbConnection.GetConnection())
            {
                string query = "SELECT * FROM categorias";

                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                categoryTable.Load(reader);
            }
            return categoryTable;
        }

        public void AddCategory(Category category)
        {
            using (var connection = _dbConnection.GetConnection())
            {
                string query = "INSERT INTO categorias VALUES (@NameCategory, @Description)";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@NameCategory", category.nameCategory);
                command.Parameters.AddWithValue("@Description", category.description);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void UpdateCategory(Category category)
        {
            using(var connection = _dbConnection.GetConnection())
            {
                string query = @"UPDATE categorias
                                SET nameCategory = @NameCategory,
                                    description = @Description
                                WHERE idCategoria = @IdCategoria";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@NameCategory", category.nameCategory);
                command.Parameters.AddWithValue("@Description", category.description);
                command.Parameters.AddWithValue("@IdCategoria", category.IdCategoria);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void DeleteCategory(int id)
        {
            using(var connection = _dbConnection.GetConnection())
            {
                string query = "DELETE FROM categorias WHERE idCategoria = @IdCategoria";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@IdCategoria", id);
                connection.Open();

                command.ExecuteNonQuery();
            }
        }
    }
}
