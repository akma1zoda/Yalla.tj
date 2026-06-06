using Dapper;
using Domain.Models;
using Infrastructure.DataContext;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class MenuService : IMenuService
{
    private readonly DateContext context = new();

    public async Task<bool> CreateAsync(Menu menu)
    {
        using var connection = context.GetConnection();
        connection.Open();

        var check = "SELECT * FROM menus WHERE menu_date = @MenuDate";
        var exists = await connection.QueryFirstOrDefaultAsync<Menu>(check, menu);
        if (exists != null)
        {
            Console.WriteLine("Menu for this date already exists!");
            return false;
        }

        var sql = @"INSERT INTO menus (menu_date, is_active, created_at, updated_at)
                    VALUES (@MenuDate, @IsActive, NOW(), NOW())";
        var res = await connection.ExecuteAsync(sql, menu);
        if (res == 0)
        {
            Console.WriteLine("Failed to add menu");
            return false;
        }

        Console.WriteLine("Menu added successfully");
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = context.GetConnection();
        connection.Open();

        var check = "SELECT * FROM menus WHERE id = @Id";
        var exists = await connection.QueryFirstOrDefaultAsync<Menu>(check, new { Id = id });
        if (exists == null)
        {
            Console.WriteLine("Menu not found");
            return false;
        }

        var sql = "DELETE FROM menus WHERE id = @Id";
        var res = await connection.ExecuteAsync(sql, new { Id = id });
        if (res == 0)
        {
            Console.WriteLine("Failed to delete menu");
            return false;
        }

        Console.WriteLine("Menu deleted successfully");
        return true;
    }

    public async Task<List<Menu>> GetAllAsync()
    {
        using var connection = context.GetConnection();
        connection.Open();

        var sql = "SELECT * FROM menus";
        var res = await connection.QueryAsync<Menu>(sql);
        return res.ToList();
    }

    public async Task<Menu?> GetByIdAsync(int id)
    {
        using var connection = context.GetConnection();
        connection.Open();

        var sql = "SELECT * FROM menus WHERE id = @Id";
        return await connection.QueryFirstOrDefaultAsync<Menu>(sql, new { Id = id });
    }

    public async Task<bool> UpdateAsync(Menu menu)
    {
        using var connection = context.GetConnection();
        connection.Open();

        var check = "SELECT * FROM menus WHERE id = @Id";
        var exists = await connection.QueryFirstOrDefaultAsync<Menu>(check, menu);
        if (exists == null)
        {
            Console.WriteLine("Menu not found");
            return false;
        }

        var sql = @"UPDATE menus
                    SET menu_date  = @MenuDate,
                     is_active  = @IsActive,
                     updated_at = NOW()
                    WHERE id = @Id";
        var res = await connection.ExecuteAsync(sql, menu);
        if (res == 0)
        {
            Console.WriteLine("Failed to update menu");
            return false;
        }

        Console.WriteLine("Menu updated successfully");
        return true;
    }

}
