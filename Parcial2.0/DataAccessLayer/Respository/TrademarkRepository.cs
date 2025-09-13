using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommonLayer.Entities;
using DataAccessLayer.DBConnection;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer.Respository
{
    public class TrademarkRepository
    {
        private SqlDataAccess _dbConnection;

        public TrademarkRepository()
        {
            _dbConnection = new SqlDataAccess();
        }

        public DataTable GetTrademark()
        {
            DataTable provedoresTable = new DataTable();

            using (var connection = _dbConnection.GetConnection())
            {
                string query = "SELECT * FROM trademark";

                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                provedoresTable.Load(reader);
            }
            return provedoresTable;
        }

        public void AddTrademark(Trademark trademark)
        {
            using (var connection = _dbConnection.GetConnection())
            {
                string query = "INSERT INTO trademark VALUES (@NameTrademark)";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@NameTrademark", trademark.nameTrademark);
                connection.Open();

                command.ExecuteNonQuery();
            }
        }

        public void UpdateTrademark(Trademark trademark)
        {
            using (var connection = _dbConnection.GetConnection())
            {
                string query = @"UPDATE trademark
                                SET nameTrademark = @NameTrademark
                                WHERE idSupplier = @IdSupplier";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@NameTrademark", trademark.nameTrademark);
                connection.Open();

                command.ExecuteNonQuery();
            }
        }

        public void DeleteProveedores(int id)
        {
            using (var connection = _dbConnection.GetConnection())
            {
                string query = "DELETE FROM trademark WHERE idSupplier = @IdSupplier";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                command.ExecuteNonQuery();

            }
        }
    }
}

