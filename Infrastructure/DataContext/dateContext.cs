using System;
using Npgsql;

namespace Infrastructure.DataContext;

public class DateContext
{
    private const string connectionString = "Host=localhost;Database=yalla_db;Username=postgres;Password=12345";
    public NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(connectionString);
    }
}
