using Hanishelf.Entities.Models;
using Microsoft.AspNetCore.Identity; // for PasswordHasher class
using Microsoft.EntityFrameworkCore;
using Hanishelf.Business.DTOs.Company;
using Hanishelf.DataAccess.Context;

namespace Hanishelf.Business.Services
{
    public class CompanyService 
    {
        private readonly HanishelfDbContext _context;

        public CompanyService(HanishelfDbContext context)
        {
        _context = context;
        }
        public async Task<bool> RegisterCompanyAsync(CompanyRegisterDto dto)
        {
            var emailExists = await _context.Users
                .AnyAsync(u => u.Email == dto.Email);

            if (emailExists)
            {
                return false;
            }
            var company = new Company 
            {
                Name = dto.CompanyName,
                CreatedAt = DateTime.UtcNow
            };
            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Company = company,
                Role = "Admin",
                CreatedAt = DateTime.UtcNow
            };

            var passwordHasher = new PasswordHasher<User>();

            user.PasswordHash = passwordHasher.HashPassword(user, dto.Password);

            _context.Companies.Add(company);
            _context.Users.Add(user);

            await _context.SaveChangesAsync();
            
            return true;
        }

    }
}