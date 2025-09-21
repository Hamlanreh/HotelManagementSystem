using HotelManagement.Application.Interfaces.Repositories;
using HotelManagement.Domain.Entities;
using HotelManagement.Domain.Enums;
using HotelManagement.Infrastructure.Persistence.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Infrastructure.Persistence.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly IDataAccess _dataAccess;

        public AuthRepository(IDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public async Task<int> AddAsync(Staff entity)
        {
            var parameters = new { 
                FirstName = entity.FirstName, 
                LastName = entity.LastName, 
                Email = entity.Email, 
                Role = entity.Role, 
                PasswordHash = entity.PasswordHash 
            };
            var result = await _dataAccess.SaveDataAsync("spStaffs_Create",
                                                         parameters,
                                                         SqlCommandType.StoredProcedure);
            return result ? 1 : 0;
        }
        public async Task<Staff?> GetByIdAsync(int id)
        {
            var parameters = new { Id = id };
            var result = await _dataAccess.LoadDataAsync<object, Staff>("spStaffs_GetById", parameters, SqlCommandType.StoredProcedure);
            return result.FirstOrDefault();
        }

        public async Task<Staff?> GetByEmailAsync(string email)
        {
            var parameters = new { Email = email };
            var result = await _dataAccess.LoadDataAsync<object, Staff>("spStaffs_GetStaffByEmail", parameters, SqlCommandType.StoredProcedure);
            return result.FirstOrDefault();
        }
    }
}
