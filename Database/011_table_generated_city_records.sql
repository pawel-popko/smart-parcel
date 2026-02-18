USE ParcelIntegrationDb;
GO

IF OBJECT_ID(N'parcel.GeneratedCityRecords', N'U') IS NULL
BEGIN
    CREATE TABLE parcel.GeneratedCityRecords
    (
        Id            BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_GeneratedCityRecords PRIMARY KEY,
        City          NVARCHAR(100) NOT NULL,
        RandomName    NVARCHAR(200) NOT NULL,
        CreatedAtUtc  DATETIME2(0) NOT NULL CONSTRAINT DF_GeneratedCityRecords_CreatedAtUtc DEFAULT (SYSUTCDATETIME())
    );

    CREATE INDEX IX_GeneratedCityRecords_City ON parcel.GeneratedCityRecords(City);
END
GO
