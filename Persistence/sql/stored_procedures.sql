USE CarRentalDB;
GO

CREATE PROCEDURE sp_GetVehicleStock
AS
BEGIN
    SELECT t1.VehicleID, t1.VehicleName, t1.VehicleType, 
           SUM(t2.NumberOfVehicle) AS TotalCount
    FROM TBL_VEHICLELIST t1
    JOIN TBL_VEHICLE_INFO t2 ON t1.VehicleID = t2.VehicleID
    GROUP BY t1.VehicleID, t1.VehicleName, t1.VehicleType;
END
GO

CREATE PROCEDURE sp_AddVehicleInfo
    @VehicleID INT,
    @NumberOfVehicle INT
AS
BEGIN
    INSERT INTO TBL_VEHICLE_INFO (VehicleID, NumberOfVehicle)
    VALUES (@VehicleID, @NumberOfVehicle);
END
GO

CREATE PROCEDURE sp_RequestVehicle
    @VehicleID INT,
    @Hours INT,
    @Km INT
AS
BEGIN
    
    UPDATE TBL_VEHICLE_INFO
    SET NumberOfVehicle = NumberOfVehicle - 1
    WHERE VehicleID = @VehicleID AND NumberOfVehicle > 0;

    -- Example rent calculation placeholder
    SELECT 'Requested VehicleID' = @VehicleID, 'TotalHours' = @Hours, 'TotalKm' = @Km;
END
GO

CREATE OR ALTER PROCEDURE sp_GetVehicleStock
AS
BEGIN
    SELECT t1.VehicleID, t1.VehicleName, t1.VehicleType, 
           SUM(t2.NumberOfVehicle) AS TotalCount
    FROM TBL_VEHICLELIST t1
    JOIN TBL_VEHICLE_INFO t2 ON t1.VehicleID = t2.VehicleID
    GROUP BY t1.VehicleID, t1.VehicleName, t1.VehicleType
    ORDER BY t1.VehicleType, t1.VehicleName;
END
GO


CREATE OR ALTER PROCEDURE sp_AddVehicleInfo
    @VehicleID INT,
    @NumberOfVehicle INT
AS
BEGIN
    INSERT INTO TBL_VEHICLE_INFO (VehicleID, NumberOfVehicle)
    VALUES (@VehicleID, @NumberOfVehicle);
END
GO

CREATE OR ALTER PROCEDURE sp_UpdateVehicleInfo
    @RegisterID INT,
    @NumberOfVehicle INT
AS
BEGIN
    UPDATE TBL_VEHICLE_INFO
    SET NumberOfVehicle = @NumberOfVehicle
    WHERE RegisterID = @RegisterID;
END
GO


CREATE OR ALTER PROCEDURE sp_DeleteVehicleInfo
    @RegisterID INT
AS
BEGIN
    DELETE FROM TBL_VEHICLE_INFO
    WHERE RegisterID = @RegisterID;
END
GO

CREATE OR ALTER PROCEDURE sp_GetVehicleById
    @VehicleID INT
AS
BEGIN
    SELECT t1.VehicleID, t1.VehicleName, t1.VehicleType, 
           SUM(t2.NumberOfVehicle) AS TotalCount
    FROM TBL_VEHICLELIST t1
    JOIN TBL_VEHICLE_INFO t2 ON t1.VehicleID = t2.VehicleID
    WHERE t1.VehicleID = @VehicleID
    GROUP BY t1.VehicleID, t1.VehicleName, t1.VehicleType;
END
GO


CREATE OR ALTER PROCEDURE sp_RequestVehicle
    @VehicleID INT
AS
BEGIN
    UPDATE TBL_VEHICLE_INFO
    SET NumberOfVehicle = NumberOfVehicle - 1
    WHERE VehicleID = @VehicleID AND NumberOfVehicle > 0;
    
    SELECT @@ROWCOUNT AS RowsAffected;
GO


CREATE OR ALTER PROCEDURE sp_AddRentalHistory
    @UserId INT,
    @VehicleID INT,
    @Hours INT,
    @DistanceKm INT,
    @TotalCost DECIMAL(18,2)
AS
BEGIN
    INSERT INTO RentalHistory (UserId, VehicleID, Hours, DistanceKm, TotalCost)
    VALUES (@UserId, @VehicleID, @Hours, @DistanceKm, @TotalCost);
END
GO


CREATE OR ALTER PROCEDURE sp_GetRentalHistoryByUser
    @UserId INT
AS
BEGIN
    SELECT r.RentalId, v.VehicleName, r.Hours, r.DistanceKm, r.TotalCost, r.RequestDate
    FROM RentalHistory r
    JOIN TBL_VEHICLELIST v ON r.VehicleID = v.VehicleID
    WHERE r.UserId = @UserId
    ORDER BY r.RequestDate DESC;
END
GO


CREATE OR ALTER PROCEDURE sp_RegisterUser
    @Username NVARCHAR(100),
    @PasswordHash NVARCHAR(256),
    @Role NVARCHAR(50)
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM AppUsers WHERE Username = @Username)
    BEGIN
        INSERT INTO AppUsers (Username, PasswordHash, Role)
        VALUES (@Username, @PasswordHash, @Role);
    END
    ELSE
    BEGIN
        RAISERROR('Username already exists!', 16, 1);
    END
END
GO


CREATE OR ALTER PROCEDURE sp_LoginUser
    @Username NVARCHAR(100)
AS
BEGIN
    SELECT UserId, Username, PasswordHash, Role
    FROM AppUsers
    WHERE Username = @Username;
END
GO