using ISession = Cassandra.ISession;
using Cassandra;
using ClaseCassandraAPI.Models;
using System.Globalization;

namespace ClaseCassandraAPI.Services
{
    public class CassandraService
    {
        public ISession _session;

        public CassandraService()
        {
            var cluster = Cluster.Builder()
                    .AddContactPoint("127.0.0.1")
                    .WithPort(9042)
                    .Build();

            _session = cluster.Connect("store");
        }

        public IEnumerable<Product> GetAllProducts() 
        {
            var result = _session.Execute("SELECT id,name, price, quantity FROM products");

            return result.Select( row => new Product {
                    Id = row.GetValue<Guid>("id"),
                    Name = row.GetValue<string>("name"),
                    Price = row.GetValue<decimal>("price"),
                    Quantity = row.GetValue<int>("quantity") 
            });


        }

        public Product? GetProductById(Guid id)
        {
            var query = "SELECT id, name, price, quantity FROM products WHERE id= ?";
            var prepared = _session.Prepare(query);
            var statement = prepared.Bind(id);
            var execute = _session.Execute(statement);

            var row = execute.FirstOrDefault();

            if (row == null)
                return null;

            return new Product
            {
                Id = row.GetValue<Guid>("id"),
                Name = row.GetValue<string>("name"),
                Price = row.GetValue<decimal>("price"),
                Quantity = row.GetValue<int>("quantity")
            };
        }

        public void AddProduct(Product product) 
        {
            var query = "INSERT INTO products(id, name, price, quantity)" +
                "VALUES(?,?,?,?)";
            var prepared = _session.Prepare(query);
            var statement = prepared.Bind(product.Id, product.Name, product.Price, product.Quantity);
            
            _session.Execute(statement);
        }

        public void UpdateProduct(Product product) 
        {
            var query = "UPDATE products SET  name = ?, price = ?, quantity = ?" +
                "WHERE id = ?";
            var prepared = _session.Prepare(query);
            var statement = prepared.Bind( product.Name, product.Price, product.Quantity, product.Id);
            
            _session.Execute(statement);

        }

        public void DeleteProduct(Guid id) 
        {
            var query = "DELETE FROM products WHERE id = ?";
            var prepared = _session.Prepare(query);
            var statement = prepared.Bind(id);

            _session.Execute(statement);
        }
    }
}
