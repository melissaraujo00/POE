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
    public class ProveedoresRepository
    {
        private SqlDataAccess _dbConnection;

        public ProveedoresRepository()
        {
            _dbConnection = new SqlDataAccess();
        }

        public DataTable GetProveedores()
        {
            DataTable provedoresTable = new DataTable();

            using(var connection = _dbConnection.GetConnection())
            {
                string query = "SELECT * FROM proveedores";

                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                provedoresTable.Load(reader);
            }
            return provedoresTable;
        }

        public void AddProveedores(Proveedores proveedores)
        {
            using(var connection = _dbConnection.GetConnection())
            {
                string query = "INSERT INTO proveedores VALUES (@NameProveedor, @Telefono, @Direccion)";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@NameProveedor", proveedores.nameProveedor);
                command.Parameters.AddWithValue("@Telefono", proveedores.telefono);
                command.Parameters.AddWithValue("@Direccion", proveedores.direccion);
                connection.Open();

                command.ExecuteNonQuery();
            }
        }

        public void UpdateProveedores(Proveedores proveedores)
        {
            using(var connection = _dbConnection.GetConnection())
            {
                string query = @"UPDATE proveedores
                                SET nameProveedor = @NameProveedor,
                                    telefono = @Telefono,
                                    direccion = @Direccion
                                WHERE idProveedor = @IdProveedor";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@NameProveedor", proveedores.nameProveedor);
                command.Parameters.AddWithValue("@Telefono", proveedores.telefono);
                command.Parameters.AddWithValue("@Direccion", proveedores.direccion);
                connection.Open();

                command.ExecuteNonQuery();
            }
        }

        public void DeleteProveedores(int id)
        {
            using (var connection = _dbConnection.GetConnection())
            {
                string query = "DELETE FROM proveedores WHERE idProveedor = @IdProveedor";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                command.ExecuteNonQuery();

            }
        }
    }
}
