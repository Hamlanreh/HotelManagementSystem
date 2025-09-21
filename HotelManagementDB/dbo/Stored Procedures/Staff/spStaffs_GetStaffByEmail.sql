CREATE PROCEDURE [dbo].[spStaffs_GetStaffByEmail]
	@Email varchar(250)
AS
begin 
	set nocount on;

	select [Id], [FirstName], [LastName], [Email], [Role], [PasswordHash]
	from Staffs
	where Email = @Email;

end