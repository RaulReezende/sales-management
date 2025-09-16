
using Microsoft.Data.SqlClient;

namespace SalesManagement.Models;

public class SalesDataAccess
{
    private readonly string _connectionString;

    public SalesDataAccess(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("SalesDB");
    }

    public List<OrderReport> GetOrderReport(int? customerId = null, DateTime? startDate = null, DateTime? endDate = null)
    {
        var reports = new List<OrderReport>();

        using (var connection = new SqlConnection(_connectionString))
        {
            var query = @"
                SELECT 
                    c.Name as CustomerName,
                    o.OrderDate,
                    p.Name as ProductName,
                    oi.Quantity,
                    oi.UnitPrice,
                    (oi.Quantity * oi.UnitPrice) as TotalItem
                FROM Orders o
                JOIN Customers c ON o.CustomerID = c.CustomerID
                JOIN OrderItems oi ON o.OrderID = oi.OrderID
                JOIN Products p ON oi.ProductID = p.ProductID
                WHERE (@CustomerID IS NULL OR c.CustomerID = @CustomerID)
                AND (@StartDate IS NULL OR o.OrderDate >= @StartDate)
                AND (@EndDate IS NULL OR o.OrderDate <= @EndDate)
                ORDER BY o.OrderDate, c.Name";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CustomerID", customerId ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@StartDate", startDate ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@EndDate", endDate ?? (object)DBNull.Value);

                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        reports.Add(new OrderReport
                        {
                            CustomerName = reader["CustomerName"].ToString(),
                            OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                            ProductName = reader["ProductName"].ToString(),
                            Quantity = Convert.ToInt32(reader["Quantity"]),
                            UnitPrice = Convert.ToDecimal(reader["UnitPrice"]),
                            TotalItem = Convert.ToDecimal(reader["TotalItem"])
                        });
                    }
                }
            }
        }

        return reports;
    }

    public List<Customer> GetCustomers()
    {
        var customers = new List<Customer>();

        using (var connection = new SqlConnection(_connectionString))
        {
            var query = "SELECT CustomerID, Name, CPF, RegistrationDate FROM Customers ORDER BY Name";

            using (var command = new SqlCommand(query, connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        customers.Add(new Customer
                        {
                            CustomerID = Convert.ToInt32(reader["CustomerID"]),
                            Name = reader["Name"].ToString(),
                            CPF = reader["CPF"].ToString(),
                            RegistrationDate = Convert.ToDateTime(reader["RegistrationDate"])
                        });
                    }
                }
            }
        }

        return customers;
    }
}
