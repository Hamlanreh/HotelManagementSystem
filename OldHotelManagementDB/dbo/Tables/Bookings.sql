CREATE TABLE [dbo].[Bookings]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY, 
    [GuestId] INT NOT NULL, 
    [RoomId] INT NOT NULL, 
    [CheckInDate] DATE NOT NULL, 
    [CheckOutDate] DATE NOT NULL, 
    [Status] INT NOT NULL, 
    [TotalCost] MONEY NOT NULL
)
