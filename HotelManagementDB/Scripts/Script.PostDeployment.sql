/*
Post-Deployment Script Template							
--------------------------------------------------------------------------------------
 This file contains SQL statements that will be appended to the build script.		
 Use SQLCMD syntax to include a file in the post-deployment script.			
 Example:      :r .\myfile.sql								
 Use SQLCMD syntax to reference a variable in the post-deployment script.		
 Example:      :setvar TableName MyTable							
               SELECT * FROM [$(TableName)]					
--------------------------------------------------------------------------------------
*/


if not exists (select top 1 * from dbo.RoomTypes)
begin 
	insert into dbo.RoomTypes (Title, Description, PricePerNight)
	values ('Single Room', 'A small room with 1 single bed. Ideal for solo travelers needing basic comfort',  60),
	('Double Room', 'A standard room with 1 double bed or 2 twin beds for two guests',  90),
	('Deluxe Room', 'A spacious room with upgraded furniture, better views, and premium amenities',  130),
	('Family Room', 'A large room designed for families, includes multiple beds and child-friendly setup',  160),
	('Suite', 'Includes a separate living area and bedroom, luxurious furnishings, and extras',  220);
end


/*
-- Room Status --
Available = 1,
Occupied = 2,
Dirty = 3,
Maintenance = 4
*/

if not exists (select top 1 * from dbo.Rooms)
begin 
	insert into dbo.Rooms (RoomNumber, RoomTypeId, Status)
	values ('101', 1,  1),
	('102', 1,  2),
	('103', 1,  1),
	('104', 1,  3),
	('201', 2,  1),
	('202', 2,  1),
	('203', 2,  4),
	('301', 3,  1),
	('302', 3,  1),
	('303', 3,  4),
	('401', 4,  1),
	('402', 4,  1),
	('403', 4,  1),
	('501', 5,  1),
	('502', 5,  2),
	('503', 5,  1);
end


if not exists (select top 1 * from dbo.Guests)
begin 
	insert into dbo.Guests (FirstName, LastName, Email, PhoneNumber)
	values ('John', 'Doe',  'johndoe@gmail.com', '+2347012345678'),
	('Esther', 'Bidemi',  'estherbid@gmail.com', '+2348023456789'),
	('Adam', 'Smith',  'smithad@gmail.com', '+2348134567890'),
	('Ben', 'Arthur',  'barth404@gmail.com', '+2347045678901'),
	('David', 'Villa',  'villad@gmail.com', '+2349156789012');
end


--if not exists (select top 1 * from dbo.Staff)
--begin 
--	insert into dbo.Staff (FirstName, LastName, Email, Role, PasswordHash)
--	values 
--	('Alice', 'Johnson', 'alice.johnson@hotel.com', 0, 'HASHED_PASSWORD_1'),  -- Admin
--	('Mark', 'Spencer', 'mark.spencer@hotel.com', 1, 'HASHED_PASSWORD_2'),    -- Manager
--	('Tina', 'Brooks', 'tina.brooks@hotel.com', 2, 'HASHED_PASSWORD_3'),      -- Receptionist
--	('James', 'Howard', 'james.howard@hotel.com', 3, 'HASHED_PASSWORD_4');    -- Housekeeping
--end

