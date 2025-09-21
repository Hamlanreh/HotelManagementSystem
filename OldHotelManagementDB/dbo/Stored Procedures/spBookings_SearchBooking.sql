CREATE PROCEDURE [dbo].[spBookings_SearchBooking]
	@bookingId int 
AS
begin
	set nocount on;

	select [b].[Id], 
		[b].[GuestId], 
		[b].[CheckInDate], 
		[b].[CheckOutDate], 
		[b].[Status], 
		[b].[TotalCost], 
		[r].[RoomNumber], 
		[r].[RoomTypeId], 
		[r].[Status]
	from dbo.Bookings b
	join dbo.Rooms r on r.Id = b.RoomId
	where b.Id = @bookingId

end