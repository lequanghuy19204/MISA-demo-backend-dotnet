using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.demo.dotnet.Entities;
using backend.demo.dotnet.Repositories.Interfaces;
using Dapper;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace backend.demo.dotnet.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly string _dbContext;

        public CustomerRepository(IConfiguration configuration)
        {
            _dbContext = configuration.GetConnectionString("DefaultConnection") ?? throw new ArgumentNullException("Connection string 'DefaultConnection' not found.");
        }

        public async Task<IEnumerable<Customer>> GetCustomersAllAsync()
        {
            using var connection = new MySqlConnection(_dbContext);
            var sql = "SELECT * FROM customer;";
            var customers = await connection.QueryAsync<Customer>(sql);
            return customers;
        }

        public async Task<Customer?> GetCustomerByIdAsync(Guid customerId)
        {
            using var connection = new MySqlConnection(_dbContext);
            var sql = "SELECT * FROM customer WHERE customer_id = @id;";
            var customer = await connection.QuerySingleOrDefaultAsync<Customer>(sql, new { id = customerId });
            return customer;
        }

        public async Task<Customer> AddCustomerAsync(Customer customer)
        {
            using var connection = new MySqlConnection(_dbContext);
            var sql = @"INSERT INTO customer (customer_id, customer_code, customer_name, customer_addr) VALUES 
                        (@CustomerId, @CustomerCode, @CustomerName, @CustomerAddr);";
            await connection.ExecuteAsync(sql, customer);
            return customer;
        }

        public async Task<int> UpdateCustomerAsync(Customer customer)
        {
            using var connection = new MySqlConnection(_dbContext);
            var sql = @"UPDATE customer SET customer_code = @CustomerCode, customer_name = @CustomerName, 
                        customer_addr = @CustomerAddr WHERE customer_id = @CustomerId;";
            var result = await connection.ExecuteAsync(sql, customer);
            return result;
        }

        public async Task<int> DeleteCustomerAsync(Guid customerId)
        {
            using var connection = new MySqlConnection(_dbContext);
            var sql = "DELETE FROM customer WHERE customer_id = @id;";
            var result = await connection.ExecuteAsync(sql, new { id = customerId });
            return result;
        }
    }
}