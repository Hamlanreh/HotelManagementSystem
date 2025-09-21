using HotelManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Application.Interfaces.Repositories
{
    public interface IBookingRepository : IRepository<Booking> 
    {
        Task<bool> CheckInGuest(int bookingId);
        Task<bool> CheckOutGuest(int bookingId);
        Task<bool> CancelBooking(int bookingId);
        Task<IEnumerable<Booking>> GetBookingsByGuestAsync(int guestId);
        Task<IEnumerable<Booking>> GetBookingsByRoomAsync(int roomId);
        Task<IEnumerable<Booking>> GetBookingsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkIn, DateTime checkOut);
    }
}
