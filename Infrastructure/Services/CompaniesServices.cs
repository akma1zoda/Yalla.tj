using System;
using System.ComponentModel.DataAnnotations;
using System.Xml;
using Dapper;
using Domain.Models;
using Infrastructure.DataContext;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class CompaniesServices : ICompanyService
{
    private readonly DateContext context = new();

    public async Task<bool> CreateAsync(Company company)
    {
        using var connection = context.GetConnection();
        connection.Open();
        if (string.IsNullOrWhiteSpace(company.Name))
        {
            System.Console.WriteLine("Name is requared");
            return false;
        }
        var check1 = "select * from companies where phone=@phone";
        var exists1 = await connection.QueryFirstOrDefaultAsync<Company>(check1, company);
        if (exists1 != null)
        {
            System.Console.WriteLine("Company with this phone exists!");
            return false;
        }
        var check2 = "select * from companies where email=@email";
        var exists2 = await connection.QueryFirstOrDefaultAsync<Company>(check2, company);
        if (exists1 != null)
        {
            System.Console.WriteLine("Company with this email exists!");
            return false;
        }
        var sql = $"insert into companies(name,address,phone,email,createdat) values(@name,@address,@phone,@email,Current_Date)";
        var res = await connection.ExecuteAsync(sql, company);
        if (res == 0)
        {
            System.Console.WriteLine("Failed to Add");
            return false;
        }
        System.Console.WriteLine("Successfully added");
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = context.GetConnection();
        connection.Open();
        var check = "select * from companies where id=@id";
        var exists = await connection.QueryFirstOrDefaultAsync<Company>(check, new { id });
        if (exists == null)
        {
            System.Console.WriteLine("Not founded");
            return false;
        }
        var sql = "delete from companies where id=@id";
        var res = await connection.ExecuteAsync(sql, new { id });
        if (res == 0)
        {
            System.Console.WriteLine("Failed to delete");
            return false;
        }
        System.Console.WriteLine("Successfully Deleted");
        return true;
    }

    public async Task<List<Company>> GetAllAsync()
    {
        using var connection = context.GetConnection();
        connection.Open();
        var sql = "select * from companies";
        var res = await connection.QueryAsync<Company>(sql);
        return res.ToList();
    }
    public async Task<Company?> GetByIdAsync(int id)
    {
        using var connection = context.GetConnection();
        connection.Open();
        var sql = "select * from companies where Id=@id";
        return await connection.QueryFirstOrDefaultAsync<Company>(sql, new { id });
    }

     public async Task<bool> UpdateAsync(Company company)
    {
        using var connection = context.GetConnection();
        connection.Open();
        if (string.IsNullOrWhiteSpace(company.Name))
        {
            Console.WriteLine("Name is required");
            return false;
        }
        if (string.IsNullOrWhiteSpace(company.Phone))
        {
            Console.WriteLine("Phone is required");
            return false;
        }
        var sql = @"UPDATE companies
                    SET name    = @Name,
                    address = @Address,
                    phone   = @Phone,
                    email   = @Email
                    WHERE id = @Id";

        var res = await connection.ExecuteAsync(sql,company);
        if (res == 0)
        {
            Console.WriteLine("Failed to update");
            return false;
        }
        Console.WriteLine("Company updated successfully");
        return true;
    }
}


