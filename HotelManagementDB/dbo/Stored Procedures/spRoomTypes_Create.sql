CREATE PROCEDURE [dbo].[spRoomTypes_Create]
	@title nvarchar(50),
	@description nvarchar(250),
	@pricePerNight money
AS
begin
	set nocount on;

	insert into dbo.RoomTypes(Title, Description, PricePerNight)
	values (@title, @description, @pricePerNight);

end