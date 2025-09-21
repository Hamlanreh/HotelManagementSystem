CREATE PROCEDURE [dbo].[spBookings_BookGuest]
	@guestId int, 
	@roomId int, 
	@checkInDate date, 
	@checkOutDate date, 
	@status int, 
	@totalCost money
AS
begin
	set nocount on;

	insert into dbo.Bookings (GuestId, RoomId, CheckInDate, CheckOutDate, Status, TotalCost)
	values (@guestId, @roomId, @checkInDate, @checkOutDate, @status, @totalCost)

end