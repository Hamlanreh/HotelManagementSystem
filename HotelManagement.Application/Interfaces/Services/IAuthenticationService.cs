using HotelManagement.Application.Features.Auth.DTOs;
using HotelManagement.Domain.Entities;
using HotelManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Application.Interfaces.Services
{
    public interface IAuthenticationService
    {
        Task<bool> RegisterAsync(RegisterDto dto);
        Task<string> LoginAsync(LoginDto dto);
        Task<Staff?> GetCurrentStaff(int staffId);
        string GenerateJwtTokenAsync(int id, string email, StaffRole role);
        Task<bool> ValidateUserAsync(string email, string password);
    }
}