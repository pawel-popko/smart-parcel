IF DB_ID(N'ParcelIntegrationDb') IS NULL
BEGIN
    CREATE DATABASE ParcelIntegrationDb;
END
GO

USE ParcelIntegrationDb;
GO

IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = N'parcel')
BEGIN
    EXEC(N'CREATE SCHEMA parcel');
END
GO
