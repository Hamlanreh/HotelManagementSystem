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
    public class BookingRepository : IBookingRepository
    {
        private readonly IDataAccess _dataAccess;

        public BookingRepository(IDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public async Task<int> AddAsync(Booking entity)
        {
            var result = await _dataAccess.SaveDataAsync("spBookings_Create",
                                                         entity,
                                                         SqlCommandType.StoredProcedure);
            return result ? 1 : 0;
        }

        public async Task<bool> CancelBooking(int bookingId)
        {
            var parameters = new { BookingId = bookingId };
            return await _dataAccess.SaveDataAsync<object>("spBookings_CancelBooking",
                                                           parameters,
                                                           SqlCommandType.StoredProcedure);
        }

        public async Task<bool> CheckInGuest(int bookingId)
        {
            var parameters = new { BookingId = bookingId };
            return await _dataAccess.SaveDataAsync<object>("spBookings_CheckInGuest",
                                                           parameters,
                                                           SqlCommandType.StoredProcedure);
        }

        public async Task<bool> CheckOutGuest(int bookingId)
        {
            var parameters = new { BookingId = bookingId };
            return await _dataAccess.SaveDataAsync<object>("spBookings_CheckOutGuest",
                                                           parameters,
                                                           SqlCommandType.StoredProcedure);
        }

        public async Task<IEnumerable<Booking>> GetBookingsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            var parameters = new { StartDate = startDate, EndDate = endDate };
            return await _dataAccess.LoadDataAsync<object, Booking>("spBookings_GetBookingsByDateRange",
                                                                    parameters,
                                                                    SqlCommandType.StoredProcedure);
        }

        public async Task<IEnumerable<Booking>> GetBookingsByGuestAsync(int guestId)
        {
            var parameters = new { GuestId = guestId };
            return await _dataAccess.LoadDataAsync<object, Booking>("spBookings_GetBookingsByGuest",
                                                                    parameters,
                                                                    SqlCommandType.StoredProcedure);
        }

        public async Task<IEnumerable<Booking>> GetBookingsByRoomAsync(int roomId)
        {
            var parameters = new { RoomId = roomId };
            return await _dataAccess.LoadDataAsync<object, Booking>("spBookings_GetBookingsByRoom",
                                                                    parameters,
                                                                    SqlCommandType.StoredProcedure);
        }

        public async Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkIn, DateTime checkOut)
        {
            var parameters = new { RoomId = roomId, CheckIn = checkIn, CheckOut = checkOut };
            var result = await _dataAccess.LoadDataAsync<object, Guest>("spBookings_IsRoomAvailable", 
                                                                        parameters,
                                                                        SqlCommandType.StoredProcedure);
            return result.Any();
        }
    }
}
