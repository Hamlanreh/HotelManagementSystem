CREATE TABLE [dbo].[Rooms]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY, 
    [RoomNumber] NVARCHAR(10) NOT NULL, 
    [RoomTypeId] INT NOT NULL, 
    [Status] INT NOT NULL
)
