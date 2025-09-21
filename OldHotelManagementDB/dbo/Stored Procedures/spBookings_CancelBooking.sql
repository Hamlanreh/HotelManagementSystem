CREATE PROCEDURE [dbo].[spBookings_CancelBooking]
	@bookingId int
AS
begin

	set nocount on;

	update dbo.Bookings
	set Status = 4
	where Id = @bookingId

end
