CREATE PROCEDURE [dbo].[spStaffs_GetById]
	@Id int
AS
begin 
	set nocount on;

	select [Id], [FirstName], [LastName], [Email], [Role], [PasswordHash]
	from Staffs
	where Id = @Id;

end