CREATE PROCEDURE [dbo].[spBookings_CheckOutGuest]
	@bookingId int
AS
begin

	update dbo.Bookings
	set Status = 3
	where Id = @bookingId

end