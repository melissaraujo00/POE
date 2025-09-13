using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommonLayer.Entities;
using DataAccessLayer.DBConnection;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer.Repository
{
    public class ComputerRepository
    {
        private SqlDataAccess _dbConnection;

        public ComputerRepository()
        {
            _dbConnection = new SqlDataAccess();
        }

        public DataTable GetAllComputer()
        {
            DataTable provedoresTable = new DataTable();

            using (var connection = _dbConnection.GetConnection())
            {
                string query = "SELECT * FROM computer";

                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                provedoresTable.Load(reader);
            }
            return provedoresTable;
        }

        public void AddComputer(Computer computer)
        {
            using (var connection = _dbConnection.GetConnection())
            {
                string query = "INSERT INTO computer VALUES (@Model, @RamMemory, @Processor, @IdSupplier )";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Model", computer.model);
                command.Parameters.AddWithValue("@RamMemory", computer.ramMemory);
                command.Parameters.AddWithValue("@Processor", computer.processor);
                command.Parameters.AddWithValue("@IdSupplier", computer.idSupplier);
                connection.Open();

                command.ExecuteNonQuery();
            }
        }

        public void UpdateComputer(Computer computer)
        {
            using (var connection = _dbConnection.GetConnection())
            {
                string query = @"UPDATE trademark
                                SET model = @Model,
                                    ramMemory = @RamMemory,
                                    processor = @Processor,
                                    idSupplier = @IdSupplier
                                WHERE idComputer = @IdComputer";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Model", computer.model);
                command.Parameters.AddWithValue("@RamMemory", computer.ramMemory);
                command.Parameters.AddWithValue("@Processor", computer.processor);
                command.Parameters.AddWithValue("@IdSupplier", computer.idSupplier);
                command.Parameters.AddWithValue("@IdComputer", computer.idComputer);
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

