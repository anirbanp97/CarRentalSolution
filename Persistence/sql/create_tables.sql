-- ===============================
-- Database Create
-- ===============================
CREATE DATABASE CarRentalDB;
GO

USE CarRentalDB;
GO

-- ===============================
-- Vehicle Master Tables
-- ===============================

CREATE TABLE TBL_VEHICLELIST (
    VehicleID INT PRIMARY KEY,
    VehicleName NVARCHAR(200) NOT NULL,
    VehicleType CHAR(1) NOT NULL CHECK (VehicleType IN ('A','B','C'))
);

CREATE TABLE TBL_VEHICLE_INFO (
    RegisterID INT IDENTITY(1,1) PRIMARY KEY,
    VehicleID INT NOT NULL,
    NumberOfVehicle INT NOT NULL CHECK (NumberOfVehicle >= 0),
    FOREIGN KEY (VehicleID) REFERENCES TBL_VEHICLELIST(VehicleID)
);

-- ===============================
-- Authentication Tables
-- ===============================

CREATE TABLE AppUsers (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(100) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(256) NOT NULL,
    Role NVARCHAR(50) NOT NULL
);

CREATE TABLE AppRoles (
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) UNIQUE NOT NULL
);


CREATE TABLE UserRoles (
    UserId INT NOT NULL,
    RoleId INT NOT NULL,
    FOREIGN KEY (UserId) REFERENCES AppUsers(UserId),
    FOREIGN KEY (RoleId) REFERENCES AppRoles(RoleId),
    PRIMARY KEY(UserId, RoleId)
);


CREATE TABLE RentalHistory (
    RentalId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    VehicleID INT NOT NULL,
    Hours INT NOT NULL,
    DistanceKm INT NOT NULL,
    TotalCost DECIMAL(18,2) NOT NULL,
    RequestDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES AppUsers(UserId),
    FOREIGN KEY (VehicleID) REFERENCES TBL_VEHICLELIST(VehicleID)
);