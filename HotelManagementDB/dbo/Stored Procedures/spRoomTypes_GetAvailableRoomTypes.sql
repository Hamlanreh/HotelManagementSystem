CREATE PROCEDURE [dbo].[spRoomTypes_GetAvailableRoomTypes]
AS
begin
	set nocount on;

	--select distinct rt.[Id], rt.[Title], rt.[Description], rt.[PricePerNight]
	--from dbo.RoomTypes rt
	--join dbo.Rooms r on r.RoomTypeId = rt.Id
	--where r.Status = 1;

	select distinct [Id], [Title], [Description], [PricePerNight] from dbo.RoomTypes rt
	where rt.Id in ( select RoomTypeId from dbo.Rooms r where Status = 1 );

end