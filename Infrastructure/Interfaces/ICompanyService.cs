using System;
using Domain.Models;

namespace Infrastructure.Interfaces;

public interface ICompanyService
{
    Task<List<Company>> GetAllAsync();
    Task<Company?> GetByIdAsync(int id);
    Task<bool> CreateAsync(Company company);
    Task<bool> UpdateAsync(Company company);
    Task<bool> DeleteAsync(int id);
}
