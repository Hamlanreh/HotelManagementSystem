CREATE PROCEDURE [dbo].[spGuests_Create]
	@firstName nvarchar(50),
	@lastName nvarchar(50),
	@email nvarchar(150)
AS
begin
	set nocount on;

	insert into dbo.Guests (FirstName, LastName, Email)
	values (@firstName, @lastName, @email)
end