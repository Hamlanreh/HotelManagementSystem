CREATE TABLE [dbo].[Staffs]
(
	[Id] INT NOT NULL PRIMARY KEY, 
    [FirstName] NVARCHAR(50) NOT NULL, 
    [LastName] NVARCHAR(50) NOT NULL, 
    [Email] NVARCHAR(50) NOT NULL, 
    [Role] INT NOT NULL, 
    [PasswordHash] NVARCHAR(150) NOT NULL
)
