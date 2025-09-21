CREATE PROCEDURE [dbo].[spRoomTypes_GetAvailableRoomTypes]
	@checkInDate date,
	@checkOutDate date
AS
begin
	set nocount on;

	select distinct [rt].[Id], [rt].[Title], [rt].[Description], [rt].[PricePerNight]
	from dbo.Rooms r
	join dbo.RoomTypes rt on rt.Id = r.RoomTypeId
	where r.Status = 1
	and r.Id not in (
		select b.RoomId
		from dbo.Bookings b
		where b.CheckInDate < @checkOutDate and b.CheckOutDate > @checkInDate
	)

end
