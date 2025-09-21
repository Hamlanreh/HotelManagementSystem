CREATE PROCEDURE [dbo].[spRoomTypes_Create]
	@title nvarchar(50),
	@description nvarchar(50),
	@pricePerNight money
AS
begin

	insert into dbo.RoomTypes(Title, Description, PricePerNight)
	values (@title, @description, @pricePerNight)

end