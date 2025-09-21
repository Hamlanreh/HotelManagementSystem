CREATE PROCEDURE [dbo].[spStaffs_Create]
	@FirstName nvarchar(50),
	@LastName nvarchar(50),
	@Email nvarchar(250),
	@Role int,
	@PasswordHash nvarchar(250)
AS
begin 
	--set nocount on;

	insert into Staffs ( [FirstName], [LastName], [Email], [Role], [PasswordHash] )
	values (@FirstName, @LastName, @Email, @Role, @PasswordHash);
	
end