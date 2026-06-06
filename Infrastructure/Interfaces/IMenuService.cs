using System;
using Domain.Models;

namespace Infrastructure.Interfaces;

public interface IMenuService
{
    Task<bool> CreateAsync(Menu menu);
    Task<List<Menu>> GetAllAsync();
    Task<bool> UpdateAsync(Menu menu);
    Task<bool> DeleteAsync(int id);
    Task<Menu?> GetByIdAsync(int id);
}
