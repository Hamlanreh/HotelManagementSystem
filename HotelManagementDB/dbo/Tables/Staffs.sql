CREATE TABLE [dbo].[Staffs]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY, 
    [FirstName] NVARCHAR(50) NOT NULL, 
    [LastName] NVARCHAR(50) NOT NULL, 
    [Email] NVARCHAR(250) NOT NULL, 
    [Role] INT NOT NULL, 
    [PasswordHash] NVARCHAR(250) NOT NULL
)
