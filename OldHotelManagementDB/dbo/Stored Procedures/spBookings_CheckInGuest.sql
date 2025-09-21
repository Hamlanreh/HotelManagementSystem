CREATE PROCEDURE [dbo].[spBookings_CheckInGuest]
	@bookingId int
AS
begin
	set nocount on;

	update dbo.Bookings
	set Status = 2
	where Id = @bookingId

end