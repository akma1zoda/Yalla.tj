using Dapper;
using Domain.Models;
using Infrastructure.DataContext;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class OrderService 
{
    private readonly DateContext context = new();

    public async Task<bool> CreateAsync(Order order)
    {
        using var connection = context.GetConnection();
        connection.Open();

        if (string.IsNullOrWhiteSpace(order.Status))
        {
            Console.WriteLine("Status is required");
            return false;
        }

        if (order.TotalAmount <= 0)
        {
            Console.WriteLine("Total amount must be greater than 0");
            return false;
        }

        var companyCheck = "SELECT * FROM companies WHERE id = @CompanyId";
        var companyExists = await connection.QueryFirstOrDefaultAsync<Company>(companyCheck, new { order.CompanyId });
        if (companyExists == null)
        {
            Console.WriteLine("Company not found");
            return false;
        }

        var sql = @"INSERT INTO orders (company_id, order_date, status, total_amount, created_at, updated_at)
                    VALUES (@CompanyId, @OrderDate, @Status, @TotalAmount, NOW(), NOW())";
        var res = await connection.ExecuteAsync(sql, order);
        if (res == 0)
        {
            Console.WriteLine("Failed to add order");
            return false;
        }

        Console.WriteLine("Order added successfully");
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = context.GetConnection();
        connection.Open();

        var check = "SELECT * FROM orders WHERE id = @Id";
        var exists = await connection.QueryFirstOrDefaultAsync<Order>(check, new { Id = id });
        if (exists == null)
        {
            Console.WriteLine("Order not found");
            return false;
        }

        var sql = "DELETE FROM orders WHERE id = @Id";
        var res = await connection.ExecuteAsync(sql, new { Id = id });
        if (res == 0)
        {
            Console.WriteLine("Failed to delete order");
            return false;
        }

        Console.WriteLine("Order deleted successfully");
        return true;
    }

    public async Task<List<Order>> GetAllAsync()
    {
        using var connection = context.GetConnection();
        connection.Open();

        var sql = "SELECT * FROM orders";
        var res = await connection.QueryAsync<Order>(sql);
        return res.ToList();
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        using var connection = context.GetConnection();
        connection.Open();

        var sql = "SELECT * FROM orders WHERE id = @Id";
        return await connection.QueryFirstOrDefaultAsync<Order>(sql, new { Id = id });
    }

    public async Task<bool> UpdateAsync(int id, Order order)
    {
        using var connection = context.GetConnection();
        connection.Open();

        if (string.IsNullOrWhiteSpace(order.Status))
        {
            Console.WriteLine("Status is required");
            return false;
        }

        if (order.TotalAmount <= 0)
        {
            Console.WriteLine("Total amount must be greater than 0");
            return false;
        }

        var check = "SELECT * FROM orders WHERE id = @Id";
        var exists = await connection.QueryFirstOrDefaultAsync<Order>(check, new { Id = id });
        if (exists == null)
        {
            Console.WriteLine("Order not found");
            return false;
        }

        var sql = @"UPDATE orders
                    SET order_date    = @OrderDate,
                        status        = @Status,
                        total_amount  = @TotalAmount,
                        updated_at    = NOW()
                    WHERE id = @Id";
        var res = await connection.ExecuteAsync(sql, new
        {
            order.OrderDate,
            order.Status,
            order.TotalAmount,
            Id = id
        });
        if (res == 0)
        {
            Console.WriteLine("Failed to update order");
            return false;
        }

        Console.WriteLine("Order updated successfully");
        return true;
    }
}
